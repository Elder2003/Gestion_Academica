using System;
using System.Drawing;
using System.Windows.Forms;
using Gestion_Academica.Capa_Modelo;
// using Gestion_Academica.Capa_Vista; // No es necesario si estamos en el mismo namespace

namespace Gestion_Academica.Capa_Vista
{
    public partial class MenuPrincipal : Form
    {
        M_Usuario usuarioActual;

        public MenuPrincipal()
        {
            InitializeComponent();
            if (Login.UsuarioSesion == null)
            {
                this.Close();
                return;
            }

            usuarioActual = Login.UsuarioSesion;
            this.Text = $"Usuario: {usuarioActual.Nombre} ({usuarioActual.Rol})";

            ConfigurarPermisos();
        }

        private void ConfigurarPermisos()
        {
            btnUsuarios.Visible = false;
            btnAcademico.Visible = false;
            btnMisClases.Visible = false;
            btnAulaVirtual.Visible = false;
            btnBoletin.Visible = false;

            string rol = usuarioActual.Rol.Trim().ToUpper();

            if (rol == "ADMINISTRADOR" || rol == "ADMIN")
            {
                btnUsuarios.Visible = true;
                btnAcademico.Visible = true;
            }
            else if (rol == "DOCENTE")
            {
                btnMisClases.Visible = true;
                btnAulaVirtual.Visible = true;
            }
            else if (rol == "ESTUDIANTE" || rol == "ALUMNO")
            {
                btnBoletin.Visible = true;
                btnAulaVirtual.Visible = true; 
            }
        }
        private Form formularioActivo = null;

        private void AbrirFormularioHijo(Form formularioHijo)
        {
            if (formularioActivo != null)
                formularioActivo.Close();

            formularioActivo = formularioHijo;
            formularioHijo.TopLevel = false;
            formularioHijo.FormBorderStyle = FormBorderStyle.None;
            formularioHijo.Dock = DockStyle.Fill;

            panelContenedor.Controls.Add(formularioHijo);
            panelContenedor.Tag = formularioHijo;

            formularioHijo.BringToFront();
            formularioHijo.Show();
        }
        private void btnUsuarios_Click_1(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new Usuarios());
        }

        private void btnAcademico_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new Academico());
        }

        private void btnMisClases_Click(object sender, EventArgs e)
        {
            if (usuarioActual.Rol.ToUpper().Contains("DOCENTE"))
            {
                AbrirFormularioHijo(new Notas());
            }
            else
            {
                MessageBox.Show("Acceso solo para Docentes.");
            }
        }

        private void btnAulaVirtual_Click(object sender, EventArgs e)
        {

            if (usuarioActual.Rol.ToUpper().Contains("DOCENTE"))
            {
                AbrirFormularioHijo(new GestionActividades());
            }
            else
            {
                AbrirFormularioHijo(new Estudiante());
            }
        }
        private void btnSalir_Click_1(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Desea cerrar sesión?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
                PagInicio inicio = new PagInicio();
                inicio.Show();
            }
        }
        private void panelContenedor_Paint(object sender, PaintEventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }

        private void btnBoletin_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new Boletin());
        }
    }
}