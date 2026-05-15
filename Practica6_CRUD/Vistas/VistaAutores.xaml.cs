using Practica6_CRUD.Modelos;
using Practica6_CRUD.Servicios;
using System.Windows.Controls;

namespace Practica6_CRUD.Vistas
{
    public partial class VistaAutores : UserControl
    {
        public VistaAutores()
        {
            InitializeComponent();
            getAutores(); // Llamamos a la función en cuanto se abre la pantalla
        }

        private void getAutores()
        {
            // Nos conectamos al servicio y traemos la lista
            ServicioAutor srv = new ServicioAutor();
            List<Autor> listaDeAutores = srv.Autores();

            // Llenamos la tabla visual
            lvAut.ItemsSource = listaDeAutores;
        }
    }
}