using Practica6_CRUD.Modelos;
using Practica6_CRUD.Servicios;
using System.Windows.Controls;

namespace Practica6_CRUD.Vistas
{
    public partial class VistaEditoriales : UserControl
    {
        private List<Editorial> editoriales = new List<Editorial>();
        private ServicioEditorial srv;

        public VistaEditoriales()
        {
            InitializeComponent();
            srv = new ServicioEditorial();
            getEditoriales();
        }

        private void getEditoriales()
        {
            editoriales = srv.Editoriales();
            lvEdit.ItemsSource = editoriales;
        }
    }
}