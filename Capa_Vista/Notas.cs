using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Gestion_Academica.Capa_Controlador;
using Gestion_Academica.Capa_Modelo;

namespace Gestion_Academica.Capa_Vista
{
    public partial class Notas : Form
    {
        C_Notas controlador = new C_Notas();
        public Notas()
        {
            InitializeComponent();
            cboTrimestre.Items.Add("1");
            cboTrimestre.Items.Add("2");
            cboTrimestre.Items.Add("3");
            cboTrimestre.SelectedIndex = 0;

            CargarMisCursos(); 
        }
        private void Notas_Load(object sender, EventArgs e)
        {
        }
        private void CargarMisCursos()
        {
            int idDocente = Login.UsuarioSesion.IdUsuario;
            DataTable dt = controlador.ObtenerCursosDocente(idDocente);

            if (dt != null && dt.Rows.Count > 0)
            {
                cboCurso.DataSource = dt;
                cboCurso.DisplayMember = "NombreClase";
                cboCurso.ValueMember = "IdAsignacion";
                cboCurso.SelectedIndex = 0;
            }
            else
            {
                MessageBox.Show("No tienes cursos asignados todavía.");
            }
        }


        private void ConfigurarColumnas()
        {
            if (dgvNotas.Columns["IdInscripcion"] != null) dgvNotas.Columns["IdInscripcion"].Visible = false;
            if (dgvNotas.Columns["IdNota"] != null) dgvNotas.Columns["IdNota"].Visible = false;
            dgvNotas.Columns["NombreEstudiante"].ReadOnly = true;
            dgvNotas.Columns["CI"].ReadOnly = true;
            dgvNotas.Columns["NotaFinal"].ReadOnly = true; 
            dgvNotas.Columns["NombreEstudiante"].Width = 250;
            dgvNotas.BackgroundColor = Color.White;
            dgvNotas.EnableHeadersVisualStyles = false;
            dgvNotas.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(10, 25, 60);
            dgvNotas.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        }

        private void btnCargar_Click_1(object sender, EventArgs e)
        {
            if (cboCurso.SelectedValue != null)
            {
                int idAsignacion = Convert.ToInt32(cboCurso.SelectedValue);
                int trimestre = Convert.ToInt32(cboTrimestre.Text);

                DataTable dt = controlador.ObtenerNotas(idAsignacion, trimestre);
                dgvNotas.DataSource = dt;

                ConfigurarColumnas();
            }
        }

        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            try
            {
                int trimestre = Convert.ToInt32(cboTrimestre.Text);
                int cont = 0;
                foreach (DataGridViewRow row in dgvNotas.Rows)
                {
                    if (row.Cells["IdInscripcion"].Value != null)
                    {
                        int idInscripcion = Convert.ToInt32(row.Cells["IdInscripcion"].Value);
                        decimal ser = Convert.ToDecimal(row.Cells["Ser"].Value ?? 0);
                        decimal saber = Convert.ToDecimal(row.Cells["Saber"].Value ?? 0);
                        decimal hacer = Convert.ToDecimal(row.Cells["Hacer"].Value ?? 0);
                        decimal decidir = Convert.ToDecimal(row.Cells["Decidir"].Value ?? 0);
                        controlador.GuardarNota(idInscripcion, trimestre, ser, saber, hacer, decidir);
                        cont++;
                    }
                }

                MessageBox.Show($"Se guardaron las notas de {cont} estudiantes correctamente.");
                btnCargar_Click_1(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message + "\nVerifica que solo escribiste números.");
            }
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            Reportes repo = new Reportes();
            repo.ExportarAExcel(dgvNotas);
        }
    }
}