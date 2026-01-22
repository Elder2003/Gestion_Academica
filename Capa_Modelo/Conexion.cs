using System.Data.SqlClient;

namespace Gestion_Academica.Capa_Modelo
{
    public class Conexion
    {

        private static string cadena = "Server=LAPTOP-94QEVI2I\\SQLEXPRESS; Database=BD_SistemaAcademico; Integrated Security=True; TrustServerCertificate=True;";

        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadena);
        }
    }
}