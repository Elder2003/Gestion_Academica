using Gestion_Academica.Capa_Controlador;
using Gestion_Academica.Capa_Modelo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gestion_Academica.Capa_Vista
{
    public partial class Usuarios : Form
    {
        C_Usuario controlador = new C_Usuario();

        int idUsuarioSeleccionado = 0;
        public Usuarios()
        {
            InitializeComponent();
            MostrarUsuarios();
            EstilizarTabla();
            OcultarInformacion();
            LlenarComboRoles();
        }

        private void LlenarComboRoles()
        {
            cboRol.Items.Clear();
            cboRol.Items.Add("Administrador");
            cboRol.Items.Add("Docente");
            cboRol.Items.Add("Estudiante");
            cboRol.SelectedIndex = 0; 
        }
        private void OcultarInformacion()
        {
            if (dgvData.Columns["Clave"] != null) dgvData.Columns["Clave"].Visible = false;
            if (dgvData.Columns["IdUsuario"] != null) dgvData.Columns["IdUsuario"].Visible = false;
            if (dgvData.Columns["IdRol"] != null) dgvData.Columns["IdRol"].Visible = false;
            if (dgvData.Columns["Nombre"] != null) dgvData.Columns["Nombre"].DisplayIndex = 0;
            if (dgvData.Columns["Apellido"] != null) dgvData.Columns["Apellido"].DisplayIndex = 1;
        }
        private void MostrarUsuarios()
        {
            DataTable tabla = controlador.ListarUsuarios();
            if (dgvData != null && tabla != null)
            {
                dgvData.DataSource = tabla;
            }
        }
        private void label3_Click(object sender, EventArgs e) { }

        private void EstilizarTabla()
        {
            dgvData.BackgroundColor = Color.White;
            dgvData.BorderStyle = BorderStyle.None;
            dgvData.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvData.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            dgvData.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(10, 25, 60);
            dgvData.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvData.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvData.ColumnHeadersHeight = 35;
            dgvData.EnableHeadersVisualStyles = false;

            dgvData.DefaultCellStyle.SelectionBackColor = Color.FromArgb(192, 0, 0); 
            dgvData.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvData.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvData.RowHeadersVisible = false; 

            dgvData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }
        private void label8_Click(object sender, EventArgs e) { }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string mensaje = string.Empty;

            M_Usuario obj = new M_Usuario()
            {
                IdUsuario = idUsuarioSeleccionado,
                Nombre = txtNombre.Text.Trim(),
                Apellido = txtApellido.Text.Trim(),
                CI = txtCI.Text.Trim(),
                FechaNacimiento = txtFechaNac.Value,
                Clave = txtFechaNac.Value.ToString("ddMMyyyy"),
                IdRol = ObtenerIdRol(cboRol.Text)
            };

            if (idUsuarioSeleccionado == 0)
            {
                controlador.RegistrarUsuario(obj, out mensaje);
                if (mensaje == "") MessageBox.Show("Usuario registrado correctamente.");
                else MessageBox.Show("Error: " + mensaje);
            }
            else
            {
                controlador.EditarUsuario(obj, out mensaje);
                if (mensaje == "") MessageBox.Show("Usuario editado correctamente.");
                else MessageBox.Show("Error: " + mensaje);
            }
            MostrarUsuarios();
            Limpiar();
        }

        private void dgvData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex < 0) return;

            int indice = e.RowIndex;

            idUsuarioSeleccionado = Convert.ToInt32(dgvData.Rows[indice].Cells["IdUsuario"].Value);
            txtNombre.Text = dgvData.Rows[indice].Cells["Nombre"].Value.ToString();
            txtApellido.Text = dgvData.Rows[indice].Cells["Apellido"].Value.ToString();
            txtCI.Text = dgvData.Rows[indice].Cells["CI"].Value.ToString();
            cboRol.Text = dgvData.Rows[indice].Cells["NombreRol"].Value.ToString();

            try
            {
                txtFechaNac.Value = Convert.ToDateTime(dgvData.Rows[indice].Cells["FechaNacimiento"].Value);
            }
            catch { }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (idUsuarioSeleccionado != 0)
            {
                if (MessageBox.Show("¿Desea eliminar este usuario?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string mensaje = string.Empty;
                    controlador.EliminarUsuario(idUsuarioSeleccionado, out mensaje);

                    MostrarUsuarios();
                    Limpiar();
                    MessageBox.Show("Usuario eliminado.");
                }
            }
            else
            {
                MessageBox.Show("Seleccione un usuario de la lista primero.");
            }
        }

        private void btnLimpiar_Click_Click(object sender, EventArgs e)
        {
            Limpiar();
        }
        private void Limpiar()
        {
            txtNombre.Text = "";
            txtApellido.Text = "";
            txtCI.Text = "";
            txtFechaNac.Value = DateTime.Now;
            cboRol.SelectedIndex = 0;
            idUsuarioSeleccionado = 0; 
        }

        private int ObtenerIdRol(string textoRol)
        {
            if (textoRol == "Administrador") return 1;
            if (textoRol == "Docente") return 2;
            if (textoRol == "Estudiante") return 3;
            return 3;
        }

        private void btnActivar_Click(object sender, EventArgs e)
        {
            if (idUsuarioSeleccionado != 0)
            {
                if (MessageBox.Show("¿Desea reactivar este usuario?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string mensaje = string.Empty;
                    controlador.ActivarUsuario(idUsuarioSeleccionado, out mensaje);
                    MostrarUsuarios(); 
                    Limpiar();
                    MessageBox.Show("Usuario activado correctamente.");
                }
            }
            else
            {
                MessageBox.Show("Seleccione un usuario eliminado de la lista.");
            }
        }

        private void btnReporte_Click(object sender, EventArgs e)
        {
            Reportes repo = new Reportes();
            repo.ExportarAExcel(dgvData);
        }
    }
}