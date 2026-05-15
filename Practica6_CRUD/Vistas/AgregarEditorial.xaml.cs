using Practica6_CRUD.Modelos;
using Practica6_CRUD.Servicios;
using System.Windows;
using System.Windows.Controls;

namespace Practica6_CRUD.Vistas
{
    public partial class AgregarEditorial : UserControl
    {
        char opc;
        ServicioEditorial srv;
        Editorial ed;

        public AgregarEditorial(char opc, int id)
        {
            InitializeComponent();
            srv = new ServicioEditorial();
            nombreTxt.Focus();
        }

        private void guardaBtn_Click(object sender, RoutedEventArgs e)
        {
            string nombre = nombreTxt.Text.ToUpper();
            if (nombre.Length > 0)
            {
                // Se evalúa si el servicio logró hacer el INSERT en MySQL
                bool exito = srv.Insertar(nombre);

                if (exito)
                {
                    MessageBox.Show("Editorial guardada exitosamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                    limpiar();
                }
                else
                {
                    MessageBox.Show("Hubo un error al intentar guardar en la base de datos. Revisa el código de tu ServicioEditorial.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("No hay datos para almacenar", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void cancelBtn_Click(object sender, RoutedEventArgs e)
        {
            limpiar();
        }

        private void limpiar()
        {
            nombreTxt.Text = string.Empty;
            ed = null;
            nombreTxt.Focus();
        }
    }
}