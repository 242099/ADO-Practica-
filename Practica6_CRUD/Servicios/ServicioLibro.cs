using MySql.Data.MySqlClient;
using Practica6_CRUD.Modelos;
using System.Configuration;
using System.Windows;

namespace Practica6_CRUD.Servicios
{
    public class ServicioLibro
    {
        private string cadCxn;
        private MySqlConnection conexion;

        public ServicioLibro()
        {
            cadCxn = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            conexion = new MySqlConnection(cadCxn);
        }

        private bool AbrirConn()
        {
            try { conexion.Open(); return true; }
            catch (MySqlException e) { MessageBox.Show(e.Message); return false; }
        }

        private bool CerrarConn()
        {
            try { conexion.Close(); return true; }
            catch (MySqlException e) { return false; }
        }

        public bool Insertar(Libro libro)
        {
            try
            {
                if (this.AbrirConn())
                {
                    string query = "INSERT INTO libro (isbn, titulo, id_autor, id_genero, id_editorial, edicion, año_edicion) VALUES (?isbn, ?tit, ?idA, ?idG, ?idE, ?edi, ?anio)";
                    MySqlCommand cmd = new MySqlCommand(query, conexion);
                    cmd.Parameters.AddWithValue("?isbn", libro.isbn);
                    cmd.Parameters.AddWithValue("?tit", libro.titulo);
                    cmd.Parameters.AddWithValue("?idA", libro.idAutor);
                    cmd.Parameters.AddWithValue("?idG", libro.idGenero);
                    cmd.Parameters.AddWithValue("?idE", libro.idEd);
                    cmd.Parameters.AddWithValue("?edi", libro.edicion);
                    cmd.Parameters.AddWithValue("?anio", libro.añoEd);

                    cmd.ExecuteNonQuery();
                    this.CerrarConn();
                    return true;
                }
                return false;
            }
            catch (MySqlException e)
            {
                MessageBox.Show(e.Message);
                return false;
            }
        }

        public List<VistaLibro> Libros()
        {
            string query = "SELECT isbn, titulo, CONCAT(autor.nombre, ' ', autor.apellido1, ' ', autor.apellido2) AS nombreC, " +
                           "genero.nombre_genero, editorial.nombre_editorial, edicion, año_edicion FROM libro " +
                           "JOIN autor ON id_autor = autor.idautor " +
                           "JOIN genero ON id_genero = genero.idgenero " +
                           "JOIN editorial ON id_editorial = editorial.ideditorial;";

            List<VistaLibro> libros = new List<VistaLibro>();
            if (this.AbrirConn())
            {
                MySqlCommand cmd = new MySqlCommand(query, conexion);
                try
                {
                    MySqlDataReader dataReader = cmd.ExecuteReader();
                    while (dataReader.Read())
                    {
                        VistaLibro libro = new VistaLibro();
                        libro.isbn = Convert.ToString(dataReader.GetString("isbn"));
                        libro.titulo = Convert.ToString(dataReader.GetString("titulo"));
                        libro.autor = Convert.ToString(dataReader.GetString("nombreC"));
                        libro.editorial = Convert.ToString(dataReader.GetString("nombre_editorial"));
                        libro.edicion = Convert.ToInt32(dataReader.GetInt32("edicion"));
                        libro.añoEd = Convert.ToInt32(dataReader.GetInt32("año_edicion"));
                        libro.genero = Convert.ToString(dataReader.GetString("nombre_genero"));
                        libros.Add(libro);
                    }
                    dataReader.Close();
                }
                catch (MySqlException ex) { MessageBox.Show(ex.Message); }
                finally { this.CerrarConn(); }
            }
            return libros;
        }


        public List<Libro> Buscar(string criterio)
        {
            string query = "SELECT * FROM libro WHERE titulo LIKE ?criterio";
            List<Libro> lista = new List<Libro>();

            if (this.AbrirConn())
            {
                MySqlCommand cmd = new MySqlCommand(query, conexion);
                // El % permite buscar cualquier título que contenga la palabra escrita
                cmd.Parameters.AddWithValue("?criterio", "%" + criterio + "%");

                try
                {
                    MySqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        Libro lib = new Libro();
                        lib.isbn = dr.GetString("isbn");
                        lib.titulo = dr.GetString("titulo");
                        lib.edicion = dr.GetInt32("edicion");


                        lib.añoEd = dr.GetInt32("año_edicion");
                        lib.idAutor = dr.GetInt32("id_autor");
                        lib.idGenero = dr.GetInt32("id_genero");
                        lib.idEd = dr.GetInt32("id_editorial");

                        lista.Add(lib);
                    }
                    dr.Close();
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Error al buscar: " + ex.Message);
                }
                finally
                {
                    this.CerrarConn();
                }
            }
            return lista;
        }
    }
}