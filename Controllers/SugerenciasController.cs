using Microsoft.AspNetCore.Mvc;
using ProyectoPeliculas.Models;

namespace ProyectoPeliculas.Controllers
{
    public class SugerenciasController : Controller
    {
        [HttpGet]
        public IActionResult Crear()
        {
            ViewBag.Categorias = DatosPeliculas.Categorias;
            return View();
        }

        [HttpPost]
        public IActionResult Crear(PeliculaSugerida sugerencia)
        {
            ViewBag.Categorias = DatosPeliculas.Categorias;

            if (!ModelState.IsValid)
            {
                return View(sugerencia);
            }
            
            TempData["TituloSugerido"] = sugerencia.Titulo;
            return RedirectToAction("Gracias");
        }

        public IActionResult Gracias()
        {
            return View();
        }
    }
}
