using System;
using System.Drawing;
using System.IO; 
using System.Windows.Forms;
using Gestion_Academica.Capa_Controlador;
using Gestion_Academica.Capa_Modelo; 

namespace Gestion_Academica.Capa_Vista
{
    public partial class Estudiante : Form
    {
        C_Estudiante controlador = new C_Estudiante();
        private int _idAsignacionActual = 0;
        private int _idActividadSeleccionada = 0;

        public Estudiante()
        {
            InitializeComponent();
            EstilizarTablas();
            CargarMisClases();
            tabPages.SelectedTab = tabMaterias;
        }

        private void CargarMisClases()
        {
            if (Login.UsuarioSesion == null) return;

            int idAlumno = Login.UsuarioSesion.IdUsuario;
            dgvMisClases.DataSource = controlador.VerMisClases(idAlumno);

            if (dgvMisClases.Columns["IdAsignacion"] != null)
                dgvMisClases.Columns["IdAsignacion"].Visible = false;
        }

        private void btnUnirse_Click(object sender, EventArgs e)
        {
            if (txtCodigoClase.Text.Trim() == "") { MessageBox.Show("Escribe un código."); return; }

            string respuesta = controlador.InscribirseClase(Login.UsuarioSesion.IdUsuario, txtCodigoClase.Text.Trim());
            MessageBox.Show(respuesta);

            if (respuesta.Contains("exitosa"))
            {
                txtCodigoClase.Text = "";
                CargarMisClases();
            }
        }

        private void dgvMisClases_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                _idAsignacionActual = Convert.ToInt32(dgvMisClases.Rows[e.RowIndex].Cells["IdAsignacion"].Value);
                CargarTareasDeLaMateria();
                tabPages.SelectedTab = tabTareas;
            }
            catch (Exception ex) { MessageBox.Show("Error al cargar: " + ex.Message); }
        }

        private void CargarTareasDeLaMateria()
        {
            int idEstudiante = Login.UsuarioSesion.IdUsuario;
            dgvTareas.DataSource = controlador.VerTareasMateria(_idAsignacionActual, idEstudiante);
            if (dgvTareas.Columns["IdActividad"] != null) dgvTareas.Columns["IdActividad"].Visible = false;
            if (dgvTareas.Columns["ArchivoEntregado"] != null) dgvTareas.Columns["ArchivoEntregado"].Visible = false;
            dgvTareas.Columns["Nota"].ReadOnly = true;
            dgvTareas.Columns["FueCalificado"].ReadOnly = true;
            lblTituloTarea.Text = "Selecciona una tarea...";
            txtInstrucciones.Text = "";
            lblEstadoEntrega.Text = "---";
            _idActividadSeleccionada = 0;
        }

        private void dgvTareas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            _idActividadSeleccionada = Convert.ToInt32(dgvTareas.Rows[e.RowIndex].Cells["IdActividad"].Value);

            lblTituloTarea.Text = dgvTareas.Rows[e.RowIndex].Cells["Titulo"].Value.ToString();
            txtInstrucciones.Text = dgvTareas.Rows[e.RowIndex].Cells["Descripcion"].Value.ToString();

            string archivo = dgvTareas.Rows[e.RowIndex].Cells["ArchivoEntregado"].Value.ToString();

            if (archivo != "")
            {
                lblEstadoEntrega.Text = "ESTADO: Entregado ✅";
                lblEstadoEntrega.ForeColor = Color.Green;
                btnSubirArchivo.Text = "Reenviar Archivo";
            }
            else
            {
                lblEstadoEntrega.Text = "ESTADO: Pendiente ❌";
                lblEstadoEntrega.ForeColor = Color.Red;
                btnSubirArchivo.Text = "Subir Tarea";
            }
        }

        private void btnSubirArchivo_Click(object sender, EventArgs e)
        {
            if (_idActividadSeleccionada == 0) { MessageBox.Show("Selecciona una tarea de la lista."); return; }

            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Filter = "Archivos|*.pdf;*.doc;*.docx;*.jpg;*.png";

            if (openFile.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string carpeta = @"C:\SistemaAcademico\Archivos";
                    if (!Directory.Exists(carpeta)) Directory.CreateDirectory(carpeta);

                    string ext = Path.GetExtension(openFile.FileName);
                    string nombre = $"Tarea_{_idActividadSeleccionada}_Est_{Login.UsuarioSesion.IdUsuario}{ext}";
                    string destino = Path.Combine(carpeta, nombre);

                    File.Copy(openFile.FileName, destino, true);

                    controlador.SubirTarea(_idActividadSeleccionada, Login.UsuarioSesion.IdUsuario, destino);

                    MessageBox.Show("Tarea subida con éxito.");
                    CargarTareasDeLaMateria();
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            tabPages.SelectedTab = tabMaterias;
        }
        private void EstilizarTablas()
        {
            ConfigurarGrid(dgvMisClases);
            ConfigurarGrid(dgvTareas);
        }

        private void ConfigurarGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(10, 25, 60);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.EnableHeadersVisualStyles = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.ReadOnly = true;
        }

        private void btnExcelTareas_Click(object sender, EventArgs e)
        {
            Reportes repo = new Reportes();
            repo.ExportarAExcel(dgvTareas);
        }
    }
}
