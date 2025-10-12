using ManguaCitas.Data.ManguaSQL;
using ManguaCitas.Data.TrabajoSocial;
using ManguaCitas.Models;
using ManguaCitas.Models.TablasGeneradas;
using ManguaCitas.Services;
using ManguaCitas.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using NuGet.Protocol;
using System.Data;
using System.Data.Common;

namespace ManguaCitas.Controllers
{
    
    public class CitasController : Controller
    {
        private readonly CitasService _citasService;
        private readonly TrabajoSocialContext _context;
        private readonly ManguaSQLContext _contextMangua;

        public CitasController(CitasService citasService, TrabajoSocialContext context, ManguaSQLContext contextMangua)
        {
            _citasService = citasService;
            _context = context;
            _contextMangua = contextMangua;
        }


        [HttpGet]
        public async Task<IActionResult> ObtenerEventos(DateTime startorg, DateTime endorg, string vista, int? IdMedico, int? idEspecialidad)
        {
            var eventos = new List<object>();
            var usuario = HttpContext.User.Identity?.Name;
            var rol = User.IsInRole("Super") ? "Super" :
              User.IsInRole("Admin") ? "Admin" : "Usuario";

            try
            {
                using (var connection = new SqlConnection(_context.Database.GetDbConnection().ConnectionString))
                {
                    await connection.OpenAsync();

                    using (var command = new SqlCommand())
                    {
                        command.Connection = connection;

                        if (vista == "dayGridMonth")
                        {
                            command.CommandText = "sp_CitasResumenMensual"; 
                            command.CommandType = CommandType.StoredProcedure; 
                            command.Parameters.AddWithValue("@FechaInicio", startorg.Date); 
                            command.Parameters.AddWithValue("@FechaFin", endorg.Date); 
                            command.Parameters.AddWithValue("@Usuario", !string.IsNullOrEmpty(usuario) ? (object)usuario : DBNull.Value); 
                            command.Parameters.AddWithValue("@IdMedico", IdMedico.HasValue ? (object)IdMedico.Value : DBNull.Value); 
                            command.Parameters.AddWithValue("@IdEspecialidad", idEspecialidad.HasValue ? (object)idEspecialidad.Value : DBNull.Value); 
                            command.Parameters.AddWithValue("@Rol", !string.IsNullOrEmpty(rol) ? (object)rol : DBNull.Value);

                            using (var reader = await command.ExecuteReaderAsync())
                            {
                                while (await reader.ReadAsync())
                                {
                                    var fecha = reader.GetDateTime(reader.GetOrdinal("Fecha")).Date;
                                    var total = reader.GetInt32(reader.GetOrdinal("TotalCitas"));

                                    bool esNoDisp = false;
                                    var ordND = reader.GetOrdinal("EsNoDisponible");
                                    if (ordND >= 0 && !reader.IsDBNull(ordND))
                                        esNoDisp = reader.GetBoolean(ordND);

                                    // Armado del evento mensual
                                    if (esNoDisp)
                                    {
                                        eventos.Add(new
                                        {
                                            title = "No Disponible",
                                            start = fecha.ToString("yyyy-MM-dd"),
                                            allDay = true,

                                            // útil para que tu JS lo detecte
                                            extendedProps = new { esNoDisponible = true },

                                            // opcional: ya lo mandamos como background gris desde el servidor
                                            display = "background",
                                            backgroundColor = "#e9ecef",
                                            borderColor = "#e9ecef"
                                        });
                                    }
                                    else
                                    {
                                        eventos.Add(new
                                        {
                                            title = total + " citas",
                                            start = fecha.ToString("yyyy-MM-dd"),
                                            allDay = true
                                        });
                                    }
                                }
                            }
                        }
                        else if (vista == "timeGridDay" || vista == "resourceTimeGridDay")
                        {
                            command.CommandText = "sp_CitasDetalleDiario";
                            command.CommandType = CommandType.StoredProcedure;

                            command.Parameters.AddWithValue("@FechaInicio", startorg);
                            command.Parameters.AddWithValue("@FechaFin", endorg);
                            command.Parameters.AddWithValue("@Usuario", !string.IsNullOrEmpty(usuario) ? (object)usuario : DBNull.Value);
                            command.Parameters.AddWithValue("@IdMedico", IdMedico.HasValue ? (object)IdMedico.Value : DBNull.Value);
                            command.Parameters.AddWithValue("@IdEspecialidad", idEspecialidad.HasValue ? (object)idEspecialidad.Value : DBNull.Value);
                            command.Parameters.AddWithValue("@Rol", !string.IsNullOrEmpty(rol) ? (object)rol : DBNull.Value);

                            using (var reader = await command.ExecuteReaderAsync())
                            {
                                while (await reader.ReadAsync())
                                {
                                    // flags tal como hoy
                                    bool atendida = false;
                                    if (!reader.IsDBNull(reader.GetOrdinal("Atendida")))
                                    {
                                        var rawA = reader["Atendida"];
                                        if (rawA is bool ba) atendida = ba;
                                        else if (int.TryParse(rawA.ToString(), out var na)) atendida = (na != 0);
                                    }

                                    bool vitales = false;
                                    if (!reader.IsDBNull(reader.GetOrdinal("VitalesTomados")))
                                    {
                                        var rawV = reader["VitalesTomados"];
                                        if (rawV is bool bv) vitales = bv;
                                        else if (int.TryParse(rawV.ToString(), out var nv)) vitales = (nv != 0);
                                    }

                                    var tipo = reader["Tipo"]?.ToString()?.ToUpperInvariant() ?? "CITA";
                                    var start = Convert.ToDateTime(reader["Start"]).ToString("s");
                                    var end = Convert.ToDateTime(reader["End"]).ToString("s");
                                    var resourceId = Convert.ToInt32(reader["IdMedico"]);

                                    // Color sugerido desde el SP para no “adivinar” aquí
                                    var colorHex = reader["ColorCohorte"]?.ToString();

                                    // Para background events
                                    bool esBackground = (tipo == "DESCANSO" || tipo == "BLOQUEO" || tipo == "AUSENCIA");

                                    // Título seguro (puede venir NULL en descansos/bloqueos/ausencias)
                                    var title = reader["Title"] == DBNull.Value ? tipo : reader["Title"].ToString();

                                    // Construcción del evento:
                                    if (esBackground)
                                    {
                                        eventos.Add(new
                                        {
                                            id = reader["Id"].ToString(),
                                            title = title,
                                            start = start,
                                            end = end,
                                            resourceId = resourceId,
                                            display = "background",
                                            backgroundColor = colorHex,
                                            borderColor = colorHex,
                                            // props mínimas (sin badges)
                                            extendedProps = new
                                            {
                                                tipo = tipo,
                                                nombreMedico = reader["NombreMedico"]?.ToString()
                                            }
                                        });
                                    }
                                    else
                                    {
                                        eventos.Add(new
                                        {
                                            id = reader["Id"].ToString(),
                                            title = reader["Title"].ToString(),
                                            start = start,
                                            end = end,
                                            resourceId = resourceId,
                                            extendedProps = new
                                            {
                                                idPaciente = reader["CodigoPaciente"].ToString(),
                                                nombreMedico = reader["NombreMedico"].ToString(),
                                                colorCohorte = reader["ColorCohorte"].ToString(),
                                                atendida = atendida,
                                                vitales = vitales,
                                                tipo = tipo
                                            }
                                        });
                                    }
                                }
                            }
                        }
                    }
                }

                return Json(eventos);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error trayendo datos: " + ex.Message);
                return Json(eventos);
            }
        }

