using System.Collections.Generic;

namespace CinemaApp.Core
{
    public class Pelicula
    {
        public string Nombre { get; set; }
        public int AñoDeEstreno { get; set; }
        public string Genero { get; set; }
        public int Calificacion { get; set; } // Assuming a rating out of 10, perfect would be 10.
        public List<Actor> Actores { get; set; }

        public Pelicula(string nombre, int añoDeEstreno, string genero, int calificacion, List<Actor> actores)
        {
            Nombre = nombre;
            AñoDeEstreno = añoDeEstreno;
            Genero = genero;
            Calificacion = calificacion;
            Actores = actores ?? new List<Actor>();
        }
    }
}
