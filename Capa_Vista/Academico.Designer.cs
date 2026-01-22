namespace Gestion_Academica.Capa_Vista
{
    partial class Academico
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.btnEliminarMateria = new System.Windows.Forms.Button();
            this.btnGuardarMateria = new System.Windows.Forms.Button();
            this.txtCodigoMateria = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtNombreMateria = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvMaterias = new System.Windows.Forms.DataGridView();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.button1 = new System.Windows.Forms.Button();
            this.btnGuardarCurso = new System.Windows.Forms.Button();
            this.cboTurno = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.cboParalelo = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cboGrado = new System.Windows.Forms.ComboBox();
            this.label = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.cboNivel = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.dgvCursos = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.dgvAsignaciones = new System.Windows.Forms.DataGridView();
            this.btnEliminarAsignacion = new System.Windows.Forms.Button();
            this.btnGuardarAsignacion = new System.Windows.Forms.Button();
            this.btnGenerarCodigo = new System.Windows.Forms.Button();
            this.txtCodigoClase = new System.Windows.Forms.TextBox();
            this.cboDocenteAsig = new System.Windows.Forms.ComboBox();
            this.cboMateriaAsig = new System.Windows.Forms.ComboBox();
            this.cboCursoAsig = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.btnExportarCursos = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMaterias)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCursos)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAsignaciones)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1062, 423);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.btnExportarCursos);
            this.tabPage1.Controls.Add(this.btnEliminarMateria);
            this.tabPage1.Controls.Add(this.btnGuardarMateria);
            this.tabPage1.Controls.Add(this.txtCodigoMateria);
            this.tabPage1.Controls.Add(this.label4);
            this.tabPage1.Controls.Add(this.txtNombreMateria);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.dgvMaterias);
            this.tabPage1.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1054, 394);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Materias";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // btnEliminarMateria
            // 
            this.btnEliminarMateria.BackColor = System.Drawing.Color.Red;
            this.btnEliminarMateria.FlatAppearance.BorderSize = 0;
            this.btnEliminarMateria.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminarMateria.Location = new System.Drawing.Point(842, 277);
            this.btnEliminarMateria.Name = "btnEliminarMateria";
            this.btnEliminarMateria.Size = new System.Drawing.Size(75, 23);
            this.btnEliminarMateria.TabIndex = 8;
            this.btnEliminarMateria.Text = "Eliminar";
            this.btnEliminarMateria.UseVisualStyleBackColor = false;
            this.btnEliminarMateria.Click += new System.EventHandler(this.btnEliminarMateria_Click);
            // 
            // btnGuardarMateria
            // 
            this.btnGuardarMateria.BackColor = System.Drawing.Color.Lime;
            this.btnGuardarMateria.FlatAppearance.BorderSize = 0;
            this.btnGuardarMateria.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardarMateria.Location = new System.Drawing.Point(671, 277);
            this.btnGuardarMateria.Name = "btnGuardarMateria";
            this.btnGuardarMateria.Size = new System.Drawing.Size(82, 23);
            this.btnGuardarMateria.TabIndex = 7;
            this.btnGuardarMateria.Text = "Guardar";
            this.btnGuardarMateria.UseVisualStyleBackColor = false;
            this.btnGuardarMateria.Click += new System.EventHandler(this.btnGuardarMateria_Click);
            // 
            // txtCodigoMateria
            // 
            this.txtCodigoMateria.Location = new System.Drawing.Point(750, 170);
            this.txtCodigoMateria.Name = "txtCodigoMateria";
            this.txtCodigoMateria.Size = new System.Drawing.Size(223, 25);
            this.txtCodigoMateria.TabIndex = 6;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(596, 172);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(118, 23);
            this.label4.TabIndex = 5;
            this.label4.Text = "Código Sigla:";
            // 
            // txtNombreMateria
            // 
            this.txtNombreMateria.Location = new System.Drawing.Point(750, 102);
            this.txtNombreMateria.Name = "txtNombreMateria";
            this.txtNombreMateria.Size = new System.Drawing.Size(223, 25);
            this.txtNombreMateria.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(596, 104);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(148, 23);
            this.label3.TabIndex = 3;
            this.label3.Text = "Nombre Materia:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(654, 28);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(263, 31);
            this.label2.TabIndex = 2;
            this.label2.Text = "GESTION DE MATERIAS";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dgvMaterias
            // 
            this.dgvMaterias.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMaterias.Dock = System.Windows.Forms.DockStyle.Left;
            this.dgvMaterias.Location = new System.Drawing.Point(3, 3);
            this.dgvMaterias.Name = "dgvMaterias";
            this.dgvMaterias.RowHeadersWidth = 51;
            this.dgvMaterias.RowTemplate.Height = 24;
            this.dgvMaterias.Size = new System.Drawing.Size(549, 388);
            this.dgvMaterias.TabIndex = 1;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.button1);
            this.tabPage2.Controls.Add(this.btnGuardarCurso);
            this.tabPage2.Controls.Add(this.cboTurno);
            this.tabPage2.Controls.Add(this.label8);
            this.tabPage2.Controls.Add(this.cboParalelo);
            this.tabPage2.Controls.Add(this.label7);
            this.tabPage2.Controls.Add(this.cboGrado);
            this.tabPage2.Controls.Add(this.label);
            this.tabPage2.Controls.Add(this.label6);
            this.tabPage2.Controls.Add(this.cboNivel);
            this.tabPage2.Controls.Add(this.label5);
            this.tabPage2.Controls.Add(this.dgvCursos);
            this.tabPage2.Controls.Add(this.label1);
            this.tabPage2.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1054, 394);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Cursos";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Red;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Location = new System.Drawing.Point(801, 311);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 13;
            this.button1.Text = "Eliminar";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnGuardarCurso
            // 
            this.btnGuardarCurso.BackColor = System.Drawing.Color.Lime;
            this.btnGuardarCurso.FlatAppearance.BorderSize = 0;
            this.btnGuardarCurso.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardarCurso.Location = new System.Drawing.Point(667, 311);
            this.btnGuardarCurso.Name = "btnGuardarCurso";
            this.btnGuardarCurso.Size = new System.Drawing.Size(84, 23);
            this.btnGuardarCurso.TabIndex = 12;
            this.btnGuardarCurso.Text = "Guardar";
            this.btnGuardarCurso.UseVisualStyleBackColor = false;
            this.btnGuardarCurso.Click += new System.EventHandler(this.btnGuardarCurso_Click);
            // 
            // cboTurno
            // 
            this.cboTurno.FormattingEnabled = true;
            this.cboTurno.Items.AddRange(new object[] {
            "Mañana",
            "Tarde",
            "Noche"});
            this.cboTurno.Location = new System.Drawing.Point(728, 237);
            this.cboTurno.Name = "cboTurno";
            this.cboTurno.Size = new System.Drawing.Size(180, 25);
            this.cboTurno.TabIndex = 11;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(617, 239);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(61, 23);
            this.label8.TabIndex = 10;
            this.label8.Text = "Turno:";
            // 
            // cboParalelo
            // 
            this.cboParalelo.FormattingEnabled = true;
            this.cboParalelo.Items.AddRange(new object[] {
            "A",
            "B",
            "C",
            "D"});
            this.cboParalelo.Location = new System.Drawing.Point(728, 183);
            this.cboParalelo.Name = "cboParalelo";
            this.cboParalelo.Size = new System.Drawing.Size(180, 25);
            this.cboParalelo.TabIndex = 9;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(614, 185);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(79, 23);
            this.label7.TabIndex = 8;
            this.label7.Text = "Paralelo:";
            // 
            // cboGrado
            // 
            this.cboGrado.FormattingEnabled = true;
            this.cboGrado.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6"});
            this.cboGrado.Location = new System.Drawing.Point(728, 129);
            this.cboGrado.Name = "cboGrado";
            this.cboGrado.Size = new System.Drawing.Size(180, 25);
            this.cboGrado.TabIndex = 7;
            // 
            // label
            // 
            this.label.AutoSize = true;
            this.label.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label.Location = new System.Drawing.Point(614, 131);
            this.label.Name = "label";
            this.label.Size = new System.Drawing.Size(64, 23);
            this.label.TabIndex = 6;
            this.label.Text = "Grado:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(689, 22);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(240, 31);
            this.label6.TabIndex = 5;
            this.label6.Text = "GESTION DE CURSOS";
            // 
            // cboNivel
            // 
            this.cboNivel.FormattingEnabled = true;
            this.cboNivel.Items.AddRange(new object[] {
            "Primaria",
            "Secundaria"});
            this.cboNivel.Location = new System.Drawing.Point(728, 81);
            this.cboNivel.Name = "cboNivel";
            this.cboNivel.Size = new System.Drawing.Size(180, 25);
            this.cboNivel.TabIndex = 4;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(614, 83);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(56, 23);
            this.label5.TabIndex = 3;
            this.label5.Text = "Nivel:";
            // 
            // dgvCursos
            // 
            this.dgvCursos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCursos.Dock = System.Windows.Forms.DockStyle.Left;
            this.dgvCursos.Location = new System.Drawing.Point(3, 3);
            this.dgvCursos.Name = "dgvCursos";
            this.dgvCursos.RowHeadersWidth = 51;
            this.dgvCursos.RowTemplate.Height = 24;
            this.dgvCursos.Size = new System.Drawing.Size(532, 388);
            this.dgvCursos.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(555, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 28);
            this.label1.TabIndex = 1;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.dgvAsignaciones);
            this.tabPage3.Controls.Add(this.btnEliminarAsignacion);
            this.tabPage3.Controls.Add(this.btnGuardarAsignacion);
            this.tabPage3.Controls.Add(this.btnGenerarCodigo);
            this.tabPage3.Controls.Add(this.txtCodigoClase);
            this.tabPage3.Controls.Add(this.cboDocenteAsig);
            this.tabPage3.Controls.Add(this.cboMateriaAsig);
            this.tabPage3.Controls.Add(this.cboCursoAsig);
            this.tabPage3.Controls.Add(this.label13);
            this.tabPage3.Controls.Add(this.label12);
            this.tabPage3.Controls.Add(this.label11);
            this.tabPage3.Controls.Add(this.label10);
            this.tabPage3.Controls.Add(this.label9);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(1054, 394);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Asignación de Clases";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // dgvAsignaciones
            // 
            this.dgvAsignaciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAsignaciones.Dock = System.Windows.Forms.DockStyle.Left;
            this.dgvAsignaciones.Location = new System.Drawing.Point(3, 3);
            this.dgvAsignaciones.Name = "dgvAsignaciones";
            this.dgvAsignaciones.RowHeadersWidth = 51;
            this.dgvAsignaciones.RowTemplate.Height = 24;
            this.dgvAsignaciones.Size = new System.Drawing.Size(578, 388);
            this.dgvAsignaciones.TabIndex = 13;
            // 
            // btnEliminarAsignacion
            // 
            this.btnEliminarAsignacion.BackColor = System.Drawing.Color.Red;
            this.btnEliminarAsignacion.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminarAsignacion.Location = new System.Drawing.Point(927, 287);
            this.btnEliminarAsignacion.Name = "btnEliminarAsignacion";
            this.btnEliminarAsignacion.Size = new System.Drawing.Size(96, 27);
            this.btnEliminarAsignacion.TabIndex = 12;
            this.btnEliminarAsignacion.Text = "Eliminar";
            this.btnEliminarAsignacion.UseVisualStyleBackColor = false;
            this.btnEliminarAsignacion.Click += new System.EventHandler(this.btnEliminarAsignacion_Click_1);
            // 
            // btnGuardarAsignacion
            // 
            this.btnGuardarAsignacion.BackColor = System.Drawing.Color.Blue;
            this.btnGuardarAsignacion.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardarAsignacion.Location = new System.Drawing.Point(764, 287);
            this.btnGuardarAsignacion.Name = "btnGuardarAsignacion";
            this.btnGuardarAsignacion.Size = new System.Drawing.Size(146, 27);
            this.btnGuardarAsignacion.TabIndex = 11;
            this.btnGuardarAsignacion.Text = "GUARDAR CLASE";
            this.btnGuardarAsignacion.UseVisualStyleBackColor = false;
            this.btnGuardarAsignacion.Click += new System.EventHandler(this.btnGuardarAsignacion_Click_1);
            // 
            // btnGenerarCodigo
            // 
            this.btnGenerarCodigo.BackColor = System.Drawing.Color.Lime;
            this.btnGenerarCodigo.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGenerarCodigo.Location = new System.Drawing.Point(636, 287);
            this.btnGenerarCodigo.Name = "btnGenerarCodigo";
            this.btnGenerarCodigo.Size = new System.Drawing.Size(96, 27);
            this.btnGenerarCodigo.TabIndex = 10;
            this.btnGenerarCodigo.Text = "Generar Código";
            this.btnGenerarCodigo.UseVisualStyleBackColor = false;
            this.btnGenerarCodigo.Click += new System.EventHandler(this.btnGenerarCodigo_Click_1);
            // 
            // txtCodigoClase
            // 
            this.txtCodigoClase.Location = new System.Drawing.Point(810, 230);
            this.txtCodigoClase.Name = "txtCodigoClase";
            this.txtCodigoClase.ReadOnly = true;
            this.txtCodigoClase.Size = new System.Drawing.Size(213, 22);
            this.txtCodigoClase.TabIndex = 9;
            // 
            // cboDocenteAsig
            // 
            this.cboDocenteAsig.FormattingEnabled = true;
            this.cboDocenteAsig.Location = new System.Drawing.Point(810, 182);
            this.cboDocenteAsig.Name = "cboDocenteAsig";
            this.cboDocenteAsig.Size = new System.Drawing.Size(213, 24);
            this.cboDocenteAsig.TabIndex = 8;
            // 
            // cboMateriaAsig
            // 
            this.cboMateriaAsig.FormattingEnabled = true;
            this.cboMateriaAsig.Location = new System.Drawing.Point(810, 135);
            this.cboMateriaAsig.Name = "cboMateriaAsig";
            this.cboMateriaAsig.Size = new System.Drawing.Size(213, 24);
            this.cboMateriaAsig.TabIndex = 7;
            // 
            // cboCursoAsig
            // 
            this.cboCursoAsig.FormattingEnabled = true;
            this.cboCursoAsig.Location = new System.Drawing.Point(810, 89);
            this.cboCursoAsig.Name = "cboCursoAsig";
            this.cboCursoAsig.Size = new System.Drawing.Size(213, 24);
            this.cboCursoAsig.TabIndex = 6;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(632, 230);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(155, 23);
            this.label13.TabIndex = 5;
            this.label13.Text = "Código Generado:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(632, 183);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(169, 23);
            this.label12.TabIndex = 4;
            this.label12.Text = "Seleccione Docente:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(632, 136);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(165, 23);
            this.label11.TabIndex = 3;
            this.label11.Text = "Seleccione Materia:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(632, 90);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(148, 23);
            this.label10.TabIndex = 2;
            this.label10.Text = "Seleccione Curso:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(727, 30);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(199, 31);
            this.label9.TabIndex = 1;
            this.label9.Text = "Gestión de Clases";
            // 
            // btnExportarCursos
            // 
            this.btnExportarCursos.BackColor = System.Drawing.Color.SeaGreen;
            this.btnExportarCursos.FlatAppearance.BorderSize = 0;
            this.btnExportarCursos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportarCursos.ForeColor = System.Drawing.Color.White;
            this.btnExportarCursos.Location = new System.Drawing.Point(712, 330);
            this.btnExportarCursos.Name = "btnExportarCursos";
            this.btnExportarCursos.Size = new System.Drawing.Size(171, 23);
            this.btnExportarCursos.TabIndex = 9;
            this.btnExportarCursos.Text = "DESCARGAR CURSOS";
            this.btnExportarCursos.UseVisualStyleBackColor = false;
            // 
            // Academico
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1062, 423);
            this.Controls.Add(this.tabControl1);
            this.Name = "Academico";
            this.Text = "Academico";
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMaterias)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCursos)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAsignaciones)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Label label1;

        // AHORA SÍ ESTÁ CORRECTO: dgvMaterias ES UN DataGridView
        private System.Windows.Forms.DataGridView dgvMaterias;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnGuardarMateria;
        private System.Windows.Forms.TextBox txtCodigoMateria;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtNombreMateria;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnEliminarMateria;
        private System.Windows.Forms.DataGridView dgvCursos;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cboNivel;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cboParalelo;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cboGrado;
        private System.Windows.Forms.Label label;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnGuardarCurso;
        private System.Windows.Forms.ComboBox cboTurno;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btnGuardarAsignacion;
        private System.Windows.Forms.Button btnGenerarCodigo;
        private System.Windows.Forms.TextBox txtCodigoClase;
        private System.Windows.Forms.ComboBox cboDocenteAsig;
        private System.Windows.Forms.ComboBox cboMateriaAsig;
        private System.Windows.Forms.ComboBox cboCursoAsig;
        private System.Windows.Forms.Button btnEliminarAsignacion;
        private System.Windows.Forms.DataGridView dgvAsignaciones;
        private System.Windows.Forms.Button btnExportarCursos;
    }
}