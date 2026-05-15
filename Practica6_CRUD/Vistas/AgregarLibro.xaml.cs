using Practica6_CRUD.Modelos;
using Practica6_CRUD.Servicios;
using System.Windows;
using System.Windows.Controls;
namespace Practica6_CRUD.Vistas
{
    public partial class AgregarLibro : UserControl
    {
        ServicioLibro srvLib;
        Libro libro;
        List<Autor> listaAutores;
        List<Editorial> listaEdit;
        List<Genero> listaGen;

        public AgregarLibro()
        {
            InitializeComponent();
            srvLib = new ServicioLibro();
            isbnTxt.Focus();
            llenarCombos();
        }

        private void llenarCombos()
        {
            ServicioAutor srvAut = new ServicioAutor();
            ServicioEditorial srvEd = new ServicioEditorial();
            ServicioGenero srvGen = new ServicioGenero();

            // Llenar Autores (Se agregó una validación para evitar crash si la tabla está vacía)
            listaAutores = srvAut.Autores();
            autorCbo.ItemsSource = listaAutores;
            if (listaAutores != null && listaAutores.Count > 0) autorCbo.SelectedIndex = 0;

            // Llenar Editoriales
            listaEdit = srvEd.Editoriales();
            editCbo.ItemsSource = listaEdit;
            if (listaEdit != null && listaEdit.Count > 0) editCbo.SelectedIndex = 0;

            // Llenar Géneros
            listaGen = srvGen.Generos();
            genCbo.ItemsSource = listaGen;
            if (listaGen != null && listaGen.Count > 0) genCbo.SelectedIndex = 0;
        }

        private void guardaBtn_Click(object sender, RoutedEventArgs e)
        {
            // Validamos que los textos no estén vacíos y que se haya seleccionado algo en los ComboBox
            if (isbnTxt.Text.Length > 0 && titTxt.Text.Length > 0 &&
                autorCbo.SelectedItem != null && editCbo.SelectedItem != null && genCbo.SelectedItem != null)
            {
                try
                {
                    libro = new Libro();
                    libro.isbn = isbnTxt.Text;
                    libro.titulo = titTxt.Text;

                    // Si el usuario escribe letras en lugar de números aquí, el catch lo atrapará
                    libro.edicion = Int32.Parse(edicTxt.Text);
                    libro.añoEd = Int32.Parse(añoTxt.Text);

                    libro.idAutor = (autorCbo.SelectedItem as Autor).idAutor;
                    libro.idEd = (editCbo.SelectedItem as Editorial).idEditorial;
                    libro.idGenero = (genCbo.SelectedItem as Genero).idGenero;

                    // Evaluamos si guardó correctamente en BD
                    bool exito = srvLib.Insertar(libro);

                    if (exito)
                    {
                        MessageBox.Show("Libro guardado exitosamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                        limpiar();
                    }
                    else
                    {
                        MessageBox.Show("Error al intentar guardar en la base de datos.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (FormatException)
                {
                    MessageBox.Show("Por favor ingresa números válidos en los campos de Edición y Año.", "Error de formato", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else
            {
                MessageBox.Show("Faltan datos por llenar o no hay elementos seleccionados en las listas.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void limpiar()
        {
            isbnTxt.Text = string.Empty;
            titTxt.Text = string.Empty;
            edicTxt.Text = string.Empty;
            añoTxt.Text = string.Empty;

            if (autorCbo.Items.Count > 0) autorCbo.SelectedIndex = 0;
            if (editCbo.Items.Count > 0) editCbo.SelectedIndex = 0;
            if (genCbo.Items.Count > 0) genCbo.SelectedIndex = 0;

            isbnTxt.Focus();
        }

        private void cancelBtn_Click(object sender, RoutedEventArgs e)
        {
            limpiar();
        }
    }
}