namespace CinemaApp.Core
{
    public class Actor
    {
        public string Nombre { get; set; }
        public string Pais { get; set; }
        public string Genero { get; set; }
        public int Edad { get; set; }

        public Actor(string nombre, string pais, string genero, int edad)
        {
            Nombre = nombre;
            Pais = pais;
            Genero = genero;
            Edad = edad;
        }
    }
}
