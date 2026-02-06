using System;
using System.Collections.Generic;
using System.Linq;
using CinemaApp.Core;

namespace CinemaApp.Application
{
    public class ApplicationManager
    {
        private List<Pelicula> _peliculas;

        public ApplicationManager()
        {
            _peliculas = new List<Pelicula>();
            SeedData(); // Populate with 25 movie objects
        }

        private void SeedData()
        {
            // Sample Actors
            var actor1 = new Actor("Tom Hanks", "Estados Unidos", "Masculino", 67);
            var actor2 = new Actor("Natalie Portman", "Israel", "Femenino", 42);
            var actor3 = new Actor("Chris Evans", "Estados Unidos", "Masculino", 42);
            var actor4 = new Actor("Scarlett Johansson", "Estados Unidos", "Femenino", 39);
            var actor5 = new Actor("Hugh Jackman", "Australia", "Masculino", 55);
            var actor6 = new Actor("Nicole Kidman", "Australia", "Femenino", 56);
            var actor7 = new Actor("Brad Pitt", "Estados Unidos", "Masculino", 60);
            var actor8 = new Actor("Angelina Jolie", "Estados Unidos", "Femenino", 48);
            var actor9 = new Actor("Christian Bale", "Reino Unido", "Masculino", 50);
            var actor10 = new Actor("Cate Blanchett", "Australia", "Femenino", 54);
            var actor11 = new Actor("Leonardo DiCaprio", "Estados Unidos", "Masculino", 49);
            var actor12 = new Actor("Jennifer Lawrence", "Estados Unidos", "Femenino", 33);
            var actor13 = new Actor("Russell Crowe", "Nueva Zelanda", "Masculino", 60);
            var actor14 = new Actor("Margot Robbie", "Australia", "Femenino", 33);
            var actor15 = new Actor("Joaquin Phoenix", "Puerto Rico", "Masculino", 49);
            var actor16 = new Actor("Helena Bonham Carter", "Reino Unido", "Femenino", 57);
            var actor17 = new Actor("Daniel Kaluuya", "Reino Unido", "Masculino", 35);
            var actor18 = new Actor("Lupita Nyong'o", "Kenia", "Femenino", 41);
            var actor19 = new Actor("Idris Elba", "Reino Unido", "Masculino", 51);
            var actor20 = new Actor("Gal Gadot", "Israel", "Femenino", 38);
            var actor21 = new Actor("Dwayne Johnson", "Estados Unidos", "Masculino", 51);
            var actor22 = new Actor("Vin Diesel", "Estados Unidos", "Masculino", 56);
            var actor23 = new Actor("Jason Statham", "Reino Unido", "Masculino", 56);
            var actor24 = new Actor("Charlize Theron", "Sudáfrica", "Femenino", 48);
            var actor25 = new Actor("Keanu Reeves", "Líbano", "Masculino", 59);

            // Populate 25 movies
            _peliculas.Add(new Pelicula("Forrest Gump", 1994, "Drama", 10, new List<Actor> { actor1 }));
            _peliculas.Add(new Pelicula("El Cisne Negro", 2010, "Terror", 9, new List<Actor> { actor2 }));
            _peliculas.Add(new Pelicula("Capitán América", 2011, "Accion", 8, new List<Actor> { actor3, actor4 }));
            _peliculas.Add(new Pelicula("Logan", 2017, "Accion", 10, new List<Actor> { actor5 }));
            _peliculas.Add(new Pelicula("Moulin Rouge", 2001, "Musical", 7, new List<Actor> { actor6, actor13 }));
            _peliculas.Add(new Pelicula("Guerra Mundial Z", 2013, "Terror", 7, new List<Actor> { actor7 }));
            _peliculas.Add(new Pelicula("Maléfica", 2014, "Fantasia", 6, new List<Actor> { actor8 }));
            _peliculas.Add(new Pelicula("El Caballero Oscuro", 2008, "Accion", 10, new List<Actor> { actor9 }));
            _peliculas.Add(new Pelicula("Thor: Ragnarok", 2017, "Accion", 8, new List<Actor> { actor10, actor19 }));
            _peliculas.Add(new Pelicula("Origen", 2010, "Ciencia Ficción", 9, new List<Actor> { actor11 }));
            _peliculas.Add(new Pelicula("Los Juegos del Hambre", 2012, "Accion", 7, new List<Actor> { actor12 }));
            _peliculas.Add(new Pelicula("Gladiador", 2000, "Accion", 10, new List<Actor> { actor13 }));
            _peliculas.Add(new Pelicula("El Lobo de Wall Street", 2013, "Drama", 9, new List<Actor> { actor11, actor14 }));
            _peliculas.Add(new Pelicula("Joker", 2019, "Drama", 10, new List<Actor> { actor15 }));
            _peliculas.Add(new Pelicula("Alicia en el País de las Maravillas", 2010, "Fantasia", 6, new List<Actor> { actor16 }));
            _peliculas.Add(new Pelicula("¡Huye!", 2017, "Terror", 9, new List<Actor> { actor17 }));
            _peliculas.Add(new Pelicula("Nosotros", 2019, "Terror", 8, new List<Actor> { actor18 }));
            _peliculas.Add(new Pelicula("El Libro de la Selva", 2016, "Aventura", 7, new List<Actor> { actor19 }));
            _peliculas.Add(new Pelicula("Wonder Woman", 2017, "Accion", 8, new List<Actor> { actor20 }));
            _peliculas.Add(new Pelicula("Jumanji", 2017, "Aventura", 7, new List<Actor> { actor21 }));
            _peliculas.Add(new Pelicula("Fast & Furious 9", 2021, "Accion", 6, new List<Actor> { actor22 }));
            _peliculas.Add(new Pelicula("Transporter", 2002, "Accion", 7, new List<Actor> { actor23 }));
            _peliculas.Add(new Pelicula("Mad Max: Furia en la carretera", 2015, "Accion", 9, new List<Actor> { actor24 }));
            _peliculas.Add(new Pelicula("Matrix", 1999, "Ciencia Ficción", 10, new List<Actor> { actor25 }));
            _peliculas.Add(new Pelicula("Pesadilla en Elm Street", 1984, "Terror", 8, new List<Actor> { actor1 })); // Adding another horror movie
        }

