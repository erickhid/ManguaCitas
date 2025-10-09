using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace ManguaCitas.Controllers
{
    [Authorize(Roles = "Admin,Super")] // ajusta a tus roles
    public class SeguridadController : Controller
    {
        private readonly string _cs;
        //private readonly string _admu;
        public SeguridadController(IConfiguration cfg) => _cs = cfg.GetConnectionString("TrabajoSocial");

        // UI: listar menús con estado HEREDA/ALLOW/DENY para un usuario
        public async Task<IActionResult> OverridesMenu(int idUsuario)
        {
            // 1.1 Leer APP (ubicación) desde claims
            var appClaim = User.FindFirst("APP")?.Value;
            if (!int.TryParse(appClaim, out var ubicacion))
                return BadRequest("No se pudo determinar la ubicación del usuario (claim APP).");

            // 1.2 Llamar helper (nuevo) que usa SP y devuelve idPerfil + nombre completo
            var (idPerfil, nombreCompleto, nomusuario) = await GetPerfilYNombreAsync(idUsuario, ubicacion);

            ViewBag.IdUsuario = idUsuario;
            ViewBag.NombreCompleto = nombreCompleto;
            ViewBag.nomusuario = nomusuario;

            // Si tu ListarMenusEstado espera 'ubicacion' como string, dejamos ToString()
            var items = await ListarMenusEstado(idUsuario, idPerfil, ubicacion.ToString());

            return View(items);
        }

        [HttpPost]
        public async Task<IActionResult> SetOverrideMenu(int idUsuario, int idMenu, string permiso) // HEREDA/ALLOW/DENY
        {
            using var cn = new SqlConnection(_cs);
            await cn.OpenAsync();

            if (permiso == "HEREDA")
            {
                using var cmd = new SqlCommand("dbo.sp_QuitarOverrideMenu", cn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                cmd.Parameters.AddWithValue("@IdMenu", idMenu);
                await cmd.ExecuteNonQueryAsync();
            }
            else
            {
                using var cmd = new SqlCommand("dbo.sp_GuardarOverrideMenu", cn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                cmd.Parameters.AddWithValue("@IdMenu", idMenu);
                cmd.Parameters.AddWithValue("@Permiso", permiso);
                cmd.Parameters.AddWithValue("@UsuarioCrea", User.Identity?.Name ?? "sistema");
                await cmd.ExecuteNonQueryAsync();
            }
            return Ok();
        }

        private async Task<(int idPerfil, string nombreCompleto, string nomusuario)>
                GetPerfilYNombreAsync(int idUsuario, int ubicacion)
        {
            using var cn = new SqlConnection(_cs); // _cs: cadena a BDTrabajoSocial (o donde esté el SP)
            await cn.OpenAsync();

            using var cmd = new SqlCommand("dbo.sp_Seg_UsuarioPerfilYNombre", cn)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };
            cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;
            cmd.Parameters.Add("@Ubicacion", SqlDbType.Int).Value = ubicacion;

            using var rd = await cmd.ExecuteReaderAsync();
            if (await rd.ReadAsync())
            {
                var idPerfil = rd.GetInt32(rd.GetOrdinal("IdPerfil"));
                var idxNom = rd.GetOrdinal("NombreCompleto");
                var nomusu = rd.GetOrdinal("NomUsuario");
                var nombre = rd.IsDBNull(idxNom) ? "" : rd.GetString(idxNom);
                var nomusuario = rd.GetString(nomusu);
                return (idPerfil, nombre, nomusuario);
            }

            // No hay cruce usuario-ubicación
            return (0, string.Empty, string.Empty);
        }



        private async Task<List<MenuEstadoDto>> ListarMenusEstado(int idUsuario, int idPerfil, string? ubicacion)
        {
            var r = new List<MenuEstadoDto>();
            using var cn = new SqlConnection(_cs);
            await cn.OpenAsync();
            using var cmd = new SqlCommand("dbo.sp_ListarMenusConEstadoParaUsuario", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
            cmd.Parameters.AddWithValue("@IdPerfil", idPerfil);
            cmd.Parameters.AddWithValue("@Ubicacion", (object?)ubicacion ?? System.DBNull.Value);

            using var rd = await cmd.ExecuteReaderAsync();
            while (await rd.ReadAsync())
            {
                r.Add(new MenuEstadoDto
                {
                    IdMenu = rd.GetInt32(0),
                    Titulo = rd.GetString(1),
                    Icono = rd.IsDBNull(2) ? null : rd.GetString(2),
                    Url = rd.IsDBNull(3) ? null : rd.GetString(3),
                    Orden = rd.GetInt32(4),
                    IdPadre = rd.IsDBNull(5) ? (int?)null : rd.GetInt32(5),
                    Estado = rd.GetString(6) // HEREDA/ALLOW/DENY
                });
            }
            return r;
        }

        public class MenuEstadoDto
        {
            public int IdMenu { get; set; }
            public string Titulo { get; set; } = "";
            public string? Icono { get; set; }
            public string? Url { get; set; }
            public int Orden { get; set; }
            public int? IdPadre { get; set; }
            public string Estado { get; set; } = "HEREDA";
        }

        // DTO para la tabla de resultados
        public class UsuarioRowDto
        {
            public int? IdUsuario { get; set; }
            public string? Usuario { get; set; } = "";
            public string? NombreCompleto { get; set; }
            public string? Perfil { get; set; } = ""; 
            public string? Unidad { get; set; }
            public string? EsActivo { get; set; }
        }

        // GET: /Seguridad/BuscarUsuarios
        [HttpGet]
        [Authorize(Roles = "Admin,Supervisor")]
        public async Task<IActionResult> BuscarUsuarios(string? q, string? soloActivos)
        {
            var model = await BuscarUsuariosInterno(q, soloActivos, 14);
            ViewBag.Term = q ?? "";
            ViewBag.SoloActivos = soloActivos;
            return View(model); // Views/Seguridad/BuscarUsuarios.cshtml
        }

        // helper ADO.NET
        private async Task<List<UsuarioRowDto>> BuscarUsuariosInterno(string? term, string? soloActivos, int? IdBDAcceso)
        {
            var list = new List<UsuarioRowDto>();
            using var cn = new SqlConnection(_cs);
            if (IdBDAcceso is null) IdBDAcceso = 14;
            await cn.OpenAsync();

            using var cmd = new SqlCommand("dbo.sp_BuscarUsuarios", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@Term", (object?)term ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@SoloActivos", (object?)soloActivos ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@IdBDAcceso", (object?)IdBDAcceso ?? DBNull.Value);

            using var rd = await cmd.ExecuteReaderAsync();
            while (await rd.ReadAsync())
            {
                list.Add(new UsuarioRowDto
                {
                    IdUsuario = rd.GetInt32(rd.GetOrdinal("IdUsuario")),
                    Usuario = rd.GetString(rd.GetOrdinal("NomUsuario")),
                    NombreCompleto = rd.GetString(rd.GetOrdinal("NombreCompleto")),
                    Perfil = rd.GetString(rd.GetOrdinal("Perfil")), 
                    Unidad = rd.GetString(rd.GetOrdinal("Unidad")),
                    EsActivo = rd.GetString(rd.GetOrdinal("Estatus"))
                });
            }
            return list;
        }

    }
}
