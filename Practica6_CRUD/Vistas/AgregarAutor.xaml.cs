using Practica6_CRUD.Modelos;
using Practica6_CRUD.Servicios;
using System.Windows;
using System.Windows.Controls;

namespace Practica6_CRUD.Vistas
{
    public partial class AgregarAutor : UserControl
    {
        public AgregarAutor()
        {
            InitializeComponent();
            nomTxt.Focus(); // Coloca el cursor automáticamente en la primera caja de texto
        }

        private void guardaBtn_Click(object sender, RoutedEventArgs e)
        {
            // Validamos que al menos el nombre y el primer apellido hayan sido escritos
            if (nomTxt.Text.Trim().Length > 0 && ape1Txt.Text.Trim().Length > 0)
            {
                // Creamos el objeto Autor y le pasamos los textos en mayúsculas
                Autor a = new Autor();
                a.nombreAutor = nomTxt.Text.ToUpper();
                a.apellido1 = ape1Txt.Text.ToUpper();
                a.apellido2 = ape2Txt.Text.ToUpper();
                a.nacionalidad = nacTxt.Text.ToUpper();

                // Llamamos al servicio para guardarlo en MySQL
                ServicioAutor srv = new ServicioAutor();
                bool exito = srv.Insertar(a);

                if (exito)
                {
                    MessageBox.Show("Autor guardado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                    limpiar();
                }
                else
                {
                    MessageBox.Show("Hubo un error al intentar guardar en la base de datos.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("El nombre y el primer apellido son obligatorios.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                nomTxt.Focus();
            }
        }

        private void cancelBtn_Click(object sender, RoutedEventArgs e)
        {
            limpiar();
        }

        private void limpiar()
        {
            // Vaciamos todas las cajas de texto
            nomTxt.Text = string.Empty;
            ape1Txt.Text = string.Empty;
            ape2Txt.Text = string.Empty;
            nacTxt.Text = string.Empty;

            // Regresamos el cursor al principio
            nomTxt.Focus();
        }
    }
}