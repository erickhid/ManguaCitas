using ManguaCitas.Controllers.Extensions;
using ManguaCitas.Data.TrabajoSocial;
using ManguaCitas.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Data;
using System.Threading.Tasks;

namespace ManguaCitas.Controllers
{
    
    public class CohorteController : Controller
    {
        private readonly TrabajoSocialContext _context;
        private readonly IConfiguration _config;

        public CohorteController(TrabajoSocialContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        // GET: Cohorte/Reasignar
        public IActionResult Reasignar()
        {
            ViewBag.Medicos = _context.Medicos
                .Select(m => new { m.IdMedico, m.Nombre })
                .ToList();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Reasignar(int idMedicoOriginal, string usuario, DateTime fechaInicio, DateTime fechaFin, string modo)
        {
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC ReasignarCohorte @IdMedicoOriginal, @Usuario, @FechaInicio, @FechaFin, @Modo",
                new SqlParameter("@IdMedicoOriginal", idMedicoOriginal),
                new SqlParameter("@Usuario", usuario),
                new SqlParameter("@FechaInicio", fechaInicio),
                new SqlParameter("@FechaFin", fechaFin),
                new SqlParameter("@Modo", modo)
            );

            TempData["Mensaje"] = "Reasignación completada correctamente.";
            return RedirectToAction("Reasignar");
        }

        // GET: Cohorte/Restaurar
        public IActionResult Restaurar()
        {
            ViewBag.Medicos = _context.Medicos
                .Select(m => new { m.IdMedico, m.Nombre })
                .ToList();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Restaurar(int idMedico, DateTime fechaInicio, DateTime fechaFin)
        {
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC RestaurarCohorte @IdMedico, @FechaInicio, @FechaFin",
                new SqlParameter("@IdMedico", idMedico),
                new SqlParameter("@FechaInicio", fechaInicio),
                new SqlParameter("@FechaFin", fechaFin)
            );

            TempData["Mensaje"] = "Cohorte restaurada correctamente.";
            return RedirectToAction("Restaurar");
        }

        public IActionResult AsignarCohorte()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> BuscarMedicos(string nhc)
        {
            var model = new CohorteViewModel();
            using (var conn = new SqlConnection(_config.GetConnectionString("TrabajoSocial")))
            using (var cmd = new SqlCommand("sp_ObtenerCohortesDisponibles", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@NHC", nhc);
                await conn.OpenAsync();

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    // Primer resultset: Datos del paciente
                    if (await reader.ReadAsync())
                    {
                        model.Paciente = new PacienteViewModel
                        {
                            NHC = reader["NHC"].ToString(),
                            Nombre = reader["Nombre"].ToString(),
                            Apellido = reader["Apellido"].ToString(),
                            FechaNacimiento = Convert.ToDateTime(reader["FechaNacimiento"]),
                            NombreMedico = reader["NombreMedico"]?.ToString()
                        };
                    }

                    // Segundo resultset: Médico actual
                    if (await reader.NextResultAsync() && await reader.ReadAsync())
                    {
                        model.MedicoActual = new MedicoViewModel
                        {
                            IdMedico = Convert.ToInt32(reader["IdMedico"]),
                            NombreMedico = reader["NombreCompleto"].ToString(),
                            Tipo = "Actual",
                            TotalPacientes = 0
                        };
                    }

                    // Tercer resultset: Médicos disponibles
                    if (await reader.NextResultAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var idMedico = Convert.ToInt32(reader["IdMedico"]);

                            // Evitar duplicados
                            if (model.MedicoActual == null || model.MedicoActual.IdMedico != idMedico)
                            {
                                model.CohorteMedicoViewModel.Add(new CohorteMedicoViewModel
                                {
                                    IdMedico = idMedico,
                                    NombreMedico = reader["NombreCompleto"].ToString(),
                                    TotalPacientes = Convert.ToInt32(reader["TotalPacientes"]),
                                    Tipo = "Disponible"
                                });
                            }
                        }
                    }
                }
            }

            if (model.Paciente == null || string.IsNullOrEmpty(model.Paciente.NHC))
            {
                return Json(new { success = false, message = "Paciente no encontrado." });
            }

            return PartialView("_MedicosTarjetas", model);
        }

        public class EspecialidadDTO
        {
            public string Value { get; set; }     // IdEspecialidad
            public string Text { get; set; }      // NombreEspecialidad
            public int Pertenece { get; set; }    // 1 o 0
        }

        [HttpPost]
        public async Task<IActionResult> ObtenerEspecialidades(string nhc = null)
        {
            var lista = new List<EspecialidadDTO>();

            using (var conn = new SqlConnection(_config.GetConnectionString("TrabajoSocial")))
            using (var cmd = new SqlCommand("sp_ObtenerEspecialidadesPaciente", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@NHC", (object?)nhc ?? DBNull.Value);

                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        lista.Add(new EspecialidadDTO
                        {
                            Value = reader["IdEspecialidad"].ToString(),
                            Text = reader["NombreEspecialidad"].ToString(),
                            Pertenece = reader["Pertenece"] is int i ? i : Convert.ToInt32(reader["Pertenece"])
                        });
                    }
                }
            }

            return Json(lista);
        }


