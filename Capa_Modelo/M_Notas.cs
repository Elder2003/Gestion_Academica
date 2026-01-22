using System;
using System.Data;
using System.Data.SqlClient;

namespace Gestion_Academica.Capa_Modelo
{
    public class M_Notas
    {
        Conexion conexion = new Conexion();
        public DataTable ListarCursosDocente(int idDocente)
        {
            DataTable tabla = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("ListarCursosDocente", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdDocente", idDocente);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(tabla);
            }
            return tabla;
        }
        public DataTable ListarNotasCurso(int idAsignacion, int trimestre)
        {
            DataTable tabla = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("ListarNotasCurso", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdAsignacion", idAsignacion);
                cmd.Parameters.AddWithValue("@Trimestre", trimestre);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(tabla);
            }
            return tabla;
        }

        public void GuardarNota(int idInscripcion, int trimestre, decimal ser, decimal saber, decimal hacer, decimal decidir)
        {
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("GuardarNota", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IdInscripcion", idInscripcion);
                cmd.Parameters.AddWithValue("@Trimestre", trimestre);
                cmd.Parameters.AddWithValue("@Ser", ser);
                cmd.Parameters.AddWithValue("@Saber", saber);
                cmd.Parameters.AddWithValue("@Hacer", hacer);
                cmd.Parameters.AddWithValue("@Decidir", decidir);

                cmd.ExecuteNonQuery();
            }
        }
    }
}