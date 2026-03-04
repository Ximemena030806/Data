using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using CsvHelper;
using MathNet.Numerics.Statistics;


namespace Datas
{

    public partial class Form1 : Form
    {
        DataTable tablaGlobal = new DataTable();
        public Form1()
        {
            InitializeComponent();
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private string AnalizarCategorica(DataTable dt, string columna)
        {
            var grupos = dt.AsEnumerable()
                .GroupBy(r => r[columna]?.ToString())
                .Select(g => new { Categoria = g.Key, Cantidad = g.Count() })
                .OrderByDescending(g => g.Cantidad)
                .ToList();

            return $"Categorías únicas: {grupos.Count}\r\n" +
                   $"Más frecuente: {grupos.First().Categoria} ({grupos.First().Cantidad})";
        }
        private DataTable CargarCSV(string ruta)
        {
            var dt = new DataTable();

            using (var reader = new StreamReader(ruta))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            using (var dr = new CsvDataReader(csv))
            {
                dt.Load(dr);
            }

            return dt;
        }
        private bool EsNumerica(DataTable dt, string columna)
        {
            var valores = dt.AsEnumerable()
        .Select(r => r[columna]?.ToString())
        .Where(v => !string.IsNullOrWhiteSpace(v));

            return valores.All(v => double.TryParse(v, out _));
        }
        private string AnalizarNumerica(DataTable dt, string columna)
        {
            var valores = dt.AsEnumerable()
        .Where(r => double.TryParse(r[columna]?.ToString(), out _))
        .Select(r => Convert.ToDouble(r[columna]))
        .ToList();

           
            if (valores.Count == 0)
                return "No hay datos numéricos válidos.";

            double media = valores.Mean();
            double mediana = valores.Median();
            double desviacion = valores.StandardDeviation();
            double varianza = valores.Variance();
            double max = valores.Max();
            double min = valores.Min();

            return $"Media: {media:F2}\r\n" +
                   $"Mediana: {mediana:F2}\r\n" +
                   $"Desv. Estándar: {desviacion:F2}\r\n" +
                   $"Varianza: {varianza:F2}\r\n" +
                   $"Máximo: {max}\r\n" +
                   $"Mínimo: {min}";
        }

        private void Graficar(DataTable dt, string columna)
        {
            // ==========================
            // Limpiar charts
            // ==========================
            chartBarras.Series.Clear();
            chartBarras.ChartAreas.Clear();
            chartBarras.ChartAreas.Add(new ChartArea());

            chartPastel.Series.Clear();
            chartPastel.ChartAreas.Clear();
            chartPastel.ChartAreas.Add(new ChartArea());

            // ==========================
            // Fondo y estética general
            // ==========================
            chartBarras.BackColor = Color.FromArgb(245, 245, 245);
            chartPastel.BackColor = Color.FromArgb(245, 245, 245);

            chartBarras.ChartAreas[0].Position = new ElementPosition(5, 10, 90, 85);
            chartPastel.ChartAreas[0].Position = new ElementPosition(5, 5, 90, 90);

            chartBarras.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            chartPastel.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            chartBarras.ChartAreas[0].AxisX.LabelStyle.Angle = -45;
            chartBarras.ChartAreas[0].AxisX.LabelStyle.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            chartBarras.ChartAreas[0].AxisY.LabelStyle.Font = new Font("Segoe UI", 9, FontStyle.Regular);

            // ==========================
            // Colores combinados suaves
            // ==========================
            Color[] colores = new Color[]
            {
        Color.FromArgb(102, 178, 255),
        Color.FromArgb(255, 153, 102),
        Color.FromArgb(102, 255, 178),
        Color.FromArgb(255, 102, 178),
        Color.FromArgb(178, 102, 255),
        Color.FromArgb(255, 255, 102),
        Color.FromArgb(102, 255, 255),
        Color.FromArgb(255, 178, 102)
            };

            // ==========================
            // Determinar si columna es numérica
            // ==========================
            bool esNumerica = EsNumerica(dt, columna);

            // ==========================
            // Agrupar datos según tipo
            // ==========================
            List<(string Categoria, double Cantidad)> grupos;

            if (esNumerica)
            {
                var valores = dt.AsEnumerable()
                    .Where(r => double.TryParse(r[columna]?.ToString(), out _))
                    .Select(r => Convert.ToDouble(r[columna]))
                    .OrderByDescending(x => x)
                    .Take(8)
                    .ToList();

                grupos = valores.Select(v => (v.ToString(), v)).ToList();
            }
            else
            {
                grupos = dt.AsEnumerable()
                    .Where(r => !string.IsNullOrWhiteSpace(r[columna]?.ToString()))
                    .GroupBy(r => r[columna].ToString().Trim())
                    .Select(g => (Categoria: g.Key, Cantidad: (double)g.Count()))
                    .OrderByDescending(g => g.Cantidad)
                    .Take(8)
                    .ToList();
            }
            // ==========================
            // GRÁFICA DE BARRAS PLANAS
            // ==========================
            Series serieBarras = new Series();
            serieBarras.ChartType = SeriesChartType.Column;

            serieBarras.IsValueShownAsLabel = true;
            serieBarras.LabelForeColor = Color.Black;
            // CORRECCIÓN: Eliminamos "#VALY" de LabelFormat
            serieBarras.LabelFormat = "0"; // Muestra solo el número entero
            serieBarras["BarLabelStyle"] = "Top";
            serieBarras["PixelPointWidth"] = "30";

            for (int i = 0; i < grupos.Count; i++)
            {
                serieBarras.Points.AddXY(grupos[i].Categoria, grupos[i].Cantidad);
                serieBarras.Points[i].Color = colores[i % colores.Length];
            }
            chartBarras.Series.Add(serieBarras);

            // ==========================
            // GRÁFICA DE PASTEL
            // ==========================
            Series seriePastel = new Series();
            seriePastel.ChartType = SeriesChartType.Pie;
            seriePastel.IsValueShownAsLabel = true;
            seriePastel.LabelForeColor = Color.Black;

            // CORRECCIÓN: 
            // 1. Usamos .Label para combinar el nombre (#VALX) y el valor (#VALY)
            seriePastel.Label = "#VALX: #VALY";

            // 2. Quitamos "P0" para evitar el error del 600%
            seriePastel.LabelFormat = "0";

            // 3. (Opcional) Si quieres que las etiquetas salgan fuera para que no se amontonen:
            seriePastel["PieLabelStyle"] = "Outside";

            for (int i = 0; i < grupos.Count; i++)
            {
                seriePastel.Points.AddXY(grupos[i].Categoria, grupos[i].Cantidad);
                seriePastel.Points[i].Color = colores[i % colores.Length];
            }
            chartPastel.Series.Add(seriePastel);

            // ==========================
            // Bordes sutiles
            // ==========================
            chartBarras.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
            chartPastel.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
        }



        private void btnCargar_Click(object sender, EventArgs e)
        {

            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "CSV Files|*.csv";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                tablaGlobal = CargarCSV(ofd.FileName);
                dataGridView1.DataSource = tablaGlobal;

                cmbColumnas.Items.Clear();
                foreach (DataColumn col in tablaGlobal.Columns)
                    cmbColumnas.Items.Add(col.ColumnName);

                lblInfo.Text = $"Registros: {tablaGlobal.Rows.Count} | Columnas: {tablaGlobal.Columns.Count}";
            }
        }

        private void btnAnalizar_Click(object sender, EventArgs e)
        {
            if (cmbColumnas.SelectedItem == null) return;

            string columna = cmbColumnas.SelectedItem.ToString();

            // ANALIZA
            if (EsNumerica(tablaGlobal, columna))
                txtEstadisticas.Text = AnalizarNumerica(tablaGlobal, columna);
            else
                txtEstadisticas.Text = AnalizarCategorica(tablaGlobal, columna);

            // GRAFICA
            Graficar(tablaGlobal, columna);

        }
    }
}
