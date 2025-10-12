using ManguaCitas.Data.ManguaSQL;
using ManguaCitas.Data.TrabajoSocial;
using ManguaCitas.Models;
using ManguaCitas.Models.TrabajoSocial;
using ManguaCitas.Services;
using ManguaCitas.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Data;
using System.Security.Claims;

namespace ManguaCitas.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class CitasApiController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly TrabajoSocialContext _context;
        private readonly ManguaSQLContext _contextPacBasales;
        private readonly ICitasFuturasService _service;

        public CitasApiController(IConfiguration config, TrabajoSocialContext context, ManguaSQLContext contextPacBasales, ICitasFuturasService service)
        {
            _config = config;
            _context = context;
            _contextPacBasales = contextPacBasales;
            _service = service;
        }        

        [HttpPost("GuardarCita")]
        public async Task<IActionResult> GuardarCita([FromBody] GuardarCitaRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { ok = false, mensaje = "Datos incompletos." });

            try
            {
                await using var conn = new SqlConnection(_config.GetConnectionString("TrabajoSocial"));
                await conn.OpenAsync();

                await using var cmd = new SqlCommand("sp_GuardarCita", conn)
                {
                    CommandType = CommandType.StoredProcedure,
                    CommandTimeout = 30
                };

                // IdCita (nullable)
                var pIdCita = cmd.Parameters.Add("@IdCita", SqlDbType.Int);
                pIdCita.Value = (object?)request.IdCita ?? DBNull.Value;

                // NHC
                cmd.Parameters.Add("@NHC", SqlDbType.VarChar, 20).Value = request.NHC ?? string.Empty;

                // IdMedico
                cmd.Parameters.Add("@IdMedico", SqlDbType.Int).Value = request.IdMedico;

                // Fecha (enviar ISO yyyy-MM-dd para facilitar el TRY_CONVERT 23)
                string fechaIso;
                if (request.Fecha is DateTime dt)
                    fechaIso = dt.ToString("yyyy-MM-dd");
                else
                    fechaIso = request.Fecha?.ToString() ?? string.Empty; // si ya viene string, el SP lo intenta parsear
                cmd.Parameters.Add("@Fecha", SqlDbType.VarChar, 20).Value = fechaIso;

                // IdHorario
                cmd.Parameters.Add("@IdHorario", SqlDbType.Int).Value = request.IdHorario;

                // UsuarioRegistro
                cmd.Parameters.Add("@UsuarioRegistro", SqlDbType.VarChar, 50).Value =
                    string.IsNullOrWhiteSpace(request.UsuarioRegistro)
                        ? (User?.Identity?.Name ?? "sistema")
                        : request.UsuarioRegistro;

                // IdEspecialidad
                cmd.Parameters.Add("@IdEspecialidad", SqlDbType.Int).Value = request.IdEspecialidad;

                // MotivoCambio (nullable)
                var pMotivo = cmd.Parameters.Add("@MotivoCambio", SqlDbType.NVarChar, 200);
                pMotivo.Value = (object?)request.MotivoCambio ?? DBNull.Value;

                // IdMotivoCambio (nullable)
                var pIdMotivoCambio = cmd.Parameters.Add("@IdMotivoCambio", SqlDbType.Int);
                pIdMotivoCambio.Value = (object?)request.IdMotivoCambio ?? DBNull.Value;

                await cmd.ExecuteNonQueryAsync();

                var mensaje = request.IdCita.HasValue ? "Cita actualizada exitosamente." : "Cita guardada exitosamente.";
                return Ok(new { ok = true, mensaje });
            }
            catch (SqlException ex) // errores del motor SQL
            {
                // Colisiones / contienda conocidas → 409 Conflict
                if ((ex.Number >= 50000 && ex.Number < 50100) || ex.Number is 2601 or 2627 or 1205)                               // deadlock víctima
                {
                    // Mensaje claro para el cliente (sin stack trace)
                    return Conflict(new { ok = false, codigo = ex.Number, mensaje = ex.Message });
                }

                // Otros errores SQL → 500
                return StatusCode(500, new { ok = false, mensaje = "Error al guardar la cita (SQL).", detalle = ex.Message });
            }
            catch (Exception ex)
            {
                // Errores no-SQL → 500
                return StatusCode(500, new { ok = false, mensaje = "Error al guardar la cita.", detalle = ex.Message });
            }
        }

        [HttpGet("MotivosCambio")]
        public async Task<IActionResult> MotivosCambio()
        {
            var lista = new List<MotivoCambioDto>();

            try
            {
                await using var conn = new SqlConnection(_config.GetConnectionString("TrabajoSocial"));
                await conn.OpenAsync();

                await using var cmd = new SqlCommand("sp_MotivosCambioCitas_ListarActivos", conn)
                {
                    CommandType = CommandType.StoredProcedure,
                    CommandTimeout = 30
                };

                await using var rdr = await cmd.ExecuteReaderAsync();
                while (await rdr.ReadAsync())
                {
                    lista.Add(new MotivoCambioDto
                    {
                        IdMotivoCambio = rdr.GetInt32(0),
                        DescripcionMotivoCambio = rdr.GetString(1)
                    });
                }

                return Ok(lista);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { ok = false, mensaje = "Error al obtener motivos", detalle = ex.Message });
            }
        }

        [HttpGet("ObtenerPacienteYMedico")]
        public async Task<IActionResult> ObtenerPacienteYMedico(string nhc)
        {
            using var conn = new SqlConnection(_config.GetConnectionString("TrabajoSocial"));
            using var cmd = new SqlCommand("sp_ObtenerDatosPacienteYMedico", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@NHC", nhc);
            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            object paciente = null;
            var especialidades = new List<object>();

            // Primer resultset: datos del paciente
            if (await reader.ReadAsync())
            {
                paciente = new
                {
                    nhc = reader["NHC"].ToString(),
                    nombre = reader["Nombre"].ToString(),
                    apellido = reader["Apellido"].ToString(),
                    fechaNacimiento = reader["FechaNacimiento"]?.ToString(),
                    dpi = reader["DPI"]?.ToString(),
                    nhcHospital = reader["NHC_Hospital"]?.ToString(),
                    edad = reader["Edad"]?.ToString(),
                    direccion = reader["Direccion"]?.ToString(),
                    telefono = reader["Telefono"]?.ToString(),
                    entregoDpi = reader["EntregoDPI"]?.ToString(),
                    observaciones = reader["Observaciones"]?.ToString(),
                    idMedico = reader["IdMedico"]?.ToString(), // Médico general si lo tuviera
                    NombreMedico = reader["NombreMedico"]?.ToString(),
                    idpaciente = (int)reader["IdPaciente"]
                };
            }

            // Segundo resultset: especialidades (todas, con Pertenece)
            if (await reader.NextResultAsync())
            {
                while (await reader.ReadAsync())
                {
                    especialidades.Add(new
                    {
                        idEspecialidad = (int)reader["IdEspecialidad"],
                        nombreEspecialidad = reader["NombreEspecialidad"].ToString(),
                        pertenece = (int)reader["Pertenece"]
                    });
                }
            }

            return Ok(new { paciente, especialidades });
        }


        [HttpGet("HorariosDisponiblesSemana")]
        public async Task<IActionResult> HorariosDisponiblesSemana(int idMedico, DateTime fechaInicio)
        {
            using var conn = new SqlConnection(_config.GetConnectionString("TrabajoSocial"));
            using var cmd = new SqlCommand("sp_HorariosDisponiblesSemana", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@IdMedico", idMedico);
            cmd.Parameters.AddWithValue("@FechaInicio", fechaInicio);

            var horarios = new List<object>();
            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                horarios.Add(new
                {
                    fecha = ((DateTime)reader["Fecha"]).ToString("yyyy-MM-dd"),
                    idHorario = (int)reader["IdHorario"],
                    horaInicio = ((TimeSpan)reader["HoraInicio"]).ToString(@"hh\:mm"),
                    horaFin = ((TimeSpan)reader["HoraFin"]).ToString(@"hh\:mm"),
                    estado = reader["Estado"].ToString()
                });
            }

            return Ok(horarios);
        }

        [HttpPost("HorariosDisponiblesPorFechas")]
        public async Task<IActionResult> HorariosDisponiblesPorFechas([FromBody] HorariosPorFechasRequest request)
        {
            using var conn = new SqlConnection(_config.GetConnectionString("TrabajoSocial"));
            using var cmd = new SqlCommand("sp_HorariosDisponiblesRango", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            // Crear DataTable para enviar fechas como tipo tabla
            var fechasTable = new DataTable();
            fechasTable.Columns.Add("Fecha", typeof(DateTime));
            fechasTable.Columns.Add("Estado", typeof(string));

            foreach (var f in request.Fechas)
            {
                var fecha = (f.Fecha is DateTime dt) ? dt : Convert.ToDateTime(f.Fecha);
                fechasTable.Rows.Add(fecha.Date, f.Estado ?? "Disponible"); // Usa "Disponible" por defecto si no viene
            }

            cmd.Parameters.AddWithValue("@IdMedico", request.IdMedico);
            var fechasParam = cmd.Parameters.AddWithValue("@Fechas", fechasTable);
            fechasParam.SqlDbType = SqlDbType.Structured;
            fechasParam.TypeName = "FechaCitaTableType";
            cmd.Parameters.AddWithValue("@IdEspecialidad", request.IdEspecialidad ?? (object)DBNull.Value);

            var horarios = new List<object>();
            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                horarios.Add(new
                {
                    fecha = ((DateTime)reader["Fecha"]).ToString("yyyy-MM-dd"),
                    idHorario = (int)reader["IdHorario"],
                    horaInicio = ((TimeSpan)reader["HoraInicio"]).ToString(@"hh\:mm"),
                    horaFin = ((TimeSpan)reader["HoraFin"]).ToString(@"hh\:mm"),
                    estado = reader["Estado"].ToString()
                });
            }

            return Ok(horarios);
        }

        public class HorariosPorFechasRequest
        {
            public int IdMedico { get; set; }
            public int? IdEspecialidad { get; set; }
            public List<FechaEstado> Fechas { get; set; }
        }

        public class FechaEstado
        {
            public DateTime Fecha { get; set; }
            public string Estado { get; set; }
        }

        [HttpGet("FechasNoDisponibles")]
        public async Task<IActionResult> ObtenerFechasNoDisponibles([FromQuery] DateTime fechaReferencia)
        {
            int anio = fechaReferencia.Year;
            var fechas = new List<string>();

            await using (var connection = _context.Database.GetDbConnection())
            {
                await connection.OpenAsync();

                await using (var command = connection.CreateCommand())
                {
                    command.CommandText = "sp_ObtenerFechasNoDisponibles";
                    command.CommandType = CommandType.StoredProcedure;

                    // Agrega parámetro seguro para prevenir SQL Injection
                    var parametro = command.CreateParameter();
                    parametro.ParameterName = "@Anio";
                    parametro.DbType = DbType.Int32;
                    parametro.Value = anio;
                    command.Parameters.Add(parametro);

                    await using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            fechas.Add(reader.GetString(0)); // Asegúrate de que la columna sea tipo string en el procedimiento
                        }
                    }
                }
            }

            return Ok(fechas);
        }

        [HttpPost("obtenerDiasHabilesDesde")]
        public async Task<IActionResult> ObtenerDiasHabilesDesde([FromBody] DiasHabilesRequest request)
        {
            var resultado = new List<DiasHabilesResponse>();

            await using (var connection = _context.Database.GetDbConnection())
            {
                await connection.OpenAsync();

                await using (var command = connection.CreateCommand())
                {
                    command.CommandText = "sp_ObtenerDiasHabilesDesde";
                    command.CommandType = CommandType.StoredProcedure;

                    var paramFechaBase = command.CreateParameter();
                    paramFechaBase.ParameterName = "@FechaBase";
                    paramFechaBase.DbType = DbType.Date;
                    paramFechaBase.Value = DateTime.TryParse(request.FechaBase, out DateTime FechaBase) ? (object)FechaBase : DBNull.Value;
                    command.Parameters.Add(paramFechaBase);

                    var paramDiasAntes = command.CreateParameter();
                    paramDiasAntes.ParameterName = "@DiasAntes";
                    paramDiasAntes.DbType = DbType.Int32;
                    paramDiasAntes.Value = (object?)request.DiasAntes ?? DBNull.Value;
                    command.Parameters.Add(paramDiasAntes);

                    var paramDiasDespues = command.CreateParameter();
                    paramDiasDespues.ParameterName = "@DiasDespues";
                    paramDiasDespues.DbType = DbType.Int32;
                    paramDiasDespues.Value = (object?)request.DiasDespues ?? DBNull.Value;
                    command.Parameters.Add(paramDiasDespues);

                    var paramFechaReferencia = command.CreateParameter();
                    paramFechaReferencia.ParameterName = "@FechaReferencia";
                    paramFechaReferencia.DbType = DbType.Date;
                    paramFechaReferencia.Value = DateTime.TryParse(request.FechaReferencia, out DateTime fechaReferencia) ? (object)fechaReferencia : DBNull.Value;
                    command.Parameters.Add(paramFechaReferencia);

                    var paramIdMedico = command.CreateParameter();
                    paramIdMedico.ParameterName = "@IdMedico";
                    paramIdMedico.DbType = DbType.Int32;
                    paramIdMedico.Value = (object?)request.IdMedico ?? DBNull.Value;
                    command.Parameters.Add(paramIdMedico);

                    var paramMaxDias = command.CreateParameter();
                    paramMaxDias.ParameterName = "@MaxDiasCalendario";
                    paramMaxDias.DbType = DbType.Int32;
                    paramMaxDias.Value = (object?)request.MaxDiasCalendario ?? DBNull.Value;
                    command.Parameters.Add(paramMaxDias);

                    await using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            resultado.Add(new DiasHabilesResponse
                            {
                                Fecha = reader.GetString(0),     // 'YYYY-MM-DD'
                                Estado = reader.GetString(1)     // 'Disponible' o 'No disponible'
                            });
                        }
                    }
                }
            }

            return Ok(resultado);
        }

        public class FechasConEspecialidadRequest
        {
            public int? IdEspecialidad { get; set; }
            public List<FechaEstado> Fechas { get; set; }
        }

        [HttpPost("HorariosDisponiblesTodosMedicos")]
        public async Task<IActionResult> HorariosDisponiblesTodosMedicos([FromBody] FechasConEspecialidadRequest request)
        {
            var horarios = new List<object>();

            await using var conn = new SqlConnection(_config.GetConnectionString("TrabajoSocial"));
            await conn.OpenAsync();

            var fechasTable = new DataTable();
            fechasTable.Columns.Add("Fecha", typeof(DateTime));
            fechasTable.Columns.Add("Estado", typeof(string));

            foreach (var f in request.Fechas)
            {
                var fecha = (f.Fecha is DateTime dt) ? dt : Convert.ToDateTime(f.Fecha);
                fechasTable.Rows.Add(fecha.Date, f.Estado ?? "Disponible");
            }

            using var cmd = new SqlCommand("sp_HorariosDisponiblesTodos", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            var fechasParam = cmd.Parameters.AddWithValue("@Fechas", fechasTable);
            fechasParam.SqlDbType = SqlDbType.Structured;
            fechasParam.TypeName = "FechaCitaTableType";

            cmd.Parameters.AddWithValue("@IdEspecialidad", (object?)request.IdEspecialidad ?? DBNull.Value);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                horarios.Add(new
                {
                    fecha = ((DateTime)reader["Fecha"]).ToString("yyyy-MM-dd"),
                    idHorario = (int)reader["IdHorario"],
                    horaInicio = ((TimeSpan)reader["HoraInicio"]).ToString(@"hh\:mm"),
                    medicosDisponibles = reader["MedicosDisponibles"].ToString(),
                    nombresDisponibles = reader["NombresDisponibles"].ToString(),
                    cantidadDisponibles = (int)reader["CantidadDisponibles"],
                    estado = reader["Estado"].ToString()
                });
            }

            return Ok(horarios);
        }

        // En tu mismo controlador de Horarios (o uno de Citas)
        public record CitasPorMedicoRequest(DateTime Fecha, int? IdEspecialidad);
        public record CitasPorMedicoResponse(Dictionary<string, int> Cargas);

        [HttpPost("CitasPorMedico")]
        public async Task<IActionResult> CitasPorMedico([FromBody] CitasPorMedicoRequest req)
        {
            var cargas = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            await using var conn = new SqlConnection(_config.GetConnectionString("TrabajoSocial"));
            await conn.OpenAsync();

            // Cuenta citas por médico en esa fecha (filtra especialidad si la usas en PAC_CitasGeneral)
            var sql = @"
                SELECT pc.IdMedico, COUNT(*) AS Citas
                FROM PAC_CitasGeneral pc
                WHERE pc.FechaProximaVisita = @Fecha
                  AND (@IdEspecialidad IS NULL OR pc.IdEspecialidad = @IdEspecialidad)
                GROUP BY pc.IdMedico;";

            await using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Fecha", req.Fecha.Date);
            cmd.Parameters.AddWithValue("@IdEspecialidad", (object?)req.IdEspecialidad ?? DBNull.Value);

            await using var rd = await cmd.ExecuteReaderAsync();
            while (await rd.ReadAsync())
            {
                var id = rd["IdMedico"].ToString()!;
                var c = (int)rd["Citas"];
                cargas[id] = c;
            }

            return Ok(new CitasPorMedicoResponse(cargas));
        }

        [HttpGet("ObtenerDatosPacienteTS/{idPaciente}")]
        public async Task<IActionResult> ObtenerDatosPacienteTS(int idPaciente)
        {
            try
            {
                // Cadena hacia BDTrabajoSocial (donde está el SP)
                using var cn = new SqlConnection(_config.GetConnectionString("TrabajoSocial"));
                await cn.OpenAsync();

                using var cmd = new SqlCommand("dbo.sp_TS_ObtenerDatosPaciente_Modal", cn)
                {
                    CommandType = CommandType.StoredProcedure,
                    CommandTimeout = 30 // segundos
                };
                cmd.Parameters.Add("@IdPaciente", SqlDbType.Int).Value = idPaciente;

                using var rd = await cmd.ExecuteReaderAsync();

                if (!rd.HasRows)
                    return NotFound("Paciente no encontrado");

                if (await rd.ReadAsync())
                {
                    // Indices (mejor perf + control de nulls)
                    int iIdPaciente = rd.GetOrdinal("IdPaciente");
                    int iNHC = rd.GetOrdinal("NHC");
                    int iDireccion = rd.GetOrdinal("Direccion");
                    int iObs = rd.GetOrdinal("Observaciones");
                    int iIdPais = rd.GetOrdinal("IdPais");
                    int iIdDepto = rd.GetOrdinal("IdDepartamento");
                    int iIdMuni = rd.GetOrdinal("IdMunicipio");
                    int iIdZona = rd.GetOrdinal("IdZona");
                    int iPaisDesc = rd.GetOrdinal("PaisDescripcion");
                    int iDeptoDesc = rd.GetOrdinal("DepartamentoDescripcion");
                    int iMuniDesc = rd.GetOrdinal("MunicipioDescripcion");
                    int iZonaDesc = rd.GetOrdinal("ZonaDescripcion");
                    int iTel1 = rd.GetOrdinal("Telefono1");
                    int iTel2 = rd.GetOrdinal("Telefono2");
                    int iTel3 = rd.GetOrdinal("Telefono3");
                    int iTel4 = rd.GetOrdinal("Telefono4");
                    int iPer1 = rd.GetOrdinal("PerteneceTelefono1");
                    int iPer2 = rd.GetOrdinal("PerteneceTelefono2");
                    int iPer3 = rd.GetOrdinal("PerteneceTelefono3");
                    int iPer4 = rd.GetOrdinal("PerteneceTelefono4");
                    int iCon1 = rd.GetOrdinal("ConoceTXTelefono1");
                    int iCon2 = rd.GetOrdinal("ConoceTXTelefono2");
                    int iCon3 = rd.GetOrdinal("ConoceTXTelefono3");
                    int iCon4 = rd.GetOrdinal("ConoceTXTelefono4");
                    int iEntregoDpi = rd.GetOrdinal("EntregoDPI");

                    var dto = new
                    {
                        IdPaciente = rd.GetInt32(iIdPaciente),
                        Nhc = rd.IsDBNull(iNHC) ? null : rd.GetString(iNHC),
                        Direccion = rd.IsDBNull(iDireccion) ? null : rd.GetString(iDireccion),
                        Observaciones = rd.IsDBNull(iObs) ? null : rd.GetString(iObs),
                        IdPais = rd.IsDBNull(iIdPais) ? (int?)null : rd.GetInt32(iIdPais),
                        IdDepartamento = rd.IsDBNull(iIdDepto) ? (int?)null : rd.GetInt32(iIdDepto),
                        IdMunicipio = rd.IsDBNull(iIdMuni) ? (int?)null : rd.GetInt32(iIdMuni),
                        IdZona = rd.IsDBNull(iIdZona) ? (int?)null : rd.GetInt32(iIdZona),
                        PaisDescripcion = rd.IsDBNull(iPaisDesc) ? null : rd.GetString(iPaisDesc),
                        DepartamentoDescripcion = rd.IsDBNull(iDeptoDesc) ? null : rd.GetString(iDeptoDesc),
                        MunicipioDescripcion = rd.IsDBNull(iMuniDesc) ? null : rd.GetString(iMuniDesc),
                        ZonaDescripcion = rd.IsDBNull(iZonaDesc) ? null : rd.GetString(iZonaDesc),
                        Telefono1 = rd.IsDBNull(iTel1) ? null : rd.GetString(iTel1),
                        Telefono2 = rd.IsDBNull(iTel2) ? null : rd.GetString(iTel2),
                        Telefono3 = rd.IsDBNull(iTel3) ? null : rd.GetString(iTel3),
                        Telefono4 = rd.IsDBNull(iTel4) ? null : rd.GetString(iTel4),
                        PerteneceTelefono1 = rd.IsDBNull(iPer1) ? null : rd.GetString(iPer1),
                        PerteneceTelefono2 = rd.IsDBNull(iPer2) ? null : rd.GetString(iPer2),
                        PerteneceTelefono3 = rd.IsDBNull(iPer3) ? null : rd.GetString(iPer3),
                        PerteneceTelefono4 = rd.IsDBNull(iPer4) ? null : rd.GetString(iPer4),
                        ConoceTxTelefono1 = rd.IsDBNull(iCon1) ? null : rd.GetString(iCon1),
                        ConoceTxTelefono2 = rd.IsDBNull(iCon2) ? null : rd.GetString(iCon2),
                        ConoceTxTelefono3 = rd.IsDBNull(iCon3) ? null : rd.GetString(iCon3),
                        ConoceTxTelefono4 = rd.IsDBNull(iCon4) ? null : rd.GetString(iCon4),
                        EntregoDpi = rd.IsDBNull(iEntregoDpi) ? null : rd.GetString(iEntregoDpi)
                    };

                    return Ok(dto);
                }

                return NotFound("Paciente no encontrado");
            }
            catch (SqlException ex) // Microsoft.Data.SqlClient.SqlException
            {
                // Detalle útil para diagnóstico (evalúa ocultar en producción)
                var detalle = new
                {
                    ex.Number,
                    ex.State,
                    ex.Class,
                    ex.Server,
                    ex.Procedure,
                    ex.LineNumber,
                    Mensaje = ex.Message,
                    Inner = ex.InnerException?.Message
                };

                // Si quieres ver todos los errores del lote:
                // var errores = ex.Errors.Cast<SqlError>().Select(e => new { e.Number, e.Message, e.LineNumber, e.Procedure });

                return StatusCode(500, new
                {
                    Error = "Error SQL al obtener datos del paciente.",
                    Detalle = detalle
                    // , Errores = errores
                });
            }
            catch (TimeoutException ex)
            {
                return StatusCode(504, new { Error = "Timeout ejecutando el procedimiento almacenado.", Mensaje = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Error = "Operación inválida al acceder a datos.", Mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error inesperado.", Mensaje = ex.Message });
            }
        }

        [HttpGet("GetPaises")]
        public async Task<IActionResult> GetPaises()
        {
            var paises = await _context.PacPais
                .OrderBy(p => p.PaisDescripcion)
                .Select(p => new
                {
                    id = p.IdPais,
                    nombre = p.PaisDescripcion
                })
                .ToListAsync();

            return Ok(paises);
        }

        [HttpGet("GetDepartamentos/{idPais}")]
        public async Task<IActionResult> GetDepartamentos(int idPais)
        {
            var departamentos = await _context.PacDepartamentos
                .Where(d => d.IdPais == idPais)
                .OrderBy(d => d.DepartamentoDescripcion)
                .Select(d => new
                {
                    id = d.IdDepartamento,
                    nombre = d.DepartamentoDescripcion
                })
                .ToListAsync();

            return Ok(departamentos);
        }

        [HttpGet("GetMunicipios/{idPais}/{idDepartamento}")]
        public async Task<IActionResult> GetMunicipios(int idPais, int idDepartamento)
        {
            var municipios = await _context.PacMunicipios
                .Where(m => m.IdPais == idPais && m.IdDepartamento == idDepartamento)
                .OrderBy(m => m.MunicipioDescripcion)
                .Select(m => new
                {
                    id = m.IdMunicipio,
                    nombre = m.MunicipioDescripcion
                })
                .ToListAsync();

            return Ok(municipios);
        }

        [HttpGet("GetZonas/{idPais}/{idDepartamento}/{idMunicipio}")]
        public async Task<IActionResult> GetZonas(int idPais, int idDepartamento, int idMunicipio)
        {
            var zonas = await _context.PacZonas
                .Where(z =>
                    z.IdPais == idPais &&
                    z.IdDepartamento == idDepartamento &&
                    z.IdMunicipio == idMunicipio)
                .OrderBy(z => z.IdZona)
                .Select(z => new
                {
                    id = z.IdZona,
                    nombre = z.ZonaDescripcion
                })
                .ToListAsync();

            return Ok(zonas);
        }

        [HttpGet("GetPacPerteneceTelefono")]
        public async Task<IActionResult> GetPacPerteneceTelefono()
        {
            var pertenece = await _context.PacPerteneceTelefonos
                .OrderBy(p => p.PerteneceTdescripcion)
                .Select(p => new
                {
                    id = p.PerteneceTabrevia,
                    nombre = p.PerteneceTdescripcion
                })
                .ToListAsync();

            return Ok(pertenece);
        }

        [HttpPost("GuardarDatosPacienteTS")]
        public async Task<IActionResult> GuardarDatosPacienteTS([FromBody] PacientesTSDto model)
        {
            if (model == null || model.IdPaciente <= 0)
                return BadRequest("Datos inválidos");

            var idUsuarioClaim = User.Claims.FirstOrDefault(c => c.Type == "IdUsuario")?.Value;
            if (!int.TryParse(idUsuarioClaim, out var usuario))
                return BadRequest("No se pudo obtener el ID de usuario.");

            try
            {
                await using var cn = (SqlConnection)_context.Database.GetDbConnection();
                if (cn.State != ConnectionState.Open)
                    await cn.OpenAsync();

                await using var cmd = new SqlCommand("SP_GuardaDireccion", cn)
                {
                    CommandType = CommandType.StoredProcedure,
                    CommandTimeout = 60
                };

                // ===== 1) VARIABLES (colócalas ANTES de agregar los parámetros @TelMg1/@TelMg2) =====
                // Normalizamos entradas para evitar nulls y espacios
                string tel1 = (model.Telefono1 ?? string.Empty).Trim();
                string tel2 = (model.Telefono2 ?? string.Empty).Trim();

                string per1 = (model.PerteneceTelefono1 ?? string.Empty).Trim().ToUpperInvariant();
                string per2 = (model.PerteneceTelefono2 ?? string.Empty).Trim().ToUpperInvariant();

                string ctx1 = (model.ConoceTXTelefono1 ?? string.Empty).Trim();
                string ctx2 = (model.ConoceTXTelefono2 ?? string.Empty).Trim();

                string telMangua1 = string.Empty;
                string telMangua2 = string.Empty;

                // TelMangua1 (traducción directa de tu VB)
                switch (per1)
                {
                    case "PER":
                        telMangua1 = $"{tel1} Personal, ";
                        break;
                    case "FAM":
                        telMangua1 = $"{tel1} familiar, {ctx1} Conoce dx";
                        break;
                    case "AMI":
                        telMangua1 = $"{tel1} amigo, {ctx1} Conoce dx";
                        break;
                    case "VEC":
                        telMangua1 = $"{tel1} vecino, {ctx1} Conoce dx";
                        break;
                    case "CON":
                        telMangua1 = $"{tel1} conocido, {ctx1} Conoce dx";
                        break;
                    default:
                        // si no hay código conocido, solo deja el número tal cual
                        telMangua1 = tel1;
                        break;
                }

                // TelMangua2 (con la condición de vacío igual que en tu VB)
                if (string.IsNullOrEmpty(tel2))
                {
                    telMangua2 = string.Empty;
                    ctx2 = string.Empty; // equivalente a tu VB: param.ConTx2 = ""
                }
                else
                {
                    switch (per2)
                    {
                        case "PER":
                            telMangua2 = $"{tel2} Personal, ";
                            break;
                        case "FAM":
                            telMangua2 = $"{tel2} familiar, {ctx2} Conoce dx";
                            break;
                        case "AMI":
                            telMangua2 = $"{tel2} amigo, {ctx2} Conoce dx";
                            break;
                        case "VEC":
                            telMangua2 = $"{tel2} vecino, {ctx2} Conoce dx";
                            break;
                        case "CON":
                            telMangua2 = $"{tel2} conocido, {ctx2} Conoce dx";
                            break;
                        default:
                            telMangua2 = tel2;
                            break;
                    }
                }

                // ===== 2) PARÁMETROS (mismos nombres que ya usabas) =====
                static object DBN<T>(T? v) => v is null ? DBNull.Value : (object)v;

                cmd.Parameters.Add("@IdPaciente", SqlDbType.Int).Value = model.IdPaciente;

                cmd.Parameters.Add("@Nhc", SqlDbType.NVarChar, 50).Value = DBN(model.NHC);

                cmd.Parameters.Add("@IdPais", SqlDbType.Int).Value = DBN(model.IdPais);
                cmd.Parameters.Add("@IdDepartamento", SqlDbType.Int).Value = DBN(model.IdDepartamento);
                cmd.Parameters.Add("@IdMunicipio", SqlDbType.Int).Value = DBN(model.IdMunicipio);
                cmd.Parameters.Add("@IdZona", SqlDbType.Int).Value = DBN(model.IdZona);

                cmd.Parameters.Add("@Direccion", SqlDbType.NVarChar, 300).Value = model.Direccion ?? string.Empty;

                cmd.Parameters.Add("@Tel1", SqlDbType.NVarChar, 30).Value = tel1;
                cmd.Parameters.Add("@Tel2", SqlDbType.NVarChar, 30).Value = tel2;
                cmd.Parameters.Add("@Tel3", SqlDbType.NVarChar, 30).Value = model.Telefono3 ?? string.Empty;
                cmd.Parameters.Add("@Tel4", SqlDbType.NVarChar, 30).Value = model.Telefono4 ?? string.Empty;

                cmd.Parameters.Add("@PerTel1", SqlDbType.NVarChar, 30).Value = model.PerteneceTelefono1 ?? string.Empty;
                cmd.Parameters.Add("@PerTel2", SqlDbType.NVarChar, 30).Value = model.PerteneceTelefono2 ?? string.Empty;
                cmd.Parameters.Add("@PerTel3", SqlDbType.NVarChar, 30).Value = model.PerteneceTelefono3 ?? string.Empty;
                cmd.Parameters.Add("@PerTel4", SqlDbType.NVarChar, 30).Value = model.PerteneceTelefono4 ?? string.Empty;

                // Si tus ConTX* son BIT en el SP, cambia a SqlDbType.Bit y pasa true/false
                cmd.Parameters.Add("@ConTX1", SqlDbType.NVarChar, 2).Value = ctx1;
                cmd.Parameters.Add("@ConTX2", SqlDbType.NVarChar, 2).Value = ctx2;
                cmd.Parameters.Add("@ConTX3", SqlDbType.NVarChar, 2).Value = (model.ConoceTXTelefono3 ?? string.Empty).Trim();
                cmd.Parameters.Add("@ConTX4", SqlDbType.NVarChar, 2).Value = (model.ConoceTXTelefono4 ?? string.Empty).Trim();

                // >>>>>> AQUI reemplazamos el FormatearTelMg por tus TelManguaX <<<<<<<
                cmd.Parameters.Add("@TelMg1", SqlDbType.NVarChar, 200).Value = telMangua1; // tamaño ampliado por si acaso
                cmd.Parameters.Add("@TelMg2", SqlDbType.NVarChar, 200).Value = telMangua2;

                cmd.Parameters.Add("@Usuario", SqlDbType.Int).Value = usuario; // si tu SP espera NVARCHAR, cámbialo a NVarChar(50)
                cmd.Parameters.Add("@GuardarDTT", SqlDbType.NVarChar, 10).Value = "TOD";

                cmd.Parameters.Add("@Entregodpi", SqlDbType.NVarChar, 1).Value = model.EntregoDPI;

                cmd.Parameters.Add("@Obs", SqlDbType.NVarChar, 500).Value = model.Observaciones ?? string.Empty;

                var pResultado = cmd.Parameters.Add("@resultado", SqlDbType.VarChar, 200);
                pResultado.Direction = ParameterDirection.Output;

                var pReturn = cmd.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
                pReturn.Direction = ParameterDirection.ReturnValue;

                // Punto de debug: inspecciona parámetros si lo necesitas
                // foreach (SqlParameter p in cmd.Parameters)
                //     System.Diagnostics.Debug.WriteLine($"{p.ParameterName}={p.Value}");

                var rows = await cmd.ExecuteNonQueryAsync();

                var resultado = pResultado.Value?.ToString() ?? "";
                var returnCode = (int)(pReturn.Value ?? 0);

                return Ok(new { mensaje = resultado, filasAfectadas = rows, codigo = returnCode });
            }
            catch (SqlException ex)
            {
                return StatusCode(500, new
                {
                    Error = "Error SQL al guardar dirección.",
                    ex.Number,
                    ex.State,
                    ex.Class,
                    ex.Server,
                    ex.Procedure,
                    ex.LineNumber,
                    Mensaje = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error inesperado al guardar dirección.", Mensaje = ex.Message });
            }
        }

        string FormatearTelMg(string? telefono, string? Pertenece, string? conoceTX)
        {
            List<string> partes = new List<string>();

            // Teléfono
            if (!string.IsNullOrWhiteSpace(telefono))
                partes.Add(telefono.Trim());

            // Pertenece (parentesco)
            if (!string.IsNullOrWhiteSpace(Pertenece))
            {
                var perteneceDesc = _context.PacPerteneceTelefonos
                    .FirstOrDefault(p => p.PerteneceTabrevia == Pertenece)?.PerteneceTdescripcion;

                if (!string.IsNullOrWhiteSpace(perteneceDesc))
                    partes.Add($"pertenece a: {perteneceDesc.Trim()}");
            }

            // Conoce diagnóstico
            if (!string.IsNullOrWhiteSpace(conoceTX))
            {
                if (conoceTX == "S")
                    partes.Add("Conoce diagnóstico: Sí");
                else if (conoceTX == "N")
                    partes.Add("Conoce diagnóstico: No");
            }

            // Si no hay partes válidas, retornar cadena vacía
            return partes.Count == 0 ? "Sin información" : string.Join(", ", partes);
        }

        [HttpGet("CargarDatosPorCohorte")]
        public async Task<IActionResult> CargarDatosPorCohorte(int idPaciente, int idEspecialidad)
        {
            using var conn = new SqlConnection(_context.Database.GetDbConnection().ConnectionString);
            using var cmd = new SqlCommand("sp_CargarPorCohorte", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdPaciente", idPaciente);
            cmd.Parameters.AddWithValue("@IdEspecialidad", idEspecialidad);

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            var medicos = new List<object>();
            object medicocohorte = null;
            var citas = new List<object>();

            // 1) Médicos
            while (await reader.ReadAsync())
            {
                medicos.Add(new
                {
                    idMedico = (int)reader["IdMedico"],
                    nombre = reader["NombreMedico"]
                });
            }

            // 2) Médico cohorte (si hay)
            if (await reader.NextResultAsync())
            {
                if (await reader.ReadAsync())
                {
                    medicocohorte = new
                    {
                        idMedicoAsignado = reader["IdMedico"] as int?,
                        nombreCortoMedico = reader["NombreMedico"]
                    };
                }
            }

            // 3) Citas futuras (lista)
            if (await reader.NextResultAsync())
            {
                while (await reader.ReadAsync())
                {
                    citas.Add(new
                    {
                        idCita = (int)reader["IdCita"],
                        fecha = Convert.ToDateTime(reader["Fecha"]).ToString("yyyy-MM-dd"),
                        hora = reader["Hora"]?.ToString(),
                        idMedico = (int)reader["IdMedico"],
                        nombreMedico = reader["NombreMedico"]?.ToString()
                    });
                }
            }

            // (Opcional) Compat: primera cita
            var cita = citas.Count > 0 ? citas[0] : 0;

            return Ok(new { medicos, medicocohorte, citas, cita });
        }

        [HttpGet("HorariosPorMedicoDia")]
        public async Task<IActionResult> HorariosPorMedicoDia(int idEspecialidad, DateTime fecha)
        {
            try
            {
                var parametros = new[]
                {
            new SqlParameter("@IdEspecialidad", idEspecialidad),
            new SqlParameter("@Fecha", fecha)
        };

                var resultados = await _context.HorariosPorMedicoDia
                    .FromSqlRaw("EXEC sp_HorariosPorMedicoDia @IdEspecialidad, @Fecha", parametros)
                    .ToListAsync();

                // Lista de médicos (con sus IDs)
                var medicos = resultados
                    .Select(r => new { r.IdMedico, r.Medico })
                    .Distinct()
                    .ToList();

                // Lista de horarios únicos
                var horarios = resultados
                    .Select(r => new { r.Id_Bloque_H, r.HoraIni, r.HoraFn })
                    .Distinct()
                    .ToList();

                // Construir tabla
                var tabla = horarios.Select(h => new
                {
                    Horario = $"{h.HoraIni:hh\\:mm}",
                    IdHorario = h.Id_Bloque_H, // <- agregamos el IdHorario de la fila
                    Celdas = medicos.Select(m =>
                    {
                        var r = resultados.FirstOrDefault(x => x.Id_Bloque_H == h.Id_Bloque_H && x.IdMedico == m.IdMedico);

                        var estado = r?.Estado ?? "No disponible";

                        return new
                        {
                            Medico = m.Medico,
                            IdMedico = m.IdMedico,   // <- agregamos IdMedico de la columna
                            Estado = estado
                        };
                    }).ToList()
                }).ToList();

                return Ok(new { Medicos = medicos.Select(m => m.Medico), Tabla = tabla });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return StatusCode(500, "Error al obtener horarios por médico");
            }
        }

        public class CancelarCitaDto
        {
            public int IdCita { get; set; }
        }

        [HttpPost("CancelarCita")]
        public async Task<IActionResult> CancelarCita(
            [FromForm] int idCita,
            [FromForm] string motivoCambio)

        {
            if (idCita <= 0)
                return BadRequest(new { success = false, mensaje = "Id de cita inválido." });

            var usuario = HttpContext.User?.Identity?.Name ?? "anonimo";

            try
            {
                using var conn = new SqlConnection(_context.Database.GetDbConnection().ConnectionString);
                using var cmd = new SqlCommand("dbo.sp_CancelaCita", conn) { CommandType = CommandType.StoredProcedure };

                cmd.Parameters.AddWithValue("@IdCita", idCita);
                cmd.Parameters.AddWithValue("@UsuarioRegistro", (object)usuario ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@MotivoCambio",
                    string.IsNullOrWhiteSpace(motivoCambio) ? (object)DBNull.Value : motivoCambio);

                await conn.OpenAsync();
                var result = await cmd.ExecuteScalarAsync();
                var afectadas = (result == null || result == DBNull.Value) ? 0 : Convert.ToInt32(result);

                if (afectadas > 0)
                    return Ok(new { success = true, mensaje = "Cita cancelada correctamente." });

                return NotFound(new
                {
                    success = false,
                    mensaje = "No se actualizó ninguna cita (puede que no exista o ya esté cancelada)."
                });
            }
            catch (SqlException ex)
            {
                // Muestra el mensaje del SP si lanzó RAISERROR
                return StatusCode(500, new { success = false, mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    mensaje = "Error al cancelar la cita.",
                    detalle = ex.Message
                });
            }
        }

        // GET: api/citas/especialidades  -> lista para el combo (solo activas)
        [HttpGet("especialidades")]
        public async Task<IActionResult> GetEspecialidades()
        {
            var list = new List<object>();
            await using var cn = (SqlConnection)_context.Database.GetDbConnection();
            if (cn.State != ConnectionState.Open) await cn.OpenAsync();

            var sql = @"SELECT IdEspecialidad, NombreEspecialidad
                    FROM BDTrabajoSocial.dbo.Especialidades WITH (NOLOCK)
                    WHERE Activo = 1
                    ORDER BY NombreEspecialidad";

            await using var cmd = new SqlCommand(sql, cn);
            await using var rd = await cmd.ExecuteReaderAsync();
            while (await rd.ReadAsync())
            {
                list.Add(new
                {
                    Id = rd.GetInt32(0),
                    Nombre = rd.GetString(1)
                });
            }
            return Ok(list);
        }

        // GET: api/citas/medicos?especialidad=#
        [HttpGet("medicos")]
        public async Task<IActionResult> GetMedicosPorEspecialidad([FromQuery] int especialidad)
        {
            if (especialidad <= 0) return BadRequest("Especialidad inválida.");

            var list = new List<object>();
            await using var cn = (SqlConnection)_context.Database.GetDbConnection();
            if (cn.State != ConnectionState.Open) await cn.OpenAsync();

            var sql = @"
            SELECT P.IdMedico, P.NombreCorto
            FROM BDTrabajoSocial.dbo.Profesionales P WITH (NOLOCK)
            INNER JOIN BDTrabajoSocial.dbo.MedicosEspecialidades ME WITH (NOLOCK)
                ON ME.IdMedico = P.IdMedico
            WHERE ME.IdEspecialidad = @esp
              AND P.EstatusMedico = 1
            ORDER BY P.NombreCorto;";

            await using var cmd = new SqlCommand(sql, cn);
            cmd.Parameters.Add("@esp", SqlDbType.Int).Value = especialidad;

            await using var rd = await cmd.ExecuteReaderAsync();
            while (await rd.ReadAsync())
            {
                list.Add(new
                {
                    Id = rd.GetInt32(0),
                    Nombre = rd.GetString(1)
                });
            }

            return Ok(list);
        }

        // POST: api/citas/reasignar  -> ejecuta el SP
        [HttpPost("reasignar")]
        [ValidateAntiForgeryToken] // si posteas desde una vista MVC con antiforgery
        public async Task<IActionResult> Reasignar([FromBody] ReasignarCitasVm vm)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // Usuario de sesión para @UsuarioRegistro
            // Primero intentamos ClaimTypes.Name, si no, "IdUsuario"
            string usuarioRegistro =
                User.FindFirst(ClaimTypes.Name)?.Value
                ?? User.FindFirst("IdUsuario")?.Value
                ?? "sistema";

            await using var cn = (SqlConnection)_context.Database.GetDbConnection();
            if (cn.State != ConnectionState.Open) await cn.OpenAsync();

            await using var cmd = new SqlCommand("dbo.sp_ReasignarCitasMedico", cn)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 90
            };

            cmd.Parameters.Add("@IdEspecialidad", SqlDbType.Int).Value = vm.IdEspecialidad;
            cmd.Parameters.Add("@IdMedicoOrigen", SqlDbType.Int).Value = vm.IdMedicoOrigen;
            cmd.Parameters.Add("@IdMedicoDestino", SqlDbType.Int).Value = vm.IdMedicoDestino;
            cmd.Parameters.Add("@FechaInicio", SqlDbType.Date).Value = vm.FechaInicio.Date;
            cmd.Parameters.Add("@FechaFin", SqlDbType.Date).Value = (object?)vm.FechaFin?.Date ?? DBNull.Value;
            cmd.Parameters.Add("@UsuarioRegistro", SqlDbType.VarChar, 50).Value = usuarioRegistro;
            cmd.Parameters.Add("@MotivoCambio", SqlDbType.NVarChar, 200).Value = (object?)vm.MotivoCambio ?? DBNull.Value;

            // Ejecutar y leer los 3 result sets del SP
            int totalOrigen = 0, candidatas = 0, movidas = 0;
            var movidasList = new List<object>();
            var noMovidasList = new List<object>();

            try
            {

                await using (var rd = await cmd.ExecuteReaderAsync())
                {
                    // ---- 1) Totales (primer result set) ----
                    if (await rd.ReadAsync())
                    {
                        // Fallback robusto: intentar por nombre, si falla usar posición 0,1,2
                        int iTotal = 0, iCand = 1, iMov = 2;

                        try { iTotal = rd.GetOrdinal("TotalOrigen"); } catch { iTotal = 0; }
                        try { iCand = rd.GetOrdinal("Candidatas"); } catch { iCand = 1; }
                        try { iMov = rd.GetOrdinal("Movidas"); } catch { iMov = 2; }

                        // Convert.ToInt32 por si viniera como bigint/decimal
                        totalOrigen = rd.IsDBNull(iTotal) ? 0 : Convert.ToInt32(rd.GetValue(iTotal));
                        candidatas = rd.IsDBNull(iCand) ? 0 : Convert.ToInt32(rd.GetValue(iCand));
                        movidas = rd.IsDBNull(iMov) ? 0 : Convert.ToInt32(rd.GetValue(iMov));
                    }
                    else
                    {
                        // (opcional) Diagnóstico: ver columnas si no hubo filas
                        // for (int i = 0; i < rd.FieldCount; i++) System.Diagnostics.Debug.WriteLine($"[Totales] {i}:{rd.GetName(i)}");
                    }

                    // ---- 2) Movidas (segundo result set) ----                    
                    if (await rd.NextResultAsync())
                    {
                        // lee por posición para evitar alias distintos
                        int oIdCita = -1, oIdPaciente = -1, oOri = -1, oDst = -1, oFecha = -1, oHorario = -1, oEsp = -1;

                        // mapear por nombre si están, si no usa posiciones conocidas
                        // IdCitaGeneral, IdPaciente, IdMedicoOrigen, IdMedicoDestino, FechaProximaVisita, IdHorario, IdEspecialidad
                        for (int i = 0; i < rd.FieldCount; i++)
                        {
                            var name = rd.GetName(i);
                            if (name.Equals("IdCitaGeneral", StringComparison.OrdinalIgnoreCase)) oIdCita = i;
                            else if (name.Equals("IdPaciente", StringComparison.OrdinalIgnoreCase)) oIdPaciente = i;
                            else if (name.Equals("IdMedicoOrigen", StringComparison.OrdinalIgnoreCase)) oOri = i;
                            else if (name.Equals("IdMedicoDestino", StringComparison.OrdinalIgnoreCase)) oDst = i;
                            else if (name.Equals("FechaProximaVisita", StringComparison.OrdinalIgnoreCase)) oFecha = i;
                            else if (name.Equals("IdHorario", StringComparison.OrdinalIgnoreCase)) oHorario = i;
                            else if (name.Equals("IdEspecialidad", StringComparison.OrdinalIgnoreCase)) oEsp = i;
                        }
                        // fallback por posición estándar si algún índice no se encontró
                        if (oIdCita < 0) oIdCita = 0;
                        if (oIdPaciente < 0) oIdPaciente = 1;
                        if (oOri < 0) oOri = 2;
                        if (oDst < 0) oDst = 3;
                        if (oFecha < 0) oFecha = 4;
                        if (oHorario < 0) oHorario = 5;
                        if (oEsp < 0) oEsp = 6;

                        while (await rd.ReadAsync())
                        {
                            movidasList.Add(new
                            {
                                IdCitaGeneral = rd.GetInt32(oIdCita),
                                IdPaciente = rd.GetInt32(oIdPaciente),
                                IdMedicoOrigen = rd.GetInt32(oOri),
                                IdMedicoDestino = rd.GetInt32(oDst),
                                FechaProximaVisita = rd.GetDateTime(oFecha),
                                IdHorario = rd.GetInt32(oHorario),
                                IdEspecialidad = rd.GetInt32(oEsp)
                            });
                        }
                    }

                    // ---- 3) No movidas (tercer result set) ----
                    if (await rd.NextResultAsync())
                    {
                        int oIdCita = -1, oIdPaciente = -1, oNHC = -1, oOri = -1, oFecha = -1, oHorario = -1, oEsp = -1, oMotivo = -1;

                        for (int i = 0; i < rd.FieldCount; i++)
                        {
                            var name = rd.GetName(i);
                            if (name.Equals("IdCitaGeneral", StringComparison.OrdinalIgnoreCase)) oIdCita = i;
                            else if (name.Equals("IdPaciente", StringComparison.OrdinalIgnoreCase)) oIdPaciente = i;
                            else if (name.Equals("NHC", StringComparison.OrdinalIgnoreCase)) oNHC = i; // <<< NUEVO
                            else if (name.Equals("IdMedicoOrigen", StringComparison.OrdinalIgnoreCase)) oOri = i;
                            else if (name.Equals("FechaProximaVisita", StringComparison.OrdinalIgnoreCase)) oFecha = i;
                            else if (name.Equals("IdHorario", StringComparison.OrdinalIgnoreCase)) oHorario = i;
                            else if (name.Equals("IdEspecialidad", StringComparison.OrdinalIgnoreCase)) oEsp = i;
                            else if (name.Equals("MotivoNoMovimiento", StringComparison.OrdinalIgnoreCase)) oMotivo = i;
                        }
                        if (oIdCita < 0) oIdCita = 0;
                        if (oIdPaciente < 0) oIdPaciente = 1;
                        if (oNHC < 0) oNHC = 2; // <<< NUEVO: posición por defecto si no se encontró por nombre
                        if (oOri < 0) oOri = 3;
                        if (oFecha < 0) oFecha = 4;
                        if (oHorario < 0) oHorario = 5;
                        if (oEsp < 0) oEsp = 6;
                        // oMotivo puede venir al final

                        while (await rd.ReadAsync())
                        {
                            noMovidasList.Add(new
                            {
                                IdCitaGeneral = rd.GetInt32(oIdCita),
                                IdPaciente = rd.GetInt32(oIdPaciente),
                                NHC = oNHC >= 0 && !rd.IsDBNull(oNHC) ? rd.GetString(oNHC) : string.Empty, // <<< NUEVO
                                IdMedicoOrigen = rd.GetInt32(oOri),
                                FechaProximaVisita = rd.GetDateTime(oFecha),
                                IdHorario = rd.GetInt32(oHorario),
                                IdEspecialidad = rd.GetInt32(oEsp),
                                MotivoNoMovimiento = (oMotivo >= 0 && !rd.IsDBNull(oMotivo)) ? rd.GetString(oMotivo) : string.Empty
                            });
                        }
                    }

                    //// …y luego retornas el JSON como ya lo hacías
                    //return Ok(new
                    //{
                    //    Totales = new { TotalOrigen = totalOrigen, Candidatas = candidatas, Movidas = movidas },
                    //    Movidas = movidasList,
                    //    NoMovidas = noMovidasList
                    //});
                }

            }
            catch (SqlException ex)
            {
                return StatusCode(500, new
                {
                    Error = "Error ejecutando sp_ReasignarCitasMedico",
                    ex.Number,
                    ex.State,
                    ex.Class,
                    ex.Procedure,
                    ex.LineNumber,
                    Mensaje = ex.Message
                });
            }

            return Ok(new
            {
                Totales = new { TotalOrigen = totalOrigen, Candidatas = candidatas, Movidas = movidas },
                Movidas = movidasList,
                NoMovidas = noMovidasList
            });
        }
    }

}
