using System.Data;
using Gestion_Academica.Capa_Modelo;

namespace Gestion_Academica.Capa_Controlador
{
    public class C_Estudiante
    {
        M_Estudiante modelo = new M_Estudiante();

        public string InscribirseClase(int idEstudiante, string codigo)
        {
            return modelo.Inscribirse(idEstudiante, codigo);
        }

        public DataTable VerMisClases(int idEstudiante)
        {
            return modelo.ListarMisClases(idEstudiante);
        }

        public DataTable VerTareasMateria(int idAsignacion, int idEstudiante)
        {
            return modelo.VerTareasMateria(idAsignacion, idEstudiante);
        }

        public void SubirTarea(int idActividad, int idEstudiante, string ruta)
        {
            modelo.SubirTarea(idActividad, idEstudiante, ruta);
        }
        public DataTable VerBoletin(int idEstudiante, int trimestre)
        {
            return modelo.ObtenerBoletin(idEstudiante, trimestre);
        }
    }
}