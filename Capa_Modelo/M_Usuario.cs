using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Gestion_Academica.Capa_Modelo
{
    public class M_Usuario
    {
        public int IdUsuario { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Rol { get; set; }
        public int IdRol { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string CI { get; set; }
        public string Clave { get; set; }

        Conexion conexion = new Conexion();
        public M_Usuario ValidarAcceso(string ci, string clave)
        {
            M_Usuario usuarioEncontrado = null;

            using (SqlConnection con = conexion.ObtenerConexion())
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("ValidarUsuario", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@CI", ci);
                    cmd.Parameters.AddWithValue("@Clave", clave);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            usuarioEncontrado = new M_Usuario();
                            usuarioEncontrado.IdUsuario = Convert.ToInt32(dr["IdUsuario"]);
                            usuarioEncontrado.Nombre = dr["Nombre"].ToString();
                            usuarioEncontrado.Apellido = dr["Apellido"].ToString();
                            usuarioEncontrado.Rol = dr["NombreRol"].ToString();
                            usuarioEncontrado.IdRol = Convert.ToInt32(dr["IdRol"]);
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error en Login: " + ex.Message);
                    usuarioEncontrado = null;
                }
            }
            return usuarioEncontrado;
        }

        public DataTable Listar()
        {
            DataTable tabla = new DataTable();
            using (SqlConnection con = new Conexion().ObtenerConexion()) 
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("ListarUsuarios", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(tabla);
                }
                catch (Exception)
                {
                    tabla = null;
                }
            }
            return tabla;
        }

        public string Registrar()
        {
            string mensaje = "";
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("RegistrarUsuario", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@IdRol", this.IdRol);
                    cmd.Parameters.AddWithValue("@Nombre", this.Nombre);
                    cmd.Parameters.AddWithValue("@Apellido", this.Apellido);
                    cmd.Parameters.AddWithValue("@CI", this.CI);
                    cmd.Parameters.AddWithValue("@FechaNacimiento", this.FechaNacimiento);
                    cmd.Parameters.AddWithValue("@Clave", this.Clave);

                    int filasAfectadas = cmd.ExecuteNonQuery();

                    if (filasAfectadas == 0)
                    {
                        MessageBox.Show("SQL ejecutó el comando pero respondió 0 filas afectadas.");
                    }
                }
                catch (Exception ex)
                {
                    mensaje = ex.Message;
                    MessageBox.Show("ERROR SQL CRÍTICO: " + ex.Message);
                }
            }
            return mensaje;
        }

        public string Editar()
        {
            string mensaje = "";
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("EditarUsuario", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@IdUsuario", this.IdUsuario);
                    cmd.Parameters.AddWithValue("@IdRol", this.IdRol);
                    cmd.Parameters.AddWithValue("@Nombre", this.Nombre);
                    cmd.Parameters.AddWithValue("@Apellido", this.Apellido);
                    cmd.Parameters.AddWithValue("@CI", this.CI);
                    cmd.Parameters.AddWithValue("@FechaNacimiento", this.FechaNacimiento);
              
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    mensaje = ex.Message;
                }
            }
            return mensaje;
        }

        public string Eliminar()
        {
            string mensaje = "";
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("EliminarUsuario", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@IdUsuario", this.IdUsuario);

                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    mensaje = ex.Message;
                }
            }
            return mensaje;
        }

        public string Activar()
        {
            string mensaje = "";
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("ActivarUsuario", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdUsuario", this.IdUsuario);
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    mensaje = ex.Message;
                }
            }
            return mensaje;
        }
    }
}