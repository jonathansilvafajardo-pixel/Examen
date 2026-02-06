using System;
using System.Collections.Generic;
using CinemaApp.Core;
using CinemaApp.Application;

namespace CinemaApp
{
    class Program
    {
        static void Main(string[] args)
        {
            ApplicationManager appManager = new ApplicationManager();

            Console.WriteLine("--- Consultar todas las películas en el sistema ---");
            List<Pelicula> todasLasPeliculas = appManager.ObtenerTodasLasPeliculas();
            foreach (var p in todasLasPeliculas)
            {
                Console.WriteLine($"  - {p.Nombre} ({p.AñoDeEstreno}) - Género: {p.Genero}, Calificación: {p.Calificacion}");
            }
            Console.WriteLine($"Total de películas: {todasLasPeliculas.Count}\n");

            Console.WriteLine("--- Consultar las películas de género Acción ---");
            List<Pelicula> peliculasAccion = appManager.ObtenerPeliculasPorGenero("Accion");
            foreach (var p in peliculasAccion)
            {
                Console.WriteLine($"  - {p.Nombre} ({p.AñoDeEstreno})");
            }
            Console.WriteLine($"Total de películas de Acción: {peliculasAccion.Count}\n");

            Console.WriteLine("--- Consultar todos los actores que han trabajado en películas de Terror ---");
            List<Actor> actoresTerror = appManager.ObtenerActoresDePeliculasDeTerror();
            foreach (var a in actoresTerror)
            {
                Console.WriteLine($"  - {a.Nombre} ({a.Pais})");
            }
            Console.WriteLine($"Total de actores en películas de Terror: {actoresTerror.Count}\n");


            Console.WriteLine("--- Consultar a todos los actores australianos ---");
            List<Actor> actoresAustralianos = appManager.ObtenerActoresPorNacionalidad("Australia");
            foreach (var a in actoresAustralianos)
            {
                Console.WriteLine($"  - {a.Nombre}");
            }
            Console.WriteLine($"Total de actores australianos: {actoresAustralianos.Count}\n");

            Console.WriteLine("--- Consultar todas las películas con calificación perfecta (10/10) ---");
            List<Pelicula> peliculasPerfectas = appManager.ObtenerPeliculasConCalificacionPerfecta();
            foreach (var p in peliculasPerfectas)
            {
                Console.WriteLine($"  - {p.Nombre} ({p.AñoDeEstreno}) - Género: {p.Genero}");
            }
            Console.WriteLine($"Total de películas con calificación perfecta: {peliculasPerfectas.Count}\n");
        }
    }
}