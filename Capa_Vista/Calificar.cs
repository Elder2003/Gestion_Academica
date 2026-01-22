using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Gestion_Academica.Capa_Controlador;

namespace Gestion_Academica.Capa_Vista
{
    public partial class Calificar : Form
    {
        C_Actividades controlador = new C_Actividades();

        private int _idActividad;
        private int _idEntregaSeleccionada = 0;
        private string _rutaArchivoActual = "";
        public Calificar(int idActividad, string tituloTarea)
        {
            InitializeComponent();
            _idActividad = idActividad;
            this.Text = "Calificando: " + tituloTarea;

            CargarLista();
            EstilizarTabla();
        }

        private void CargarLista()
        {
            dgvEntregas.DataSource = controlador.ListarEntregas(_idActividad);

            string[] ocultar = { "IdEstudiante", "IdEntrega", "RutaArchivo", "Comentario" };
            foreach (string col in ocultar)
            {
                if (dgvEntregas.Columns[col] != null) dgvEntregas.Columns[col].Visible = false;
            }
        }

        private void dgvEntregas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            lblEstudiante.Text = dgvEntregas.Rows[e.RowIndex].Cells["NombreCompleto"].Value.ToString();

            _idEntregaSeleccionada = Convert.ToInt32(dgvEntregas.Rows[e.RowIndex].Cells["IdEntrega"].Value);
            _rutaArchivoActual = dgvEntregas.Rows[e.RowIndex].Cells["RutaArchivo"].Value.ToString();

            numNota.Value = Convert.ToDecimal(dgvEntregas.Rows[e.RowIndex].Cells["Nota"].Value);
            txtComentario.Text = dgvEntregas.Rows[e.RowIndex].Cells["Comentario"].Value.ToString();

            if (!string.IsNullOrEmpty(_rutaArchivoActual) && File.Exists(_rutaArchivoActual))
            {
                btnAbrirArchivo.Enabled = true;
                btnAbrirArchivo.Text = "📂 Abrir Tarea Enviada";
                btnAbrirArchivo.BackColor = Color.DodgerBlue;
                lblEstado.Text = "Entregado";
                lblEstado.ForeColor = Color.Green;
            }
            else
            {
                btnAbrirArchivo.Enabled = false;
                btnAbrirArchivo.Text = "Sin Archivo";
                btnAbrirArchivo.BackColor = Color.Gray;
                lblEstado.Text = "Sin Entregar";
                lblEstado.ForeColor = Color.Red;
            }
        }

        private void btnAbrirArchivo_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start(_rutaArchivoActual);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo abrir el archivo: " + ex.Message);
            }
        }

        private void btnGuardarNota_Click(object sender, EventArgs e)
        {
            if (_idEntregaSeleccionada == 0)
            {
                MessageBox.Show("El estudiante no ha enviado nada o no seleccionaste a nadie.");
                return;
            }

            try
            {
                controlador.CalificarEntrega(_idEntregaSeleccionada, numNota.Value, txtComentario.Text);
                MessageBox.Show("Nota guardada y promedio actualizado.");
                CargarLista();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void EstilizarTabla()
        {
            dgvEntregas.BackgroundColor = Color.White;
            dgvEntregas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEntregas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEntregas.RowHeadersVisible = false;
            dgvEntregas.AllowUserToAddRows = false;
            dgvEntregas.ReadOnly = true;
        }
    }
}