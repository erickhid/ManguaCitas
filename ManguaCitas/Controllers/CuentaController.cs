using ManguaCitas.Data.AdminUsuarios;
using ManguaCitas.Models.TablasGeneradas;
using ManguaCitas.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace ManguaCitas.Controllers
{
    [AllowAnonymous]
    public class CuentaController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly AdminUsuarios _adminUsuarios;

        public CuentaController(IConfiguration configuration, AdminUsuarios adminUsuarios)
        {
            _configuration = configuration;
            _adminUsuarios = adminUsuarios;
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            string xpass = Encriptar(model.Contrasena, "Acuario", true);

            try
            {
                await using var connection = _adminUsuarios.Database.GetDbConnection();
                await connection.OpenAsync();

                await using var command = connection.CreateCommand();
                command.CommandText = "sp_ValidaUsuario";
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add(new SqlParameter("@Usuario", model.Usuario));
                command.Parameters.Add(new SqlParameter("@App", 14)); // Cambia si es necesario
                command.Parameters.Add(new SqlParameter("@PassArr", xpass));

                var mensajeParam = new SqlParameter("@Mensaje", SqlDbType.VarChar, 100)
                {
                    Direction = ParameterDirection.Output
                };
                var respuestaParam = new SqlParameter("@Respuesta", SqlDbType.Bit)
                {
                    Direction = ParameterDirection.Output
                };
                var idUsuarioParam = new SqlParameter("@IdUsuario", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                var esSuperAdminParam = new SqlParameter("@EsSuperoAdmin", SqlDbType.VarChar, 1)
                {
                    Direction = ParameterDirection.Output
                };
                var ubicacionParam = new SqlParameter("@Ubicacion", SqlDbType.VarChar, 50)
                {
                    Direction = ParameterDirection.Output
                };

                command.Parameters.Add(mensajeParam);
                command.Parameters.Add(respuestaParam);
                command.Parameters.Add(idUsuarioParam);
                command.Parameters.Add(esSuperAdminParam);
                command.Parameters.Add(ubicacionParam);

                await command.ExecuteNonQueryAsync();

                bool autenticado = Convert.ToBoolean(respuestaParam.Value);
                if (!autenticado)
                {
                    ModelState.AddModelError(string.Empty, mensajeParam.Value.ToString());
                    return View(model);
                }

                string EsMedico;
                var result = ObtenerEsMedico(idUsuarioParam.Value.ToString());
                if (result is OkObjectResult okResult)
                {
                    EsMedico = okResult.Value.ToString();
                }
                else
                {
                    EsMedico = "NO";
                }

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, model.Usuario),
                    new Claim("IdUsuario", idUsuarioParam.Value.ToString()),
                    new Claim("EsSuperAdmin", esSuperAdminParam.Value.ToString()),
                    new Claim("Ubicacion", ubicacionParam.Value.ToString()),
                    new Claim("EsMedico", EsMedico)
                };

                if (int.TryParse(idUsuarioParam.Value.ToString(), out int idUsuario))
                {
                    var ubicacion = ubicacionParam.Value.ToString();
                    int.TryParse(ubicacion, out var idUbicacion);

                    var perfil = await _adminUsuarios.Usuarios
                        .Where(u => u.IdUsuario == idUsuario && u.IdBdacceso == 14)
                        .Select(u => u.IdPerfil)
                        .FirstOrDefaultAsync();

                    string rolClaim = perfil switch
                    {
                        1 => "Admin",     // Master
                        2 => "Admin",     // Administrador
                        6 => "Super",     // Supervisor
                        _ => "Usuario"    // Todo lo demás
                    };

                    claims.Add(new Claim(ClaimTypes.Role, rolClaim));
                    claims.Add(new Claim("RoleId", perfil.ToString()));
                }

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error de autenticación: " + ex.Message);
                return View(model);
            }
        }

        public IActionResult ObtenerEsMedico(string usuarioId)
        {
            // Recuperar el ConnectionString desde el archivo appsettings.json
            var connectionString = _configuration.GetConnectionString("ManguaSQL_Con");

            // Variable para almacenar el valor de EsMedico
            string esMedico = string.Empty;

            // Conectar a la base de datos y ejecutar la consulta
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    // Escribir la consulta SQL para obtener el valor de EsMedico
                    string query = "SELECT EsDoctor FROM USUARIO WHERE IdUsuario = @UsuarioId";  // Asume que tienes un campo 'UsuarioId' o algo similar.

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Agregar el parámetro para evitar inyecciones SQL
                        command.Parameters.AddWithValue("@UsuarioId", usuarioId);

                        // Ejecutar la consulta y obtener el valor
                        esMedico = (string)command.ExecuteScalar();  // 'ExecuteScalar' devuelve el valor de la primera columna de la primera fila
                    }
                }
                catch (Exception ex)
                {
                    // Manejar errores (opcional)
                    Console.WriteLine("Error: " + ex.Message);
                }
            }

            // Puedes devolver el valor al frontend o hacer algo con el dato obtenido
            return Ok(esMedico);
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Cuenta");
        }

        public static string Encriptar(string pass, string sClave, Boolean vAccion)
        {
            int LenOri;
            int LenClave;
            int i = 0;
            int j;
            int cO;
            int cC;
            int k;
            string strx;

            Encoding ascii = Encoding.ASCII;

            if (string.IsNullOrEmpty(pass))
            {
                LenOri = 0;
                LenClave = 0;

                return null!;
            }
            else
            {
                LenOri = pass.Length;
                LenClave = sClave.Length;



                byte[] asciipass = Encoding.ASCII.GetBytes(pass);
                byte[] asciisclave = Encoding.ASCII.GetBytes(sClave);

                char[] strv = new char[ascii.GetCharCount(asciipass, 0, asciipass.Length)];
                var charsv = new byte[LenOri];

                for (j = 0; j < LenOri; j++)
                {

                    if (i > LenClave - 1)
                    {
                        i = 0;
                    }

                    cO = asciipass[j];
                    cC = asciisclave[i];
                    i++;
                    if (vAccion)
                    {
                        k = cO + cC;
                        if (k > 255)
                        {
                            k -= 255;
                        }
                    }
                    else
                    {
                        k = cO - cC;
                        if (k < 0)
                        {
                            k += 255;
                        }
                    }
                    charsv[j] = ((byte)k);

                }

                strx = String.Join(";", charsv);

                return strx;

            }
        }
    }
}
