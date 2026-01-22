using System;
using System.Drawing;
using System.Windows.Forms;
using Gestion_Academica.Capa_Controlador;
using Gestion_Academica.Capa_Modelo;

namespace Gestion_Academica.Capa_Vista
{
    public partial class Boletin : Form
    {
        C_Estudiante controlador = new C_Estudiante();
        public Boletin()
        {
            InitializeComponent();
            cboTrimestre.Items.Add("1");
            cboTrimestre.Items.Add("2");
            cboTrimestre.Items.Add("3");
            cboTrimestre.SelectedIndex = 0;

            EstilizarTabla();
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            if (Login.UsuarioSesion == null) return;

            int idEstudiante = Login.UsuarioSesion.IdUsuario;
            int trimestre = Convert.ToInt32(cboTrimestre.Text);

            dgvBoletin.DataSource = controlador.VerBoletin(idEstudiante, trimestre);

            PintarReprobados();
        }

        private void EstilizarTabla()
        {
            dgvBoletin.BackgroundColor = Color.White;
            dgvBoletin.BorderStyle = BorderStyle.None;
            dgvBoletin.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(10, 25, 60);
            dgvBoletin.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvBoletin.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvBoletin.EnableHeadersVisualStyles = false;
            dgvBoletin.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBoletin.RowHeadersVisible = false;
            dgvBoletin.AllowUserToAddRows = false;
            dgvBoletin.ReadOnly = true;
        }

        private void PintarReprobados()
        {
            foreach (DataGridViewRow row in dgvBoletin.Rows)
            {
                if (dgvBoletin.Columns.Contains("Nota Final") && row.Cells["Nota Final"].Value != null)
                {
                    decimal nota = Convert.ToDecimal(row.Cells["Nota Final"].Value);
                    if (nota < 51)
                    {
                        row.Cells["Nota Final"].Style.ForeColor = Color.Red;
                        row.Cells["Nota Final"].Style.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    }
                    else
                    {
                        row.Cells["Nota Final"].Style.ForeColor = Color.Green;
                        row.Cells["Nota Final"].Style.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    }
                }
            }
        }

        private void btnDescargar_Click(object sender, EventArgs e)
        {
            Reportes repo = new Reportes();
            repo.ExportarAExcel(dgvBoletin);
        }
    }
}
