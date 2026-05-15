using Practica6_CRUD.Modelos;
using Practica6_CRUD.Servicios;
using System.Windows.Controls;

namespace Practica6_CRUD.Vistas
{
    public partial class VistaLibros : UserControl
    {
        private List<VistaLibro> libros = new List<VistaLibro>();
        private ServicioLibro srv;

        public VistaLibros()
        {
            InitializeComponent();
            srv = new ServicioLibro();
            getLibros();
        }

        private void getLibros()
        {
            libros = srv.Libros();
            lvLib.ItemsSource = libros;
        }
    }
}