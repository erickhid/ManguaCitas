using System.Diagnostics;
using ManguaCitas.Data.ManguaSQL;
using ManguaCitas.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ManguaCitas.Controllers
{
    
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ManguaSQLContext _contextMangua;

        public HomeController(ILogger<HomeController> logger, ManguaSQLContext contextMangua)
        {
            _logger = logger;
            _contextMangua = contextMangua;
        }

        //public IActionResult Index()
        //{
        //    return View();
        //}

        public async Task<IActionResult> Index()
        {
            if (await ProbarConexionAsync())
            {
                Console.WriteLine("Conexión exitosa.");
                _logger.LogInformation("Conexión a la base de datos establecida correctamente.");
            }
            else
            {
                Console.WriteLine("No se pudo conectar a la base de datos.");
                _logger.LogError("Error al conectar a la base de datos.");
                //return View("ErrorConexion"); // Redirige a una vista de error personalizada
            }

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        

        public async Task<bool> ProbarConexionAsync()
        {
            try
            {
                return await _contextMangua.Database.CanConnectAsync();
            }
            catch (Exception ex)
            {
                // Maneja el error o registra el detalle
                Console.WriteLine($"Error al conectar a la base de datos: {ex.Message}");
                return false;
            }
        }
    }
}
