namespace Gestion_Academica.Capa_Vista
{
    partial class TareasEstudiante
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
            this.lblTituloTarea = new System.Windows.Forms.Label();
            this.txtInstrucciones = new System.Windows.Forms.TextBox();
            this.lblEstadoEntrega = new System.Windows.Forms.Label();
            this.btnSubirArchivo = new System.Windows.Forms.Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.dgvTareas = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTareas)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTituloTarea
            // 
            this.lblTituloTarea.AutoSize = true;
            this.lblTituloTarea.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloTarea.Location = new System.Drawing.Point(652, 26);
            this.lblTituloTarea.Name = "lblTituloTarea";
            this.lblTituloTarea.Size = new System.Drawing.Size(57, 23);
            this.lblTituloTarea.TabIndex = 1;
            this.lblTituloTarea.Text = "Título";
            // 
            // txtInstrucciones
            // 
            this.txtInstrucciones.Location = new System.Drawing.Point(656, 52);
            this.txtInstrucciones.Multiline = true;
            this.txtInstrucciones.Name = "txtInstrucciones";
            this.txtInstrucciones.Size = new System.Drawing.Size(380, 208);
            this.txtInstrucciones.TabIndex = 2;
            // 
            // lblEstadoEntrega
            // 
            this.lblEstadoEntrega.AutoSize = true;
            this.lblEstadoEntrega.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstadoEntrega.Location = new System.Drawing.Point(652, 263);
            this.lblEstadoEntrega.Name = "lblEstadoEntrega";
            this.lblEstadoEntrega.Size = new System.Drawing.Size(68, 23);
            this.lblEstadoEntrega.TabIndex = 4;
            this.lblEstadoEntrega.Text = "Estado:";
            // 
            // btnSubirArchivo
            // 
            this.btnSubirArchivo.BackColor = System.Drawing.Color.Blue;
            this.btnSubirArchivo.FlatAppearance.BorderSize = 0;
            this.btnSubirArchivo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubirArchivo.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubirArchivo.ForeColor = System.Drawing.Color.White;
            this.btnSubirArchivo.Location = new System.Drawing.Point(760, 324);
            this.btnSubirArchivo.Name = "btnSubirArchivo";
            this.btnSubirArchivo.Size = new System.Drawing.Size(199, 46);
            this.btnSubirArchivo.TabIndex = 5;
            this.btnSubirArchivo.Text = "Subir Archivo/Entrega";
            this.btnSubirArchivo.UseVisualStyleBackColor = false;
            this.btnSubirArchivo.Click += new System.EventHandler(this.btnSubirArchivo_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // dgvTareas
            // 
            this.dgvTareas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTareas.Dock = System.Windows.Forms.DockStyle.Left;
            this.dgvTareas.Location = new System.Drawing.Point(0, 0);
            this.dgvTareas.Name = "dgvTareas";
            this.dgvTareas.RowHeadersWidth = 51;
            this.dgvTareas.RowTemplate.Height = 24;
            this.dgvTareas.Size = new System.Drawing.Size(629, 423);
            this.dgvTareas.TabIndex = 6;
            this.dgvTareas.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTareas_CellClick);
            this.dgvTareas.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTareas_CellContentClick);
            // 
            // TareasEstudiante
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1062, 423);
            this.Controls.Add(this.dgvTareas);
            this.Controls.Add(this.btnSubirArchivo);
            this.Controls.Add(this.lblEstadoEntrega);
            this.Controls.Add(this.txtInstrucciones);
            this.Controls.Add(this.lblTituloTarea);
            this.Name = "TareasEstudiante";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "TareasEstudiante";
            ((System.ComponentModel.ISupportInitialize)(this.dgvTareas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblTituloTarea;
        private System.Windows.Forms.TextBox txtInstrucciones;
        private System.Windows.Forms.Label lblEstadoEntrega;
        private System.Windows.Forms.Button btnSubirArchivo;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.DataGridView dgvTareas;
    }
}