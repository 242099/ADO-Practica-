using MySql.Data.MySqlClient;
using Practica6_CRUD.Modelos;
using System.Configuration;
using System.Windows;

namespace Practica6_CRUD.Servicios
{
    public class ServicioGenero
    {
        private string cadCxn;
        private MySqlConnection conexion;

        public ServicioGenero()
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
                    default:
                        MessageBox.Show(e.Message);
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

        // ==========================================
        //   MÉTODOS CRUD (Crear y Leer)
        // ==========================================

        public bool Insertar(string nombre)
        {
            try
            {
                if (this.AbrirConn())
                {
                    string query = "INSERT INTO genero (nombre_genero) VALUES (?nombre)";
                    MySqlCommand cmd = new MySqlCommand(query, conexion);
                    cmd.Parameters.AddWithValue("?nombre", nombre);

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

        public List<Genero> Generos()
        {
            string query = "SELECT * FROM genero";
            List<Genero> generos = new List<Genero>();

            if (this.AbrirConn())
            {
                MySqlCommand cmd = new MySqlCommand(query, conexion);
                try
                {
                    MySqlDataReader dataReader = cmd.ExecuteReader();
                    while (dataReader.Read())
                    {
                        Genero gen = new Genero();
                        gen.idGenero = Convert.ToInt32(dataReader.GetInt32("idgenero"));
                        gen.nombreGenero = Convert.ToString(dataReader.GetString("nombre_genero"));

                        generos.Add(gen);
                    }
                    dataReader.Close();
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    this.CerrarConn();
                }
            }
            return generos;
        }

        public List<Genero> Buscar(string criterio)
        {
            string query = "SELECT * FROM genero WHERE nombre_genero LIKE ?criterio";
            List<Genero> lista = new List<Genero>();

            if (this.AbrirConn())
            {
                MySqlCommand cmd = new MySqlCommand(query, conexion);
                // El % permite buscar cualquier texto que contenga el criterio
                cmd.Parameters.AddWithValue("?criterio", "%" + criterio + "%");

                try
                {
                    MySqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        lista.Add(new Genero
                        {
                            idGenero = dr.GetInt32("idgenero"),
                            nombreGenero = dr.GetString("nombre_genero")
                        });
                    }
                    dr.Close();
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show(ex.Message);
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