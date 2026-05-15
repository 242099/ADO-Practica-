using Practica6_CRUD.Vistas;
using System.Windows;

namespace Practica6_CRUD
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // ==========================================
        //   MÉTODOS PARA EL MENÚ DE EDITORIALES
        // ==========================================

        private void NuevaEdItm_Click(object sender, RoutedEventArgs e)
        {
            Contenido.Content = new AgregarEditorial('g', 0);
        }

        private void MostrarEdItm_Click(object sender, RoutedEventArgs e)
        {
            Contenido.Content = new VistaEditoriales();
        }

        private void BuscaEdItm_Click(object sender, RoutedEventArgs e)
        {
            Contenido.Content = new BuscaEdit();
        }

        private void BuscaEditItm_Click(object sender, RoutedEventArgs e)
        {
            Contenido.Content = new BuscaEdit();
        }

        // ==========================================
        //   MÉTODOS PARA EL MENÚ DE LIBROS
        // ==========================================

        private void NuevoLibro_Click(object sender, RoutedEventArgs e)
        {
            // Carga la pantalla para agregar un libro nuevo
            Contenido.Content = new AgregarLibro();
        }

        private void MostrarLibros_Click(object sender, RoutedEventArgs e)
        {
            // Carga la tabla con todos los libros
            Contenido.Content = new VistaLibros();
        }

        private void ConsultarLibro_Click(object sender, RoutedEventArgs e)
        {
            // ¡La pantalla por fin existe y se carga aquí!
            Contenido.Content = new BuscarLibro();
        }

        // ==========================================
        //   MÉTODOS PARA EL MENÚ DE AUTORES
        // ==========================================

        private void NuevoAutor_Click(object sender, RoutedEventArgs e) { Contenido.Content = new AgregarAutor(); }
        private void MostrarAutores_Click(object sender, RoutedEventArgs e) { Contenido.Content = new VistaAutores(); }
        private void ConsultarAutor_Click(object sender, RoutedEventArgs e) { Contenido.Content = new BuscarAutor(); }


        // ==========================================
        //   MÉTODOS PARA EL MENÚ DE GÉNEROS
        // ==========================================

        private void NuevoGenero_Click(object sender, RoutedEventArgs e)
        {

            Contenido.Content = new AgregarGenero();
        }
        private void MostrarGeneros_Click(object sender, RoutedEventArgs e)
        {
            // Ahora inyectamos la nueva vista en el centro de la pantalla
            Contenido.Content = new VistasGeneros();
        }
        private void ConsultarGenero_Click(object sender, RoutedEventArgs e)
        {
            Contenido.Content = new BuscarGenero();
        }



    }
}