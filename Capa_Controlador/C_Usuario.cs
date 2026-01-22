using Gestion_Academica.Capa_Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestion_Academica.Capa_Controlador
{
    public class C_Usuario
    {

        M_Usuario modelo = new M_Usuario();
        public M_Usuario Login(string ci, string clave)
        {
            if (string.IsNullOrEmpty(ci) || string.IsNullOrEmpty(clave))
            {
                return null; 
            }
            return modelo.ValidarAcceso(ci, clave);
        }
        public DataTable ListarUsuarios()
        {
            return modelo.Listar();
        }
        public void RegistrarUsuario(M_Usuario obj, out string mensaje)
        {
            mensaje = obj.Registrar();
        }

        public void EditarUsuario(M_Usuario obj, out string mensaje)
        {
            mensaje = obj.Editar();
        }
        public void ActivarUsuario(int id, out string mensaje)
        {
            M_Usuario objActivar = new M_Usuario();
            objActivar.IdUsuario = id;
            mensaje = objActivar.Activar();
        }
        public void EliminarUsuario(int id, out string mensaje)
        {
            M_Usuario objBorrar = new M_Usuario();
            objBorrar.IdUsuario = id;
            mensaje = objBorrar.Eliminar();
        }
    }
}