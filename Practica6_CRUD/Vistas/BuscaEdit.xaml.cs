using Practica6_CRUD.Modelos;
using Practica6_CRUD.Servicios;
using System.Windows;
using System.Windows.Controls;

namespace Practica6_CRUD.Vistas
{
    public partial class BuscaEdit : UserControl
    {
        ServicioEditorial srv;
        Editorial ed;

        public BuscaEdit()
        {
            InitializeComponent();
            localizado.Visibility = Visibility.Hidden; // Asegura que inicie oculto [cite: 696]
            srv = new ServicioEditorial();
            ed = null;
        }

        private void buscarBtn_Click(object sender, RoutedEventArgs e)
        {
            ed = srv.Buscar(buscaNombreTxt.Text); // Busca en la base de datos [cite: 703]
            if (ed != null)
            {
                idTxt.Content = ed.idEditorial; // Asigna el ID encontrado [cite: 705]
                nombreTxt.Text = ed.nombreEditorial; // Asigna el nombre encontrado [cite: 706]
                localizado.Visibility = Visibility.Visible; // Muestra el contenedor [cite: 707]
            }
            else
            {
                MessageBox.Show("Esa editorial no está registrada");
            }
        }

        private void actualBtn_Click(object sender, RoutedEventArgs e)
        {
            ed.nombreEditorial = nombreTxt.Text.ToUpper();
            srv.Actualizar(ed); // Envía los cambios a la base de datos [cite: 737]
            limpiar();
        }

        private void elimlBtn_Click(object sender, RoutedEventArgs e)
        {
            var resp = MessageBox.Show("¿Desea eliminar la editorial?", "Eliminando..",
                       MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (resp == MessageBoxResult.Yes)
            {
                srv.Borrar(Int32.Parse(idTxt.Content.ToString())); // Ejecuta el borrado [cite: 717]
                limpiar();
            }
        }

        private void cancelBtn_Click(object sender, RoutedEventArgs e)
        {
            limpiar();
        }

        private void limpiar()
        {
            nombreTxt.Text = string.Empty;
            idTxt.Content = string.Empty;
            localizado.Visibility = Visibility.Hidden; // Oculta el contenedor nuevamente [cite: 744]
            buscaNombreTxt.Text = string.Empty;
            ed = null;
            buscaNombreTxt.Focus();
        }
    }
}