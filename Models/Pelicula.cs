namespace ProyectoPeliculas.Models
{
    public class Pelicula
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Director { get; set; } = string.Empty;
        public int Año { get; set; }
        public string Categoria { get; set; } = string.Empty;
    }
}
