using System.Collections.Generic;

namespace ProyectoPeliculas.Models
{
    public static class DatosPeliculas
    {
        public static List<string> Categorias { get; } = new List<string>
        {
            "Acción",
            "Comedia",
            "Drama"
        };

        public static List<Pelicula> Peliculas { get; } = new List<Pelicula>
        {
            new Pelicula { Id = 1, Titulo = "Mad Max: Fury Road", Director = "George Miller", Año = 2015, Categoria = "Acción" },
            new Pelicula { Id = 2, Titulo = "John Wick", Director = "Chad Stahelski", Año = 2014, Categoria = "Acción" },
            new Pelicula { Id = 3, Titulo = "Gladiador", Director = "Ridley Scott", Año = 2000, Categoria = "Acción" },
            new Pelicula { Id = 4, Titulo = "El Caballero de la Noche", Director = "Christopher Nolan", Año = 2008, Categoria = "Acción" },
            new Pelicula { Id = 5, Titulo = "Origen", Director = "Christopher Nolan", Año = 2010, Categoria = "Acción" },
            new Pelicula { Id = 6, Titulo = "Avengers: Endgame", Director = "Anthony y Joe Russo", Año = 2019, Categoria = "Acción" },
            new Pelicula { Id = 7, Titulo = "Matrix", Director = "Lana y Lilly Wachowski", Año = 1999, Categoria = "Acción" },
            new Pelicula { Id = 8, Titulo = "Terminator 2: El juicio final", Director = "James Cameron", Año = 1991, Categoria = "Acción" },
            new Pelicula { Id = 9, Titulo = "Duro de matar", Director = "John McTiernan", Año = 1988, Categoria = "Acción" },
            new Pelicula { Id = 10, Titulo = "Pantera Negra", Director = "Ryan Coogler", Año = 2018, Categoria = "Acción" },

            new Pelicula { Id = 11, Titulo = "Superbad", Director = "Greg Mottola", Año = 2007, Categoria = "Comedia" },
            new Pelicula { Id = 12, Titulo = "¿Qué pasó ayer?", Director = "Todd Phillips", Año = 2009, Categoria = "Comedia" },
            new Pelicula { Id = 13, Titulo = "La máscara", Director = "Chuck Russell", Año = 1994, Categoria = "Comedia" },
            new Pelicula { Id = 14, Titulo = "Un loco viaje", Director = "John Hughes", Año = 1987, Categoria = "Comedia" },
            new Pelicula { Id = 15, Titulo = "Scary Movie", Director = "Keenen Ivory Wayans", Año = 2000, Categoria = "Comedia" },
            new Pelicula { Id = 16, Titulo = "Ligeramente embarazada", Director = "Judd Apatow", Año = 2007, Categoria = "Comedia" },
            new Pelicula { Id = 17, Titulo = "Tonto y más tonto", Director = "Peter Farrelly", Año = 1994, Categoria = "Comedia" },
            new Pelicula { Id = 18, Titulo = "Zoolander", Director = "Ben Stiller", Año = 2001, Categoria = "Comedia" },
            new Pelicula { Id = 19, Titulo = "Mi pobre angelito", Director = "Chris Columbus", Año = 1990, Categoria = "Comedia" },
            new Pelicula { Id = 20, Titulo = "Click", Director = "Frank Coraci", Año = 2006, Categoria = "Comedia" },

            new Pelicula { Id = 21, Titulo = "Cadena perpetua", Director = "Frank Darabont", Año = 1994, Categoria = "Drama" },
            new Pelicula { Id = 22, Titulo = "Forrest Gump", Director = "Robert Zemeckis", Año = 1994, Categoria = "Drama" },
            new Pelicula { Id = 23, Titulo = "El pianista", Director = "Roman Polanski", Año = 2002, Categoria = "Drama" },
            new Pelicula { Id = 24, Titulo = "La lista de Schindler", Director = "Steven Spielberg", Año = 1993, Categoria = "Drama" },
            new Pelicula { Id = 25, Titulo = "En busca de la felicidad", Director = "Gabriele Muccino", Año = 2006, Categoria = "Drama" },
            new Pelicula { Id = 26, Titulo = "Belleza americana", Director = "Sam Mendes", Año = 1999, Categoria = "Drama" },
            new Pelicula { Id = 27, Titulo = "Una mente brillante", Director = "Ron Howard", Año = 2001, Categoria = "Drama" },
            new Pelicula { Id = 28, Titulo = "El curioso caso de Benjamin Button", Director = "David Fincher", Año = 2008, Categoria = "Drama" },
            new Pelicula { Id = 29, Titulo = "Titanic", Director = "James Cameron", Año = 1997, Categoria = "Drama" },
            new Pelicula { Id = 30, Titulo = "Joker", Director = "Todd Phillips", Año = 2019, Categoria = "Drama" }
        };
    }
}
