using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Archivos_CSV
{
    public partial class Form1 : Form
    {
        ManejadorCSV logicCSV = new ManejadorCSV();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCargarPrueba_Click(object sender, EventArgs e)
        {
            List<Registro> datosPrueba = new List<Registro>
        {
            new Registro { ID = "1", Nombre = "Laptop HP Victus", Categoria = "Computo", Precio = "15000" },
            new Registro { ID = "2", Nombre = "Kit Desarmadores, Truper", Categoria = "Herramientas", Precio = "350" }
        };
            dgvDatos.DataSource = datosPrueba;
        }

        private void btnExportarCSV_Click(object sender, EventArgs e)
        {
            logicCSV.ExportarGridACSV(dgvDatos);
        }

        private void btnImportarCSV_Click(object sender, EventArgs e)
        {
            dgvDatos.DataSource = null;
            logicCSV.ImportarCSVAGrid(dgvDatos);
        }
    }
}