using ManguaCitas.Data.ManguaSQL;
using ManguaCitas.Data.TrabajoSocial;
using ManguaCitas.Models;
using ManguaCitas.Models.TrabajoSocial;
using ManguaCitas.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ManguaCitas.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class CitasApiController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly TrabajoSocialContext _context;
        private readonly ManguaSQLContext _contextPacBasales;

        public CitasApiController(IConfiguration config, TrabajoSocialContext context, ManguaSQLContext contextPacBasales)
        {
            _config = config;
            _context = context;
            _contextPacBasales = contextPacBasales;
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
            var paciente = await (from p in _context.PacPacientesTs
                                  join pais in _context.PacPais on p.IdPais equals pais.IdPais into paisJoin
                                  from pais in paisJoin.DefaultIfEmpty()
                                  join depto in _context.PacDepartamentos on p.IdDepartamento equals depto.IdDepartamento into deptoJoin
                                  from depto in deptoJoin.DefaultIfEmpty()
                                  join muni in _context.PacMunicipios on p.IdMunicipio equals muni.IdMunicipio into muniJoin
                                  from muni in muniJoin.DefaultIfEmpty()
                                  join zona in _context.PacZonas on p.IdZona equals zona.IdZona into zonaJoin
                                  from zona in zonaJoin.DefaultIfEmpty()
                                  where p.IdPaciente == idPaciente
                                  select new
                                  {
                                      p.IdPaciente,
                                      p.Nhc,
                                      p.Direccion,
                                      p.Observaciones,
                                      p.IdPais,
                                      p.IdDepartamento,
                                      p.IdMunicipio,
                                      p.IdZona,
                                      PaisDescripcion = pais.PaisDescripcion,
                                      DepartamentoDescripcion = depto.DepartamentoDescripcion,
                                      MunicipioDescripcion = muni.MunicipioDescripcion,
                                      ZonaDescripcion = zona.ZonaDescripcion,
                                      p.Telefono1,
                                      p.Telefono2,
                                      p.Telefono3,
                                      p.Telefono4,
                                      p.PerteneceTelefono1,
                                      p.PerteneceTelefono2,
                                      p.PerteneceTelefono3,
                                      p.PerteneceTelefono4,
                                      p.ConoceTxtelefono1,
                                      p.ConoceTxtelefono2,
                                      p.ConoceTxtelefono3,
                                      p.ConoceTxtelefono4,
                                      p.EntregoDpi
                                  }).FirstOrDefaultAsync();

            if (paciente == null)
                return NotFound("Paciente no encontrado");

            return Ok(paciente);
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

            var idUsuario = User.Claims.FirstOrDefault(c => c.Type == "IdUsuario")?.Value;
            if (!int.TryParse(idUsuario, out var usuario))
                return BadRequest("No se pudo obtener el ID de usuario.");

            var resultadoParam = new SqlParameter("@resultado", SqlDbType.VarChar, 200)
            {
                Direction = ParameterDirection.Output
            };

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC SP_GuardaDireccion @IdPaciente, @Nhc, @IdPais, @IdDepartamento, @IdMunicipio, @IdZona, @Direccion, " +
                "@Tel1, @Tel2, @Tel3, @Tel4, @PerTel1, @PerTel2, @PerTel3, @PerTel4, " +
                "@ConTX1, @ConTX2, @ConTX3, @ConTX4, @TelMg1, @TelMg2, @Usuario, @GuardarDTT, @Entregodpi, @Obs, @resultado OUTPUT",
                new SqlParameter("@IdPaciente", model.IdPaciente),
                new SqlParameter("@Nhc", model.NHC ?? (object)DBNull.Value),
                new SqlParameter("@IdPais", model.IdPais ?? (object)DBNull.Value),
                new SqlParameter("@IdDepartamento", model.IdDepartamento ?? (object)DBNull.Value),
                new SqlParameter("@IdMunicipio", model.IdMunicipio ?? (object)DBNull.Value),
                new SqlParameter("@IdZona", model.IdZona ?? (object)DBNull.Value),
                new SqlParameter("@Direccion", model.Direccion ?? ""),
                new SqlParameter("@Tel1", model.Telefono1 ?? ""),
                new SqlParameter("@Tel2", model.Telefono2 ?? ""),
                new SqlParameter("@Tel3", model.Telefono3 ?? ""),
                new SqlParameter("@Tel4", model.Telefono4 ?? ""),
                new SqlParameter("@PerTel1", model.PerteneceTelefono1 ?? ""),
                new SqlParameter("@PerTel2", model.PerteneceTelefono2 ?? ""),
                new SqlParameter("@PerTel3", model.PerteneceTelefono3 ?? ""),
                new SqlParameter("@PerTel4", model.PerteneceTelefono4 ?? ""),
                new SqlParameter("@ConTX1", model.ConoceTXTelefono1 ?? ""),
                new SqlParameter("@ConTX2", model.ConoceTXTelefono2 ?? ""),
                new SqlParameter("@ConTX3", model.ConoceTXTelefono3 ?? ""),
                new SqlParameter("@ConTX4", model.ConoceTXTelefono4 ?? ""),
                new SqlParameter("@TelMg1", FormatearTelMg(model.Telefono1, model.PerteneceTelefono1, model.ConoceTXTelefono1)),
                new SqlParameter("@TelMg2", FormatearTelMg(model.Telefono2, model.PerteneceTelefono2, model.ConoceTXTelefono2)),
                new SqlParameter("@Usuario", usuario),
                new SqlParameter("@GuardarDTT", "TOD"),
                new SqlParameter("@Entregodpi", model.EntregoDPI),
                new SqlParameter("@Obs", model.Observaciones ?? ""),
                resultadoParam
            );

            string resultado = (string)resultadoParam.Value;
            return Ok(new { mensaje = resultado });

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

    }

}
