using Gestion_Academica.Capa_Controlador;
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
    public partial class Academico : Form
    {
        C_Academico controlador = new C_Academico();

        public Academico()
        {
            InitializeComponent();

            ConfigurarCombosTabCursos();
            ConfigurarCombosTabAsignaciones();
            Acceso();
            CargarMaterias();
            CargarCursos();
            CargarAsignaciones(); 

            EstilizarTabla(dgvMaterias);
            EstilizarTabla(dgvCursos);
            EstilizarTabla(dgvAsignaciones); 
        }
        private void Acceso()
        {
            if (Login.UsuarioSesion != null)
            {
                string rol = Login.UsuarioSesion.Rol.Trim().ToUpper();

                if (rol == "DOCENTE")
                {
                    tabControl1.TabPages.Remove(tabPage1);
                    tabControl1.TabPages.Remove(tabPage2);
                }
            }
        }

        private void CargarMaterias()
        {
            dgvMaterias.DataSource = controlador.ListarMaterias();
            if (dgvMaterias.Columns["IdMateria"] != null)
                dgvMaterias.Columns["IdMateria"].Visible = false;
        }

        private void btnGuardarMateria_Click(object sender, EventArgs e)
        {
            if (txtNombreMateria.Text != "" && txtCodigoMateria.Text != "")
            {
                controlador.RegistrarMateria(txtNombreMateria.Text.Trim(), txtCodigoMateria.Text.Trim());
                MessageBox.Show("Materia registrada correctamente.");
                txtNombreMateria.Text = "";
                txtCodigoMateria.Text = "";
                CargarMaterias();

                ConfigurarCombosTabAsignaciones();
            }
            else
            {
                MessageBox.Show("Por favor ingresa el Nombre y el Código.");
            }
        }

        private void btnEliminarMateria_Click(object sender, EventArgs e)
        {
            if (dgvMaterias.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("¿Eliminar esta materia?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try
                    {
                        int id = Convert.ToInt32(dgvMaterias.SelectedRows[0].Cells["IdMateria"].Value);
                        controlador.EliminarMateria(id);
                        CargarMaterias();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("No se puede eliminar: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Selecciona una materia de la lista.");
            }
        }
        private void ConfigurarCombosTabCursos()
        {
            cboNivel.DataSource = controlador.ListarNiveles();
            cboNivel.DisplayMember = "NombreNivel";
            cboNivel.ValueMember = "IdNivel";

            cboGrado.Items.Clear();
            for (int i = 1; i <= 6; i++) cboGrado.Items.Add(i.ToString());
            cboGrado.SelectedIndex = 0;

            cboParalelo.Items.Clear();
            string[] paras = { "A", "B", "C", "D" };
            cboParalelo.Items.AddRange(paras);
            cboParalelo.SelectedIndex = 0;

            cboTurno.Items.Clear();
            string[] turnos = { "Mañana", "Tarde", "Noche" };
            cboTurno.Items.AddRange(turnos);
            cboTurno.SelectedIndex = 0;
        }

        private void CargarCursos()
        {
            dgvCursos.DataSource = controlador.ListarCursos();

            if (dgvCursos.Columns["IdCurso"] != null) dgvCursos.Columns["IdCurso"].Visible = false;
            if (dgvCursos.Columns["IdNivel"] != null) dgvCursos.Columns["IdNivel"].Visible = false;
            if (dgvCursos.Columns["IdGestion"] != null) dgvCursos.Columns["IdGestion"].Visible = false;
            if (dgvCursos.Columns["NombreNivel"] != null) dgvCursos.Columns["NombreNivel"].DisplayIndex = 0;
            if (dgvCursos.Columns["Grado"] != null) dgvCursos.Columns["Grado"].DisplayIndex = 1;
            if (dgvCursos.Columns["Paralelo"] != null) dgvCursos.Columns["Paralelo"].DisplayIndex = 2;
        }

        private void btnGuardarCurso_Click(object sender, EventArgs e)
        {
            try
            {
                int idNivel = Convert.ToInt32(cboNivel.SelectedValue);
                int grado = Convert.ToInt32(cboGrado.Text);
                string paralelo = cboParalelo.Text;
                string turno = cboTurno.Text;

                controlador.RegistrarCurso(idNivel, grado, paralelo, turno);

                MessageBox.Show("Curso registrado correctamente.");
                CargarCursos();

                ConfigurarCombosTabAsignaciones();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e) 
        {
            if (dgvCursos.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("¿Eliminar este curso?", "Atención", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(dgvCursos.SelectedRows[0].Cells["IdCurso"].Value);
                    controlador.EliminarCurso(id);
                    CargarCursos();
                }
            }
            else
            {
                MessageBox.Show("Selecciona un curso de la lista.");
            }
        }


        private void ConfigurarCombosTabAsignaciones()
        {
            cboMateriaAsig.DataSource = controlador.ListarMaterias();
            cboMateriaAsig.DisplayMember = "NombreMateria";
            cboMateriaAsig.ValueMember = "IdMateria";

            cboDocenteAsig.DataSource = controlador.ListarDocentesCombo();
            cboDocenteAsig.DisplayMember = "NombreCompleto"; 
            cboDocenteAsig.ValueMember = "IdUsuario";

            DataTable dtCursos = controlador.ListarCursos();

            if (dtCursos.Columns.Contains("Grado") && dtCursos.Columns.Contains("Paralelo") && dtCursos.Columns.Contains("NombreNivel"))
            {
                dtCursos.Columns.Add("NombreCompletoCurso", typeof(string), "Grado + 'ro ' + Paralelo + ' - ' + NombreNivel + ' (' + Turno + ')'");

                cboCursoAsig.DataSource = dtCursos;
                cboCursoAsig.DisplayMember = "NombreCompletoCurso";
                cboCursoAsig.ValueMember = "IdCurso";
            }
        }

        private void CargarAsignaciones()
        {
            if (dgvAsignaciones != null)
            {
                dgvAsignaciones.DataSource = controlador.ListarAsignaciones();
                if (dgvAsignaciones.Columns["IdAsignacion"] != null) dgvAsignaciones.Columns["IdAsignacion"].Visible = false;
                if (dgvAsignaciones.Columns["Estado"] != null) dgvAsignaciones.Columns["Estado"].Visible = false;
            }
        }



        private void EstilizarTabla(DataGridView dgv)
        {
            if (dgv == null) return; 

            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(10, 25, 60);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 35;
            dgv.EnableHeadersVisualStyles = false;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(192, 0, 0);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.RowHeadersVisible = false;
        }



        private void btnGenerarCodigo_Click_1(object sender, EventArgs e)
        {
            string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            Random random = new Random();
            char[] stringChars = new char[6];

            for (int i = 0; i < stringChars.Length; i++)
            {
                stringChars[i] = chars[random.Next(chars.Length)];
            }

            string finalString = new String(stringChars);
            finalString = finalString.Insert(3, "-");

            txtCodigoClase.Text = finalString;
        }

        private void btnGuardarAsignacion_Click_1(object sender, EventArgs e)
        {
            if (txtCodigoClase.Text == "")
            {
                MessageBox.Show("Primero genera un código de clase.");
                return;
            }

            try
            {
                int idCurso = Convert.ToInt32(cboCursoAsig.SelectedValue);
                int idMateria = Convert.ToInt32(cboMateriaAsig.SelectedValue);
                int idDocente = Convert.ToInt32(cboDocenteAsig.SelectedValue);
                string codigo = txtCodigoClase.Text;

                controlador.RegistrarAsignacion(idCurso, idMateria, idDocente, codigo);

                MessageBox.Show("Clase asignada correctamente.\nCódigo: " + codigo);
                CargarAsignaciones();
                txtCodigoClase.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al asignar: " + ex.Message);
            }
        }

        private void btnEliminarAsignacion_Click_1(object sender, EventArgs e)
        {
            if (dgvAsignaciones.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("¿Eliminar esta clase?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(dgvAsignaciones.SelectedRows[0].Cells["IdAsignacion"].Value);
                    controlador.EliminarAsignacion(id);
                    CargarAsignaciones();
                }
            }
        }
    }
}