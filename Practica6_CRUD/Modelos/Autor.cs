namespace Practica6_CRUD.Modelos
{
    public class Autor
    {
        public int idAutor { get; set; }

        public string nombreAutor { get; set; } = string.Empty;

        public string apellido1 { get; set; } = string.Empty;
        public string apellido2 { get; set; } = string.Empty;

        public string nacionalidad { get; set; } = string.Empty;

        public override string ToString()
        {
            return nombreAutor + " " + apellido1 + " " + apellido2;
        }
    }
}
