using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Gestion_Academica.Capa_Controlador
{
    public class Reportes
    {
        public void ExportarAExcel(DataGridView tabla)
        {
            if (tabla.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar.");
                return;
            }

            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "Archivo Excel (*.csv)|*.csv";
            save.FileName = "Reporte_" + DateTime.Now.ToString("ddMMyyyy_HHmm");

            if (save.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    StringBuilder csv = new StringBuilder();

                    for (int i = 0; i < tabla.Columns.Count; i++)
                    {
                        if (tabla.Columns[i].Visible) 
                        {
                            csv.Append(tabla.Columns[i].HeaderText + ";"); 
                        }
                    }
                    csv.AppendLine(); 
                    foreach (DataGridViewRow row in tabla.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            for (int i = 0; i < tabla.Columns.Count; i++)
                            {
                                if (tabla.Columns[i].Visible)
                                {
                                    string dato = row.Cells[i].Value?.ToString() ?? "";
                                    dato = dato.Replace(";", ",");
                                    csv.Append(dato + ";");
                                }
                            }
                            csv.AppendLine();
                        }
                    }
                    File.WriteAllText(save.FileName, csv.ToString(), Encoding.UTF8);
                    MessageBox.Show("Reporte generado con éxito.");
                    System.Diagnostics.Process.Start(save.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al exportar: " + ex.Message);
                }
            }
        }
    }
}