using System;
using System.Data;
using System.Data.SqlClient;

namespace Gestion_Academica.Capa_Modelo
{
    public class M_Actividades
    {
        Conexion conexion = new Conexion();

        public DataTable Listar(int idAsignacion, int trimestre)
        {
            DataTable tabla = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("ListarActividades", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdAsignacion", idAsignacion);
                cmd.Parameters.AddWithValue("@Trimestre", trimestre);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(tabla);
            }
            return tabla;
        }

        public void Crear(int idAsignacion, int trimestre, string titulo, string desc, string categoria, DateTime fecha)
        {
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("CrearActividad", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdAsignacion", idAsignacion);
                cmd.Parameters.AddWithValue("@Trimestre", trimestre);
                cmd.Parameters.AddWithValue("@Titulo", titulo);
                cmd.Parameters.AddWithValue("@Descripcion", desc);
                cmd.Parameters.AddWithValue("@Categoria", categoria);
                cmd.Parameters.AddWithValue("@FechaLimite", fecha);
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int idActividad)
        {
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("EliminarActividad", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdActividad", idActividad);
                cmd.ExecuteNonQuery();
            }
        }
        public DataTable ListarEntregas(int idActividad)
        {
            DataTable tabla = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("ListarEntregasPorActividad", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdActividad", idActividad);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(tabla);
            }
            return tabla;
        }
        public void Calificar(int idEntrega, decimal nota, string comentario)
        {
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("CalificarEntrega", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdEntrega", idEntrega);
                cmd.Parameters.AddWithValue("@Nota", nota);
                cmd.Parameters.AddWithValue("@Comentario", comentario);
                cmd.ExecuteNonQuery();
            }
        }
    }
}