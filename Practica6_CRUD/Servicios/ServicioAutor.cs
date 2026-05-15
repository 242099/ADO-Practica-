using MySql.Data.MySqlClient;
using Practica6_CRUD.Modelos;
using System.Configuration;
using System.Windows;

namespace Practica6_CRUD.Servicios
{
    public class ServicioAutor
    {
        private string cadCxn;
        private MySqlConnection conexion;

        public ServicioAutor()
        {
            cadCxn = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            conexion = new MySqlConnection(cadCxn);
        }

        private bool AbrirConn() { try { conexion.Open(); return true; } catch (MySqlException e) { MessageBox.Show(e.Message); return false; } }
        private bool CerrarConn() { try { conexion.Close(); return true; } catch (MySqlException e) { MessageBox.Show(e.Message); return false; } }

        public bool Insertar(Autor a)
        {
            try
            {
                if (this.AbrirConn())
                {
                    string q = "INSERT INTO autor (nombre, apellido1, apellido2, nacionalidad) VALUES (?n, ?a1, ?a2, ?nac)";
                    MySqlCommand cmd = new MySqlCommand(q, conexion);
                    cmd.Parameters.AddWithValue("?n", a.nombreAutor);
                    cmd.Parameters.AddWithValue("?a1", a.apellido1);
                    cmd.Parameters.AddWithValue("?a2", a.apellido2);
                    cmd.Parameters.AddWithValue("?nac", a.nacionalidad);
                    cmd.ExecuteNonQuery();
                    this.CerrarConn();
                    return true;
                }
                return false;
            }
            catch (MySqlException e) { MessageBox.Show(e.Message); return false; }
        }

        public List<Autor> Autores()
        {
            List<Autor> lista = new List<Autor>();
            if (this.AbrirConn())
            {
                string q = "SELECT * FROM autor";
                MySqlCommand cmd = new MySqlCommand(q, conexion);
                MySqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lista.Add(new Autor
                    {
                        idAutor = dr.GetInt32("idautor"),
                        nombreAutor = dr.GetString("nombre"),
                        apellido1 = dr.GetString("apellido1"),
                        apellido2 = dr.GetString("apellido2"),
                        nacionalidad = dr.GetString("nacionalidad")
                    });
                }
                this.CerrarConn();
            }
            return lista;
        }

        public List<Autor> Buscar(string c)
        {
            List<Autor> lista = new List<Autor>();
            if (this.AbrirConn())
            {
                string q = "SELECT * FROM autor WHERE nombre LIKE ?c OR apellido1 LIKE ?c";
                MySqlCommand cmd = new MySqlCommand(q, conexion);
                cmd.Parameters.AddWithValue("?c", "%" + c + "%");
                MySqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lista.Add(new Autor
                    {
                        idAutor = dr.GetInt32("idautor"),
                        nombreAutor = dr.GetString("nombre"),
                        apellido1 = dr.GetString("apellido1"),
                        apellido2 = dr.GetString("apellido2"),
                        nacionalidad = dr.GetString("nacionalidad")
                    });
                }
                this.CerrarConn();
            }
            return lista;
        }
    }
}