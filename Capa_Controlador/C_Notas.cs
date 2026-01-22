using System.Data;
using Gestion_Academica.Capa_Modelo;

namespace Gestion_Academica.Capa_Controlador
{
    public class C_Notas
    {
        M_Notas modelo = new M_Notas();

        public DataTable ObtenerCursosDocente(int idDocente)
        {
            return modelo.ListarCursosDocente(idDocente);
        }

        public DataTable ObtenerNotas(int idAsignacion, int trimestre)
        {
            return modelo.ListarNotasCurso(idAsignacion, trimestre);
        }

        public void GuardarNota(int idInscripcion, int trimestre, decimal ser, decimal saber, decimal hacer, decimal decidir)
        {
            modelo.GuardarNota(idInscripcion, trimestre, ser, saber, hacer, decidir);
        }
    }
}