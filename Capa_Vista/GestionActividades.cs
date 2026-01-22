using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Gestion_Academica.Capa_Controlador;
using Gestion_Academica.Capa_Modelo;

namespace Gestion_Academica.Capa_Vista
{
    public partial class GestionActividades : Form
    {
        C_Actividades controladorActividades = new C_Actividades();
        C_Notas controladorNotas = new C_Notas();
        public GestionActividades()
        {
            InitializeComponent();
            cboTrimestre.Items.Clear();
            cboTrimestre.Items.Add("1");
            cboTrimestre.Items.Add("2");
            cboTrimestre.Items.Add("3");
            cboTrimestre.SelectedIndex = 0;

            CargarMisCursos();
            EstilizarTabla();
        }

        private void CargarMisCursos()
        {
            int idDocente = Login.UsuarioSesion.IdUsuario;
            DataTable dt = controladorNotas.ObtenerCursosDocente(idDocente);

            if (dt != null && dt.Rows.Count > 0)
            {
                cboCursos.DataSource = dt;
                cboCursos.DisplayMember = "NombreClase";
                cboCursos.ValueMember = "IdAsignacion";
            }
        }

        private void btnVerTareas_Click(object sender, EventArgs e)
        {
            if (cboCursos.SelectedValue != null)
            {
                int idAsignacion = Convert.ToInt32(cboCursos.SelectedValue);
                int trimestre = Convert.ToInt32(cboTrimestre.Text);

                dgvActividades.DataSource = controladorActividades.ListarActividades(idAsignacion, trimestre);
                if (dgvActividades.Columns["IdActividad"] != null) dgvActividades.Columns["IdActividad"].Visible = false;
                if (dgvActividades.Columns["Estado"] != null) dgvActividades.Columns["Estado"].Visible = false;
            }
        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            if (txtTitulo.Text == "" || cboCursos.SelectedValue == null)
            {
                MessageBox.Show("Ingresa al menos un título y selecciona un curso.");
                return;
            }

            try
            {
                int idAsignacion = Convert.ToInt32(cboCursos.SelectedValue);
                int trimestre = Convert.ToInt32(cboTrimestre.Text);
                string categoria = "HACER"; 
                if (rbSaber.Checked) categoria = "SABER";

                controladorActividades.CrearActividad(
                    idAsignacion,
                    trimestre,
                    txtTitulo.Text,
                    txtDescripcion.Text,
                    categoria,
                    dtpFechaEntrega.Value
                );

                MessageBox.Show("Actividad creada correctamente.");
                txtTitulo.Text = "";
                txtDescripcion.Text = "";
                btnVerTareas_Click(sender, e); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvActividades.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("¿Eliminar actividad?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(dgvActividades.SelectedRows[0].Cells["IdActividad"].Value);
                    controladorActividades.EliminarActividad(id);
                    btnVerTareas_Click(sender, e);
                }
            }
        }
        private void EstilizarTabla()
        {
            dgvActividades.BackgroundColor = Color.White;
            dgvActividades.BorderStyle = BorderStyle.None;
            dgvActividades.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(10, 25, 60);
            dgvActividades.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvActividades.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvActividades.EnableHeadersVisualStyles = false;
            dgvActividades.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvActividades.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvActividades.RowHeadersVisible = false;
        }

        private void btnCalificar_Click(object sender, EventArgs e)
        {
            if (dgvActividades.SelectedRows.Count > 0)
            {
                int idActividad = Convert.ToInt32(dgvActividades.SelectedRows[0].Cells["IdActividad"].Value);
                string titulo = dgvActividades.SelectedRows[0].Cells["Titulo"].Value.ToString();
                Calificar frm = new Calificar(idActividad, titulo);
                frm.StartPosition = FormStartPosition.CenterParent;
                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Selecciona una actividad de la lista para revisar.");
            }
        }
    }
}
