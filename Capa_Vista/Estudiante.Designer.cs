namespace Gestion_Academica.Capa_Vista
{
    partial class Estudiante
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
            this.tabPages = new System.Windows.Forms.TabControl();
            this.tabMaterias = new System.Windows.Forms.TabPage();
            this.btnUnirse = new System.Windows.Forms.Button();
            this.txtCodigoClase = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvMisClases = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tabTareas = new System.Windows.Forms.TabPage();
            this.btnVolver = new System.Windows.Forms.Button();
            this.btnSubirArchivo = new System.Windows.Forms.Button();
            this.lblEstadoEntrega = new System.Windows.Forms.Label();
            this.txtInstrucciones = new System.Windows.Forms.TextBox();
            this.lblTituloTarea = new System.Windows.Forms.Label();
            this.dgvTareas = new System.Windows.Forms.DataGridView();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.btnExcelTareas = new System.Windows.Forms.Button();
            this.tabPages.SuspendLayout();
            this.tabMaterias.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMisClases)).BeginInit();
            this.tabTareas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTareas)).BeginInit();
            this.SuspendLayout();
            // 
            // tabPages
            // 
            this.tabPages.Controls.Add(this.tabMaterias);
            this.tabPages.Controls.Add(this.tabTareas);
            this.tabPages.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabPages.Location = new System.Drawing.Point(0, 0);
            this.tabPages.Name = "tabPages";
            this.tabPages.SelectedIndex = 0;
            this.tabPages.Size = new System.Drawing.Size(1062, 423);
            this.tabPages.TabIndex = 0;
            // 
            // tabMaterias
            // 
            this.tabMaterias.Controls.Add(this.btnUnirse);
            this.tabMaterias.Controls.Add(this.txtCodigoClase);
            this.tabMaterias.Controls.Add(this.label2);
            this.tabMaterias.Controls.Add(this.dgvMisClases);
            this.tabMaterias.Controls.Add(this.label1);
            this.tabMaterias.Controls.Add(this.panel1);
            this.tabMaterias.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabMaterias.Location = new System.Drawing.Point(4, 25);
            this.tabMaterias.Name = "tabMaterias";
            this.tabMaterias.Padding = new System.Windows.Forms.Padding(3);
            this.tabMaterias.Size = new System.Drawing.Size(1054, 394);
            this.tabMaterias.TabIndex = 0;
            this.tabMaterias.Text = "Mis Materias";
            this.tabMaterias.UseVisualStyleBackColor = true;
            // 
            // btnUnirse
            // 
            this.btnUnirse.BackColor = System.Drawing.Color.Blue;
            this.btnUnirse.ForeColor = System.Drawing.Color.White;
            this.btnUnirse.Location = new System.Drawing.Point(447, 124);
            this.btnUnirse.Name = "btnUnirse";
            this.btnUnirse.Size = new System.Drawing.Size(178, 42);
            this.btnUnirse.TabIndex = 5;
            this.btnUnirse.Text = "Unirse a Clase";
            this.btnUnirse.UseVisualStyleBackColor = false;
            this.btnUnirse.Click += new System.EventHandler(this.btnUnirse_Click);
            // 
            // txtCodigoClase
            // 
            this.txtCodigoClase.Location = new System.Drawing.Point(411, 88);
            this.txtCodigoClase.Name = "txtCodigoClase";
            this.txtCodigoClase.Size = new System.Drawing.Size(243, 30);
            this.txtCodigoClase.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(8, 171);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(117, 23);
            this.label2.TabIndex = 3;
            this.label2.Text = "Mis Materias:";
            // 
            // dgvMisClases
            // 
            this.dgvMisClases.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMisClases.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvMisClases.Location = new System.Drawing.Point(3, 197);
            this.dgvMisClases.Name = "dgvMisClases";
            this.dgvMisClases.RowHeadersWidth = 51;
            this.dgvMisClases.RowTemplate.Height = 24;
            this.dgvMisClases.Size = new System.Drawing.Size(1048, 194);
            this.dgvMisClases.TabIndex = 2;
            this.dgvMisClases.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMisClases_CellDoubleClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(441, 53);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(184, 31);
            this.label1.TabIndex = 1;
            this.label1.Text = "Código de Clase";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Blue;
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1048, 47);
            this.panel1.TabIndex = 0;
            // 
            // tabTareas
            // 
            this.tabTareas.Controls.Add(this.btnExcelTareas);
            this.tabTareas.Controls.Add(this.btnVolver);
            this.tabTareas.Controls.Add(this.btnSubirArchivo);
            this.tabTareas.Controls.Add(this.lblEstadoEntrega);
            this.tabTareas.Controls.Add(this.txtInstrucciones);
            this.tabTareas.Controls.Add(this.lblTituloTarea);
            this.tabTareas.Controls.Add(this.dgvTareas);
            this.tabTareas.Location = new System.Drawing.Point(4, 25);
            this.tabTareas.Name = "tabTareas";
            this.tabTareas.Padding = new System.Windows.Forms.Padding(3);
            this.tabTareas.Size = new System.Drawing.Size(1054, 394);
            this.tabTareas.TabIndex = 1;
            this.tabTareas.Text = "Tareas";
            this.tabTareas.UseVisualStyleBackColor = true;
            // 
            // btnVolver
            // 
            this.btnVolver.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnVolver.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVolver.ForeColor = System.Drawing.Color.White;
            this.btnVolver.Location = new System.Drawing.Point(848, 302);
            this.btnVolver.Name = "btnVolver";
            this.btnVolver.Size = new System.Drawing.Size(156, 34);
            this.btnVolver.TabIndex = 5;
            this.btnVolver.Text = "VOLVER";
            this.btnVolver.UseVisualStyleBackColor = false;
            this.btnVolver.Click += new System.EventHandler(this.btnVolver_Click);
            // 
            // btnSubirArchivo
            // 
            this.btnSubirArchivo.BackColor = System.Drawing.Color.Lime;
            this.btnSubirArchivo.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubirArchivo.Location = new System.Drawing.Point(673, 302);
            this.btnSubirArchivo.Name = "btnSubirArchivo";
            this.btnSubirArchivo.Size = new System.Drawing.Size(156, 34);
            this.btnSubirArchivo.TabIndex = 4;
            this.btnSubirArchivo.Text = "SUBIR";
            this.btnSubirArchivo.UseVisualStyleBackColor = false;
            this.btnSubirArchivo.Click += new System.EventHandler(this.btnSubirArchivo_Click);
            // 
            // lblEstadoEntrega
            // 
            this.lblEstadoEntrega.AutoSize = true;
            this.lblEstadoEntrega.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstadoEntrega.Location = new System.Drawing.Point(669, 260);
            this.lblEstadoEntrega.Name = "lblEstadoEntrega";
            this.lblEstadoEntrega.Size = new System.Drawing.Size(160, 23);
            this.lblEstadoEntrega.TabIndex = 3;
            this.lblEstadoEntrega.Text = "Estado de Entrega:";
            // 
            // txtInstrucciones
            // 
            this.txtInstrucciones.Location = new System.Drawing.Point(669, 62);
            this.txtInstrucciones.Multiline = true;
            this.txtInstrucciones.Name = "txtInstrucciones";
            this.txtInstrucciones.Size = new System.Drawing.Size(335, 174);
            this.txtInstrucciones.TabIndex = 2;
            // 
            // lblTituloTarea
            // 
            this.lblTituloTarea.AutoSize = true;
            this.lblTituloTarea.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloTarea.Location = new System.Drawing.Point(796, 25);
            this.lblTituloTarea.Name = "lblTituloTarea";
            this.lblTituloTarea.Size = new System.Drawing.Size(57, 23);
            this.lblTituloTarea.TabIndex = 1;
            this.lblTituloTarea.Text = "Título";
            // 
            // dgvTareas
            // 
            this.dgvTareas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTareas.Dock = System.Windows.Forms.DockStyle.Left;
            this.dgvTareas.Location = new System.Drawing.Point(3, 3);
            this.dgvTareas.Name = "dgvTareas";
            this.dgvTareas.RowHeadersWidth = 51;
            this.dgvTareas.RowTemplate.Height = 24;
            this.dgvTareas.Size = new System.Drawing.Size(595, 388);
            this.dgvTareas.TabIndex = 0;
            this.dgvTareas.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTareas_CellClick);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // btnExcelTareas
            // 
            this.btnExcelTareas.BackColor = System.Drawing.Color.SeaGreen;
            this.btnExcelTareas.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExcelTareas.ForeColor = System.Drawing.Color.White;
            this.btnExcelTareas.Location = new System.Drawing.Point(738, 342);
            this.btnExcelTareas.Name = "btnExcelTareas";
            this.btnExcelTareas.Size = new System.Drawing.Size(199, 34);
            this.btnExcelTareas.TabIndex = 6;
            this.btnExcelTareas.Text = "DESCARGAR TAREAS";
            this.btnExcelTareas.UseVisualStyleBackColor = false;
            this.btnExcelTareas.Click += new System.EventHandler(this.btnExcelTareas_Click);
            // 
            // Estudiante
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1062, 423);
            this.Controls.Add(this.tabPages);
            this.Name = "Estudiante";
            this.Text = "Estudiante";
            this.tabPages.ResumeLayout(false);
            this.tabMaterias.ResumeLayout(false);
            this.tabMaterias.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMisClases)).EndInit();
            this.tabTareas.ResumeLayout(false);
            this.tabTareas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTareas)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabPages;
        private System.Windows.Forms.TabPage tabMaterias;
        private System.Windows.Forms.TabPage tabTareas;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvMisClases;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnUnirse;
        private System.Windows.Forms.TextBox txtCodigoClase;
        private System.Windows.Forms.DataGridView dgvTareas;
        private System.Windows.Forms.Label lblTituloTarea;
        private System.Windows.Forms.Button btnVolver;
        private System.Windows.Forms.Button btnSubirArchivo;
        private System.Windows.Forms.Label lblEstadoEntrega;
        private System.Windows.Forms.TextBox txtInstrucciones;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Button btnExcelTareas;
    }
}