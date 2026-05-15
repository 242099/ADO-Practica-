namespace Practica6_CRUD.Modelos
{
    public class Editorial
    {
        public int idEditorial { get; set; }

        public string nombreEditorial { get; set; } = string.Empty;

        public override string ToString()
        {
            return nombreEditorial;
        }
    }
}