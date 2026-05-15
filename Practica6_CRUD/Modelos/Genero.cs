namespace Practica6_CRUD.Modelos
{
    public class Genero
    {
        public int idGenero { get; set; }

        public string nombreGenero { get; set; } = string.Empty;


        public override string ToString()
        {
            return nombreGenero;
        }
    }
}