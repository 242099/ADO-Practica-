using Practica6_CRUD.Modelos;
using Practica6_CRUD.Servicios;
using System.Windows;
using System.Windows.Controls;

namespace Practica6_CRUD.Vistas
{
    public partial class BuscarAutor : UserControl
    {
        public BuscarAutor()
        {
            InitializeComponent();
            buscaTxt.Focus(); // Coloca el cursor en la caja de texto al abrir la pantalla
        }

        private void buscaBtn_Click(object sender, RoutedEventArgs e)
        {
            // Tomamos el texto y quitamos los espacios en blanco a los lados
            string criterio = buscaTxt.Text.Trim();

            if (criterio.Length > 0)
            {
                ServicioAutor srv = new ServicioAutor();

                // Llamamos al método Buscar que creamos en ServicioAutor
                List<Autor> resultados = srv.Buscar(criterio);

                if (resultados.Count > 0)
                {
                    // Si hay resultados, llenamos la tabla
                    lvAut.ItemsSource = resultados;
                }
                else
                {
                    // Si la lista viene vacía, avisamos y limpiamos la tabla
                    MessageBox.Show("No se encontraron autores con ese nombre o apellido.", "Sin resultados", MessageBoxButton.OK, MessageBoxImage.Information);
                    lvAut.ItemsSource = null;
                }
            }
            else
            {
                MessageBox.Show("Por favor escribe un nombre o apellido para buscar.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                buscaTxt.Focus();
            }
        }
    }
}