        public async Task<IActionResult> AgendarCitas()
        {
            
            return View("Agendar");
        }

        private string ObtenerEdad(DateTime fechaNacimiento, DateTime fechaReferencia)
        {
            var cumpleEsteAnio = fechaNacimiento.AddYears(fechaReferencia.Year - fechaNacimiento.Year);
            var años = fechaReferencia.Year - fechaNacimiento.Year;
            if (cumpleEsteAnio > fechaReferencia) años--;
            return años.ToString();
        }

        public IActionResult Calendario()
        {
            var esMedico = User.Claims.FirstOrDefault(c => c.Type == "EsMedico")?.Value ?? "NO";
            var rol = User.IsInRole("Super") ? "Super" :
              User.IsInRole("Admin") ? "Admin" : "Usuario";
            var usuario = HttpContext.User.Identity?.Name;
            var idMedico = ObtenerIdMedicoDesdeUsuario(usuario);

            if (rol == "Usuario" && !string.IsNullOrEmpty(usuario))
            {
                var especialidades = _context.MedicosEspecialidades                    
                    .Select(me => me.IdEspecialidad)
                    .Distinct()
                    .ToList();

                ViewBag.MostrarFiltroEspecialidad = especialidades.Count > 1;
            }


            ViewBag.EsMedico = esMedico;
            ViewBag.Rol = rol;

            if (rol == "Super" || rol == "Admin")
            {
                // Suponiendo que tienes un contexto y clase MedicoViewModel:
                var listaMedicos = _context.Medicos
                    .Where(m => m.EstatusMedico) // si aplica
                    .Select(m => new MedicoViewModel
                    {
                        IdMedico = m.IdMedico,
                        NombreMedico = m.Nombre
                    })
                    .ToList();

                ViewBag.Medicos = listaMedicos;
            }

            return View();
        }

