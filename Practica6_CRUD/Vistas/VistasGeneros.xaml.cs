using Practica6_CRUD.Modelos;
using Practica6_CRUD.Servicios;
using System.Windows.Controls;


namespace Practica6_CRUD.Vistas
{
    public partial class VistasGeneros : UserControl
    {
        private List<Genero> generos;
        private ServicioGenero srv;

        public VistasGeneros()
        {
            InitializeComponent();
            srv = new ServicioGenero();
            getGeneros();
        }

        private void getGeneros()
        {
            // Llamamos al método que ya existe en tu ServicioGenero
            generos = srv.Generos();

            // Asignamos la lista a la tabla visual
            lvGen.ItemsSource = generos;
        }
    }
}