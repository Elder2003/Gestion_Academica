using System;
using System.Data;
using System.Data.SqlClient;

namespace Gestion_Academica.Capa_Modelo
{
    public class M_Academico
    {
        private Conexion conexion = new Conexion();
        public DataTable ListarMaterias()
        {
            DataTable tabla = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter("ListarMaterias", con);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                da.Fill(tabla);
            }
            return tabla;
        }

        public void RegistrarMateria(string nombre, string codigo)
        {
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("RegistrarMateria", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Nombre", nombre);
                cmd.Parameters.AddWithValue("@Codigo", codigo);
                cmd.ExecuteNonQuery();
            }
        }

        public void EliminarMateria(int id)
        {
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("EliminarMateria", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdMateria", id);
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable ListarGestiones()
        {
            DataTable tabla = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter("ListarGestiones", con);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                da.Fill(tabla);
            }
            return tabla;
        }

        public DataTable ListarNiveles()
        {
            DataTable tabla = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter("ListarNiveles", con);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                da.Fill(tabla);
            }
            return tabla;
        }

        public DataTable ListarCursos()
        {
            DataTable tabla = new DataTable();
            using (SqlConnection con = new Conexion().ObtenerConexion())
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter("ListarCursos", con);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                da.Fill(tabla);
            }
            return tabla;
        }

        public void RegistrarCurso(int idNivel, int grado, string paralelo, string turno)
        {
            using (SqlConnection con = new Conexion().ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("RegistrarCurso", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdNivel", idNivel);
                cmd.Parameters.AddWithValue("@Grado", grado);
                cmd.Parameters.AddWithValue("@Paralelo", paralelo);
                cmd.Parameters.AddWithValue("@Turno", turno);
                cmd.ExecuteNonQuery();
            }
        }

        public void EliminarCurso(int id)
        {
            using (SqlConnection con = new Conexion().ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("EliminarCurso", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdCurso", id);
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable ListarDocentesCombo()
        {
            DataTable tabla = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                string sql = "SELECT IdUsuario, CONCAT(Nombre, ' ', Apellido) as NombreCompleto FROM USUARIOS WHERE IdRol = (SELECT IdRol FROM ROLES WHERE NombreRol LIKE 'Docente%') AND Estado = 1";
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                da.Fill(tabla);
            }
            return tabla;
        }

        public DataTable ListarAsignaciones()
        {
            DataTable tabla = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter("ListarAsignaciones", con);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                da.Fill(tabla);
            }
            return tabla;
        }

        public void RegistrarAsignacion(int idCurso, int idMateria, int idDocente, string codigo)
        {
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("RegistrarAsignacion", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdCurso", idCurso);
                cmd.Parameters.AddWithValue("@IdMateria", idMateria);
                cmd.Parameters.AddWithValue("@IdDocente", idDocente);
                cmd.Parameters.AddWithValue("@CodigoAcceso", codigo);
                cmd.ExecuteNonQuery();
            }
        }

        public void EliminarAsignacion(int id)
        {
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("EliminarAsignacion", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdAsignacion", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}