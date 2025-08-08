using Microsoft.AspNetCore.Mvc;
using ProyectoPeliculas.Models;

namespace ProyectoPeliculas.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View(DatosPeliculas.Categorias);
        }
    }
}
