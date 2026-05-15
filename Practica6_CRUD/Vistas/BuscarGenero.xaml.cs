using Practica6_CRUD.Modelos;
using Practica6_CRUD.Servicios;
using System.Windows;
using System.Windows.Controls;

namespace Practica6_CRUD.Vistas
{
    public partial class BuscarGenero : UserControl
    {
        public BuscarGenero()
        {
            InitializeComponent();
            buscaTxt.Focus();
        }

        private void buscaBtn_Click(object sender, RoutedEventArgs e)
        {
            string criterio = buscaTxt.Text.Trim();

            if (criterio.Length > 0)
            {
                ServicioGenero srv = new ServicioGenero();
                List<Genero> resultados = srv.Buscar(criterio);

                if (resultados.Count > 0)
                {
                    lvGen.ItemsSource = resultados;
                }
                else
                {
                    MessageBox.Show("No se encontraron géneros con ese nombre.", "Sin resultados");
                    lvGen.ItemsSource = null;
                }
            }
            else
            {
                MessageBox.Show("Por favor escribe el nombre de un género para buscar.", "Aviso");
                buscaTxt.Focus();
            }
        }
    }
}