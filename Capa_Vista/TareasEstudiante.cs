using System;
using System.Data;
using System.Drawing;
using System.IO; 
using System.Windows.Forms;
using Gestion_Academica.Capa_Controlador;
using Gestion_Academica.Capa_Vista; 

namespace Gestion_Academica.Capa_Vista
{
    public partial class TareasEstudiante : Form
    {
        C_Estudiante controlador = new C_Estudiante();
        private int _idAsignacion;
        private int _idActividadSeleccionada = 0;

        public TareasEstudiante(int idAsignacion)
        {
            InitializeComponent();
            _idAsignacion = idAsignacion;
            CargarTareas();
            EstilizarTabla();
        }
        private void CargarTareas()
        {
            int idEstudiante = Login.UsuarioSesion.IdUsuario;
            dgvTareas.DataSource = controlador.VerTareasMateria(_idAsignacion, idEstudiante);
            if (dgvTareas.Columns["IdActividad"] != null) dgvTareas.Columns["IdActividad"].Visible = false;
            if (dgvTareas.Columns["ArchivoEntregado"] != null) dgvTareas.Columns["ArchivoEntregado"].Visible = false;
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
                lblEstadoEntrega.Text = "ESTADO: Tarea Entregada ✅";
                lblEstadoEntrega.ForeColor = Color.Green;
                btnSubirArchivo.Text = "Volver a subir archivo";
            }
            else
            {
                lblEstadoEntrega.Text = "ESTADO: Sin entregar ❌";
                lblEstadoEntrega.ForeColor = Color.Red;
                btnSubirArchivo.Text = "Subir Archivo / Imagen";
            }
        }


        private void EstilizarTabla()
        {
            dgvTareas.BackgroundColor = Color.White;
            dgvTareas.BorderStyle = BorderStyle.None;
            dgvTareas.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(10, 25, 60);
            dgvTareas.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvTareas.EnableHeadersVisualStyles = false;
            dgvTareas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTareas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTareas.RowHeadersVisible = false;
        }
        private void btnSubirArchivo_Click(object sender, EventArgs e)
        {
            if (_idActividadSeleccionada == 0)
            {
                MessageBox.Show("Selecciona una tarea primero.");
                return;
            }
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Filter = "Archivos|*.pdf;*.jpg;*.png;*.doc;*.docx|Imágenes|*.jpg;*.png|Documentos|*.pdf;*.doc";
            openFile.Title = "Selecciona tu tarea";

            if (openFile.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string carpetaDestino = @"C:\SistemaAcademico\Archivos";
                    if (!Directory.Exists(carpetaDestino)) Directory.CreateDirectory(carpetaDestino);
                    string extension = Path.GetExtension(openFile.FileName);
                    string nombreArchivo = $"Tarea_{_idActividadSeleccionada}_Est_{Login.UsuarioSesion.IdUsuario}{extension}";
                    string rutaDestinoCompleta = Path.Combine(carpetaDestino, nombreArchivo);
                    File.Copy(openFile.FileName, rutaDestinoCompleta, true); 
                    int idEstudiante = Login.UsuarioSesion.IdUsuario;
                    controlador.SubirTarea(_idActividadSeleccionada, idEstudiante, rutaDestinoCompleta);

                    MessageBox.Show("¡Tarea subida correctamente!");
                    CargarTareas();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al subir archivo: " + ex.Message);
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dgvTareas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