        private int? ObtenerIdMedicoDesdeUsuario(string usuario)
        {
            if (string.IsNullOrEmpty(usuario))
                return null;

            var idMedico = _context.Medicos
                .Where(m => m.UsuarioMedico == usuario)
                .Select(m => (int?)m.IdMedico)
                .FirstOrDefault();

            return idMedico;
        }

        [HttpPost]
        public IActionResult CrearCita(int PacienteId, int HorarioCitaId, DateTime Fecha)
        {
            if (Fecha.Date < DateTime.Today)
            {
                return BadRequest("No se pueden crear citas en fechas pasadas.");
            }

            try
            {
                _context.Database.ExecuteSqlInterpolated($@"
            EXEC usp_CrearCita {PacienteId}, {HorarioCitaId}, {Fecha}");

                return Ok(); // código 200 para AJAX
            }
            catch
            {
                return StatusCode(500); // para que el AJAX entre al bloque de error
            }
        }

        [HttpGet]
        public IActionResult HorariosDisponibles(DateTime fecha)
        {
            // Consulta SQL que trae los horarios que NO están ocupados ese día
            var horariosOcupados = _context.PacCitas
                .Where(c => c.FechaProximaVisita == fecha)
                .Select(c => c.IdHorario)
                .ToList();

            var disponibles = _context.HorariosJornadaCitas
                .Where(h => !horariosOcupados.Contains(h.IdBloqueH))
                .OrderBy(h => h.HoraIni)
                .ToList();

            return Json(disponibles);
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerMedicosComoRecursos(int? IdMedico = null, int? idEspecialidad = null, DateTime? fecha = null)
        {
            var fechaEvaluada = fecha ?? DateTime.Today;
            var usuario = HttpContext.User.Identity?.Name;
            var rol = User.IsInRole("Super") ? "Super" :
              User.IsInRole("Admin") ? "Admin" : "Usuario";

            try
            {
                var recursos = new List<object>();

                using (var connection = _context.Database.GetDbConnection())
                {
                    await connection.OpenAsync();

                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "sp_ObtenerMedicosDisponibles_ComoRecursos";
                        command.CommandType = CommandType.StoredProcedure;

                        var fechaParam = command.CreateParameter();
                        fechaParam.ParameterName = "@Fecha";
                        fechaParam.Value = fechaEvaluada;
                        command.Parameters.Add(fechaParam);

                        var usuarioParam = command.CreateParameter();
                        usuarioParam.ParameterName = "@Usuario";
                        usuarioParam.Value = !string.IsNullOrEmpty(usuario) ? (object)usuario : DBNull.Value;
                        command.Parameters.Add(usuarioParam);

                        var idMedicoParam = command.CreateParameter();
                        idMedicoParam.ParameterName = "@IdMedico";
                        idMedicoParam.Value = IdMedico.HasValue ? (object)IdMedico.Value : DBNull.Value;
                        command.Parameters.Add(idMedicoParam);

                        var idEspecialidadParam = command.CreateParameter();
                        idEspecialidadParam.ParameterName = "@IdEspecialidad";
                        idEspecialidadParam.Value = idEspecialidad.HasValue ? (object)idEspecialidad.Value : DBNull.Value;
                        command.Parameters.Add(idEspecialidadParam);

                        var rolParam = command.CreateParameter();
                        rolParam.ParameterName = "@Rol";
                        rolParam.Value = !string.IsNullOrEmpty(rol) ? (object)rol : DBNull.Value;
                        command.Parameters.Add(rolParam);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                int id = reader.GetInt32(reader.GetOrdinal("id"));
                                string title = reader.GetString(reader.GetOrdinal("title"));

                                string estado = TryGetString(reader, "estado");
                                string color = TryGetString(reader, "color");
                                string textColor = TryGetString(reader, "textColor");
                                int? citasDia = TryGetInt(reader, "citasDia");

                                recursos.Add(new
                                {
                                    id,
                                    title,
                                    estado,
                                    color,
                                    textColor,
                                    citasDia
                                });
                            }
                        }
                    }
                }

                return Json(recursos);
            }
            catch (Exception e)
            {
                return Json(new
                {
                    success = false,
                    message = "Error llamando al procedimiento almacenado: " + e.Message
                });
            }
        }

