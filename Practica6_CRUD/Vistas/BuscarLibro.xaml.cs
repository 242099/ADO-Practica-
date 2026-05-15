using Practica6_CRUD.Modelos;
using Practica6_CRUD.Servicios;
using System.Windows;
using System.Windows.Controls;

namespace Practica6_CRUD.Vistas
{
    public partial class BuscarLibro : UserControl
    {
        public BuscarLibro()
        {
            InitializeComponent();
            buscaTxt.Focus();
        }

        private void buscaBtn_Click(object sender, RoutedEventArgs e)
        {
            string criterio = buscaTxt.Text.Trim();

            if (criterio.Length > 0)
            {
                ServicioLibro srv = new ServicioLibro();
                List<Libro> resultados = srv.Buscar(criterio);

                if (resultados.Count > 0)
                {
                    lvLibros.ItemsSource = resultados;
                }
                else
                {
                    MessageBox.Show("No se encontraron libros con ese título.", "Sin resultados", MessageBoxButton.OK, MessageBoxImage.Information);
                    lvLibros.ItemsSource = null;
                }
            }
            else
            {
                MessageBox.Show("Por favor escribe el título del libro a buscar.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                buscaTxt.Focus();
            }
        }
    }
}