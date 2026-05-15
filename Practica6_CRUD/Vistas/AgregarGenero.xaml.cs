using Practica6_CRUD.Servicios;
using System.Windows;
using System.Windows.Controls;

namespace Practica6_CRUD.Vistas
{
    public partial class AgregarGenero : UserControl
    {
        ServicioGenero srv;

        public AgregarGenero()
        {
            InitializeComponent();
            srv = new ServicioGenero();
            genTxt.Focus();
        }

        private void guardaBtn_Click(object sender, RoutedEventArgs e)
        {
            string nombre = genTxt.Text.ToUpper();
            if (nombre.Length > 0)
            {
                // Invocamos el método de inserción que creamos en ServicioGenero
                bool exito = srv.Insertar(nombre);

                if (exito)
                {
                    MessageBox.Show("Género guardado correctamente.", "Éxito");
                    limpiar();
                }
                else
                {
                    MessageBox.Show("Error al guardar en la base de datos.");
                }
            }
            else
            {
                MessageBox.Show("Ingresa el nombre del género.");
            }
        }

        private void cancelBtn_Click(object sender, RoutedEventArgs e)
        {
            limpiar();
        }

        private void limpiar()
        {
            genTxt.Text = string.Empty;
            genTxt.Focus();
        }
    }
}