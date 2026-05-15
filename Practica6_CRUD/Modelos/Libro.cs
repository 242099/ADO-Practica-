namespace Practica6_CRUD.Modelos
{
    public class Libro
    {
        public string isbn { get; set; } = string.Empty;

        public string titulo { get; set; } = string.Empty;

        public int idAutor { get; set; }

        public int idGenero { get; set; }

        public int idEd { get; set; }

        public int edicion { get; set; }

        public int añoEd { get; set; }


        public override string ToString()
        {
            return titulo;
        }
    }
}