        [HttpPost]
        public async Task<IActionResult> BuscarPaciente(string nhc)
        {
            var paciente = new PacienteViewModel();

            using (var conn = new SqlConnection(_config.GetConnectionString("TrabajoSocial")))
            using (var cmd = new SqlCommand("sp_ObtenerCohortesDisponibles", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@NHC", nhc);
                await conn.OpenAsync();

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        paciente.NHC = reader["NHC"].ToString();
                        paciente.Nombre = reader["Nombre"].ToString();
                        paciente.Apellido = reader["Apellido"].ToString();
                        paciente.FechaNacimiento = Convert.ToDateTime(reader["FechaNacimiento"]);
                        paciente.NombreMedico = reader["NombreMedico"]?.ToString();
                    }
                }
            }

            if (string.IsNullOrEmpty(paciente.NHC))
                return Json(new { success = false, message = "Paciente no encontrado." });

            // Enviar un campo adicional para indicar si el paciente tiene cohorte
            var tieneCohorte = !string.IsNullOrEmpty(paciente.NombreMedico);

            // Retornar el modelo con la información adicional
            return Json(new { success = true, paciente = paciente, tieneCohorte = tieneCohorte });
        }

        [HttpPost]
        public async Task<IActionResult> BuscarMedicosPorEspecialidad(string nhc, int idEspecialidad)
        {
            if (idEspecialidad <= 0)
            {
                return Json(new { medicoActualHtml = "", tarjetasHtml = "" });
            }

            var model = new CohorteViewModel();
            using (var conn = new SqlConnection(_config.GetConnectionString("TrabajoSocial")))
            using (var cmd = new SqlCommand("sp_ObtenerCohortesDisponibles", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@NHC", nhc);
                cmd.Parameters.AddWithValue("@IdEspecialidad", idEspecialidad);
                await conn.OpenAsync();

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        model.Paciente = new PacienteViewModel
                        {
                            NHC = reader["NHC"].ToString()
                        };
                    }

                    if (await reader.NextResultAsync() && await reader.ReadAsync())
                    {
                        model.MedicoActual = new MedicoViewModel
                        {
                            IdMedico = Convert.ToInt32(reader["IdMedico"]),
                            NombreMedico = reader["NombreCompleto"].ToString(),
                            TotalPacientes = 0,
                            Tipo = "Actual"
                        };
                    }

                    if (await reader.NextResultAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            model.CohorteMedicoViewModel.Add(new CohorteMedicoViewModel
                            {
                                IdMedico = Convert.ToInt32(reader["IdMedico"]),
                                NombreMedico = reader["NombreCompleto"].ToString(),
                                TotalPacientes = Convert.ToInt32(reader["TotalPacientes"]),
                                Tipo = "Disponible"
                            });
                        }
                    }
                }
            }

            try
            {
                var medicoActualHtml = await this.RenderViewAsync("_MedicoAsignado", model.MedicoActual, true);
                var tarjetasHtml = await this.RenderViewAsync("_MedicosTarjetas", model.CohorteMedicoViewModel, true);

                return Json(new
                {
                    medicoActualHtml,
                    tarjetasHtml
                });
            }
            catch (Exception ex)
            {
                // Log temporal para depuración (puedes usar logger real si tienes)
                return Json(new { success = false, message = "Error interno: " + ex.Message });
            }

        }

        [HttpPost]
        public async Task<IActionResult> AsignarMedico(string nhc, int idMedico, int idEspecialidad)
        {
            var usuario = User.Identity?.Name ?? "Desconocido";

            try
            {
                using (SqlConnection conn = new SqlConnection(_config.GetConnectionString("TrabajoSocial")))
                using (SqlCommand cmd = new SqlCommand("sp_AsignarCohorteMedica", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@NHC", nhc);
                    cmd.Parameters.AddWithValue("@IdMedico", idMedico);
                    cmd.Parameters.AddWithValue("@IdEspecialidad", idEspecialidad);
                    cmd.Parameters.AddWithValue("@UsuarioResponsable", usuario);

                    await conn.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();
                }

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error asignando cohorte: " + ex.Message);
                return Json(new { success = false, message = ex.Message });
            }
        }

        public IActionResult VerCohorteCompleta()
        {
            return View(); // solo carga VerCohorteCompleta.cshtml sin modelo
        }

        [HttpPost]
        public async Task<IActionResult> VerCohortePorEspecialidad(int idEspecialidad)
        {
            var model = new List<CohorteMedicoViewModel>();

            using (var conn = new SqlConnection(_config.GetConnectionString("TrabajoSocial")))
            using (var cmd = new SqlCommand("sp_ObtenerTotalesCohortesPorMedico", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdEspecialidad", idEspecialidad);
                await conn.OpenAsync();

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        model.Add(new CohorteMedicoViewModel
                        {
                            IdMedico = Convert.ToInt32(reader["IdMedico"]),
                            NombreMedico = reader["Nombre"].ToString(),
                            TotalPacientes = Convert.ToInt32(reader["TotalPacientes"])
                        });
                    }
                }
            }

            return PartialView("_TarjetasCohorteResumen", model);
        }

        public IActionResult CohorteOpciones()
        {
            return View();
        }
    }
}

