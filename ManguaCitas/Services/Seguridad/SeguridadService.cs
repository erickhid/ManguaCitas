using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;

namespace ManguaCitas.Services.Seguridad
{
    public class SeguridadService : ISeguridadService
    {
        private readonly string _cs;
        public SeguridadService(IConfiguration cfg)
        {
            _cs = cfg.GetConnectionString("TrabajoSocial"); // ya la tienes
        }

        public async Task<List<MenuItemDto>> ObtenerMenuUsuarioAsync(int idUsuario, int idPerfil, string? ubicacion)
        {
            var list = new List<MenuItemDto>();
            using var cn = new SqlConnection(_cs);
            await cn.OpenAsync();
            using var cmd = new SqlCommand("dbo.sp_MenuEfectivoPorUsuario", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
            cmd.Parameters.AddWithValue("@IdPerfil", idPerfil);
            cmd.Parameters.AddWithValue("@Ubicacion", (object?)ubicacion ?? DBNull.Value);

            using var rd = await cmd.ExecuteReaderAsync();
            while (await rd.ReadAsync())
            {
                var dto = new MenuItemDto
                {
                    IdMenu = rd.GetInt32(rd.GetOrdinal("Id")),
                    Titulo = rd.GetString(rd.GetOrdinal("Titulo")),
                    Icono = rd.IsDBNull(rd.GetOrdinal("IconCSS")) ? null : rd.GetString(rd.GetOrdinal("IconCSS")),
                    Url = rd.IsDBNull(rd.GetOrdinal("Url")) ? null : rd.GetString(rd.GetOrdinal("Url")),
                    Orden = rd.GetInt32(rd.GetOrdinal("Orden")),
                    IdPadre = rd.IsDBNull(rd.GetOrdinal("ParentID")) ? (int?)null : rd.GetInt32(rd.GetOrdinal("ParentID"))
                };
                list.Add(dto);
            }
            return list;
        }
    }
}
