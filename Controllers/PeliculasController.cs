using Microsoft.AspNetCore.Mvc;
using ProyectoPeliculas.Models;
using System.Linq;

namespace ProyectoPeliculas.Controllers
{
    public class PeliculasController : Controller
    {
        public IActionResult Lista(string categoria)
        {
            if (string.IsNullOrWhiteSpace(categoria))
                return RedirectToAction("Index", "Home");

            var peliculas = DatosPeliculas.Peliculas
                .Where(p => p.Categoria == categoria)
                .ToList();

            ViewBag.Categoria = categoria;
            return View(peliculas);
        }
    }
}
