using System;
using System.Data;
using System.Data.SqlClient;

namespace Gestion_Academica.Capa_Modelo
{
    public class M_Estudiante
    {
        Conexion conexion = new Conexion();

        public string Inscribirse(int idEstudiante, string codigo)
        {
            string respuesta = "";
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("InscribirAlumno", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdEstudiante", idEstudiante);
                    cmd.Parameters.AddWithValue("@Codigo", codigo);
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            respuesta = dr["Mensaje"].ToString();
                        }
                    }
                }
                catch (Exception ex) { respuesta = "Error: " + ex.Message; }
            }
            return respuesta;
        }

        public DataTable ListarMisClases(int idEstudiante)
        {
            DataTable tabla = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("ListarMisClases", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdEstudiante", idEstudiante);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(tabla);
                }
                catch (Exception) { tabla = null; }
            }
            return tabla;
        }
        public DataTable VerTareasMateria(int idAsignacion, int idEstudiante)
        {
            DataTable tabla = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("VerTareasEstudiante", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdAsignacion", idAsignacion);
                cmd.Parameters.AddWithValue("@IdEstudiante", idEstudiante);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(tabla);
            }
            return tabla;
        }
        public void SubirTarea(int idActividad, int idEstudiante, string ruta)
        {
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SubirTareaEstudiante", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdActividad", idActividad);
                cmd.Parameters.AddWithValue("@IdEstudiante", idEstudiante);
                cmd.Parameters.AddWithValue("@RutaArchivo", ruta);
                cmd.ExecuteNonQuery();
            }
        }
        public DataTable ObtenerBoletin(int idEstudiante, int trimestre)
        {
            DataTable tabla = new DataTable();
            using (SqlConnection con = new Conexion().ObtenerConexion()) 
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("VerBoletin", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdEstudiante", idEstudiante);
                    cmd.Parameters.AddWithValue("@Trimestre", trimestre);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(tabla);
                }
                catch (Exception) { tabla = null; }
            }
            return tabla;
        }
    }
}