using System.Data;
using Gestion_Academica.Capa_Modelo;

namespace Gestion_Academica.Capa_Controlador
{
    public class C_Academico
    {
        M_Academico modelo = new M_Academico();

        public DataTable ListarMaterias() { return modelo.ListarMaterias(); }
        public DataTable ListarCursos() { return modelo.ListarCursos(); }
        public DataTable ListarDocentesCombo() { return modelo.ListarDocentesCombo(); }
        public DataTable ListarAsignaciones() { return modelo.ListarAsignaciones(); }
        public void RegistrarAsignacion(int idCurso, int idMateria, int idDocente, string codigo)
        {
            modelo.RegistrarAsignacion(idCurso, idMateria, idDocente, codigo);
        }
        public void EliminarAsignacion(int id) { modelo.EliminarAsignacion(id); }
        public DataTable ListarGestiones() { return modelo.ListarGestiones(); }
        public DataTable ListarNiveles() { return modelo.ListarNiveles(); }
        public void EliminarCurso(int id) { modelo.EliminarCurso(id); }
        public void RegistrarMateria(string nombre, string codigo) { modelo.RegistrarMateria(nombre, codigo); }
        public void EliminarMateria(int id) { modelo.EliminarMateria(id); }
        public void RegistrarCurso(int idNivel, int grado, string paralelo, string turno)
        {
            modelo.RegistrarCurso(idNivel, grado, paralelo, turno);
        }
    }
}