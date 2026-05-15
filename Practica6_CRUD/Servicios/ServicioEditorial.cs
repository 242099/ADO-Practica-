using MySql.Data.MySqlClient;
using Practica6_CRUD.Modelos;
using System.Configuration;
using System.Windows;



namespace Practica6_CRUD.Servicios
{
    public class ServicioEditorial
    {
        private string cadCxn;
        private MySqlConnection conexion;

        public ServicioEditorial()
        {
            cadCxn = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            conexion = new MySqlConnection(cadCxn);
        }

        private bool AbrirConn()
        {
            try
            {
                CerrarConn();
                conexion.Open();
                return true;
            }
            catch (MySqlException e)
            {
                switch (e.Number)
                {
                    case 0:
                        MessageBox.Show("No se pudo conectar al servidor. Contacte a su administrador.");
                        break;
                    case 1045:
                        MessageBox.Show("Datos de usuario incorrectos, intente de nuevo");
                        break;
                }
                return false;
            }
        }

        private bool CerrarConn()
        {
            try
            {
                conexion.Close();
                return true;
            }
            catch (MySqlException e)
            {
                MessageBox.Show(e.Message);
                return false;
            }
        }

        public bool Insertar(string edit)
        {
            try
            {
                if (this.AbrirConn())
                {
                    MySqlCommand cmd = new MySqlCommand("INSERT INTO editorial (nombre_editorial) VALUES (?nom)", conexion);
                    cmd.Parameters.AddWithValue("?nom", edit);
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

        public bool Actualizar(Editorial edit)
        {
            try
            {
                if (this.AbrirConn())
                {
                    MySqlCommand cmd = new MySqlCommand("UPDATE editorial SET nombre_editorial = ?nom WHERE ideditorial = ?id", conexion);
                    cmd.Parameters.AddWithValue("?nom", edit.nombreEditorial);
                    cmd.Parameters.AddWithValue("?id", edit.idEditorial);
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

        public bool Borrar(int id_edit)
        {
            try
            {
                if (this.AbrirConn())
                {
                    MySqlCommand cmd = new MySqlCommand("DELETE FROM editorial WHERE ideditorial = ?id", conexion);
                    cmd.Parameters.AddWithValue("?id", id_edit);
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

        public List<Editorial> Editoriales()
        {
            string query = "SELECT * FROM editorial";
            List<Editorial> editoriales = new List<Editorial>();
            if (this.AbrirConn())
            {
                MySqlCommand cmd = new MySqlCommand(query, conexion);
                try
                {
                    MySqlDataReader dataReader = cmd.ExecuteReader();
                    while (dataReader.Read())
                    {
                        Editorial editorial = new Editorial();
                        editorial.idEditorial = Convert.ToInt32(dataReader.GetInt32("ideditorial"));
                        editorial.nombreEditorial = Convert.ToString(dataReader.GetString("nombre_editorial"));
                        editoriales.Add(editorial);
                    }
                    dataReader.Close();
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show(ex.Message);
                    return null;
                }
                finally
                {
                    this.CerrarConn();
                }
            }
            return editoriales;
        }

        public Editorial Buscar(string nombre)
        {
            string query = "SELECT * FROM editorial WHERE nombre_editorial = ?nom";
            Editorial editorial = null;
            if (this.AbrirConn())
            {
                MySqlCommand cmd = new MySqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("?nom", nombre);
                try
                {
                    MySqlDataReader dataReader = cmd.ExecuteReader();
                    if (dataReader.Read())
                    {
                        editorial = new Editorial();
                        editorial.idEditorial = Convert.ToInt32(dataReader.GetInt32("ideditorial"));
                        editorial.nombreEditorial = Convert.ToString(dataReader.GetString("nombre_editorial"));
                    }
                    dataReader.Close();
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show(ex.Message);
                    return null;
                }
                finally
                {
                    this.CerrarConn();
                }
            }
            return editorial;
        }
    }
}