        // Caso de uso 1: Consultar todas las películas en el sistema
        public List<Pelicula> ObtenerTodasLasPeliculas()
        {
            return _peliculas;
        }

        // Caso de uso 2: Consultar las películas de género acción
        public List<Pelicula> ObtenerPeliculasPorGenero(string genero)
        {
            return _peliculas.Where(p => p.Genero.Equals(genero, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        // Caso de uso 3: Consultar todos los actores que han trabajado en películas de terror
        // Asumiendo que "errores" fue un typo y se refería a "actores"
        public List<Actor> ObtenerActoresDePeliculasDeTerror()
        {
            return _peliculas
                .Where(p => p.Genero.Equals("Terror", StringComparison.OrdinalIgnoreCase))
                .SelectMany(p => p.Actores)
                .Distinct()
                .ToList();
        }

        // Caso de uso 4: Consultar a todos los actores australianos
        public List<Actor> ObtenerActoresPorNacionalidad(string pais)
        {
            return _peliculas
                .SelectMany(p => p.Actores)
                .Where(a => a.Pais.Equals(pais, StringComparison.OrdinalIgnoreCase))
                .Distinct()
                .ToList();
        }

        // Caso de uso 5: Consultar todas las películas con calificación perfecta (asumiendo 10)
        public List<Pelicula> ObtenerPeliculasConCalificacionPerfecta()
        {
            return _peliculas.Where(p => p.Calificacion == 10).ToList();
        }
    }
}