        static string TryGetString(DbDataReader r, string column)
        {
            try
            {
                int ord = r.GetOrdinal(column);
                return r.IsDBNull(ord) ? null : r.GetString(ord);
            }
            catch (IndexOutOfRangeException)
            {
                return null;
            }
        }

        static int? TryGetInt(DbDataReader r, string column)
        {
            try { var i = r.GetOrdinal(column); return r.IsDBNull(i) ? (int?)null : r.GetInt32(i); }
            catch { return null; }
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerMedicosPorEspecialidad(int idEspecialidad)
        {
            var lista = new List<object>();

            using (var conn = new SqlConnection(_context.Database.GetDbConnection().ConnectionString))
            using (var cmd = new SqlCommand("sp_ObtenerMedicosPorEspecialidad", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdEspecialidad", idEspecialidad);

                await conn.OpenAsync();

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        lista.Add(new
                        {
                            id = reader.GetInt32(0),
                            nombre = reader.GetString(1)
                        });
                    }
                }
            }

            return Json(lista);
        }

        [HttpGet]
        public IActionResult FuturasPorNHC()
        {
            var vm = new CitasFuturasVM();
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> FuturasPorNHC(string nhc)
        {
            var vm = new CitasFuturasVM { NHC = nhc?.Trim() ?? "" };

            if (string.IsNullOrWhiteSpace(vm.NHC))
            {
                ModelState.AddModelError(nameof(vm.NHC), "Ingrese un NHC.");
                return View(vm);
            }

            // 1) Datos básicos del paciente
            vm.PacienteTS = (await _context.Set<PacientesTSDto>()
                .FromSqlInterpolated($@"EXEC dbo.sp_TS_ObtenerDatosPaciente_Modal 
                                        @IdPaciente={DBNull.Value}, 
                                        @NHC={vm.NHC}")
                .AsNoTracking()
                .ToListAsync())
                .FirstOrDefault();

            // 2) Citas futuras
            var citas = await _context.Set<CitaFuturaDto>()
                .FromSqlInterpolated($@"EXEC dbo.sp_CitasFuturasPorNHC @NHC={vm.NHC}")
                .AsNoTracking()
                .ToListAsync();

            // 3) Agrupación/orden en memoria
            vm.GruposPorFecha = citas
                .GroupBy(c => c.FechaProximaCita)
                .OrderBy(g => g.Key)
                .ToDictionary(
                    g => g.Key!.Value,
                    g => g.OrderBy(x => x.HoraIni).ToList()
                );

            return View(vm);
        }

        public IActionResult Reasignar()
        {
            return View();
        }

    }
}
