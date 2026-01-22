using System;
using System.Data;
using Gestion_Academica.Capa_Modelo;

namespace Gestion_Academica.Capa_Controlador
{
    public class C_Actividades
    {
        M_Actividades modelo = new M_Actividades();

        public DataTable ListarActividades(int idAsignacion, int trimestre)
        {
            return modelo.Listar(idAsignacion, trimestre);
        }

        public void CrearActividad(int idAsignacion, int trimestre, string titulo, string desc, string categoria, DateTime fecha)
        {
            modelo.Crear(idAsignacion, trimestre, titulo, desc, categoria, fecha);
        }

        public void EliminarActividad(int idActividad)
        {
            modelo.Eliminar(idActividad);
        }
        public DataTable ListarEntregas(int idActividad)
        {
            return modelo.ListarEntregas(idActividad);
        }

        public void CalificarEntrega(int idEntrega, decimal nota, string comentario)
        {
            modelo.Calificar(idEntrega, nota, comentario);
        }
    }
}