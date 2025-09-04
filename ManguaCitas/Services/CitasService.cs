using ManguaCitas.Data.TrabajoSocial;
using ManguaCitas.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Data;

namespace ManguaCitas.Services
{
    public class CitasService
    {
        private readonly TrabajoSocialContext _context;
        private readonly string? _connectionString;

        public CitasService(TrabajoSocialContext context, IConfiguration configuration)
        {
            _context = context;
            _connectionString = configuration.GetConnectionString("TrabajoSocial");
        }

        public List<CitaEvento> ObtenerCitasPorRango(DateTime fechaInicio, DateTime fechaFin)
        {
            return _context.Set<CitaEvento>()
                .FromSqlInterpolated($"EXEC SP_TraeDatosCitas {fechaInicio}, {fechaFin}")
                .ToList();
        }

        public async Task<PacienteInfoDto?> ObtenerDatosPacientePorNHC(string nhc)
        {
            using var connection = new SqlConnection(_connectionString);
            var command = new SqlCommand("sp_ObtenerDatosPacientePorNHC", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.AddWithValue("@NHC", nhc);

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new PacienteInfoDto
                {
                    NHC = reader["NHC"].ToString(),
                    Nombre = reader["Nombre"].ToString(),
                    Apellido = reader["Apellido"].ToString(),
                    FechaNacimiento = Convert.ToDateTime(reader["FechaNacimiento"]),
                    IdMedico = reader["IdMedico"] as int?,
                    NombreMedico = reader["NombreMedico"].ToString()
                };
            }
            return null;
        }

        public async Task<List<MedicoDto>> ObtenerMedicosDisponibles()
        {
            var lista = new List<MedicoDto>();
            using var connection = new SqlConnection(_connectionString);
            var command = new SqlCommand("sp_ObtenerMedicosDisponibles", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                lista.Add(new MedicoDto
                {
                    IdMedico = (int)reader["IdMedico"],
                    Nombre = reader["Nombre"].ToString()
                });
            }
            return lista;
        }

        public async Task<List<HorarioDisponibleDto>> ObtenerHorariosDisponibles(int idMedico, DateTime fechaInicioSemana)
        {
            var lista = new List<HorarioDisponibleDto>();
            using var connection = new SqlConnection(_connectionString);
            var command = new SqlCommand("sp_HorariosDisponiblesPorMedico", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.AddWithValue("@IdMedico", idMedico);
            command.Parameters.AddWithValue("@FechaInicioSemana", fechaInicioSemana);

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                lista.Add(new HorarioDisponibleDto
                {
                    Fecha = Convert.ToDateTime(reader["Fecha"]),
                    IdHorario = (int)reader["IdHorario"],
                    HoraInicio = (TimeSpan)reader["HoraInicio"],
                    HoraFin = (TimeSpan)reader["HoraFin"],
                    Estado = reader["Estado"].ToString()
                });
            }
            return lista;
        }
    }
}
