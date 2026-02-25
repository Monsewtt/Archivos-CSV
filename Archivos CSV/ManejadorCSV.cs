using System;
using System.IO;
using System.Windows.Forms;

public class ManejadorCSV
{
    public void ExportarGridACSV(DataGridView grid)
    {
        SaveFileDialog sfd = new SaveFileDialog();
        sfd.Filter = "Archivo CSV|*.csv";
        sfd.Title = "Guardar exportación CSV";
        sfd.FileName = "MiReporte.csv";

        if (sfd.ShowDialog() == DialogResult.OK)
        {
            using (StreamWriter sw = new StreamWriter(sfd.FileName))
            {
                string[] encabezados = new string[grid.Columns.Count];
                for (int i = 0; i < grid.Columns.Count; i++)
                {
                    encabezados[i] = grid.Columns[i].HeaderText;
                }
                sw.WriteLine(string.Join(",", encabezados));

                foreach (DataGridViewRow fila in grid.Rows)
                {
                    if (!fila.IsNewRow)
                    {
                        string[] celdas = new string[grid.Columns.Count];
                        for (int i = 0; i < grid.Columns.Count; i++)
                        {
                            string valor = fila.Cells[i].Value?.ToString() ?? "";
                            celdas[i] = valor.Replace(",", " ");
                        }
                        sw.WriteLine(string.Join(",", celdas));
                    }
                }
            }
            MessageBox.Show("¡Archivo CSV exportado! Ya lo puedes abrir en Excel.", "Éxito");
        }
    }
    public void ImportarCSVAGrid(DataGridView grid)
    {
        OpenFileDialog ofd = new OpenFileDialog();
        ofd.Filter = "Archivo CSV|*.csv";
        ofd.Title = "Abrir archivo CSV";

        if (ofd.ShowDialog() == DialogResult.OK)
        {
            grid.Rows.Clear();
            grid.Columns.Clear();

            using (StreamReader sr = new StreamReader(ofd.FileName))
            {
                string lineaEncabezados = sr.ReadLine();
                if (lineaEncabezados != null)
                {
                    string[] encabezados = lineaEncabezados.Split(',');
                    foreach (string encabezado in encabezados)
                    {
                        grid.Columns.Add(encabezado, encabezado);
                    }
                }
                string lineaDato;
                while ((lineaDato = sr.ReadLine()) != null)
                {
                    string[] datos = lineaDato.Split(',');
                    grid.Rows.Add(datos);
                }
            }
            MessageBox.Show("¡Datos del CSV cargados al Grid!", "Éxito");
        }
    }
}