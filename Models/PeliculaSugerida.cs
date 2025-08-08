using System.ComponentModel.DataAnnotations;

namespace ProyectoPeliculas.Models
{
    public class PeliculaSugerida
    {
        [Required(ErrorMessage = "El título es obligatorio")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El director es obligatorio")]
        public string Director { get; set; } = string.Empty;

        [Required(ErrorMessage = "El año es obligatorio")]
        [Range(1900, 2100, ErrorMessage = "Ingrese un año válido")]
        public int Año { get; set; }

        [Required(ErrorMessage = "La categoría es obligatoria")]
        public string Categoria { get; set; } = string.Empty;
    }
}
