using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace _20Numeros
{
    public partial class FormResultados : Form
    {
        public FormResultados(string resultado, List<int> numeros)
        {
            InitializeComponent();

            // Texto com os cálculos
            txtResultados.Text = resultado;

            // ===== Gráfico de Barras (frequência de cada número) =====
            var freq = numeros.GroupBy(n => n)
                              .Select(g => new { Numero = g.Key, Qtde = g.Count() })
                              .OrderBy(x => x.Numero)
                              .ToList();

            chartBarras.Series.Clear();
            Series sBarras = new Series("Frequência")
            {
                ChartType = SeriesChartType.Column,
                ChartArea = "ChartArea1",
                Legend = "Legend1"
            };

            foreach (var f in freq)
                sBarras.Points.AddXY(f.Numero, f.Qtde);

            chartBarras.Series.Add(sBarras);

            // ===== Gráfico de Pizza (soma repetidos x resto) =====
            int somaTotal = numeros.Sum();
            int somaRepetidos = numeros.GroupBy(n => n)
                                       .Where(g => g.Count() > 1)
                                       .Sum(g => g.Key * g.Count());
            int somaOutros = somaTotal - somaRepetidos;

            chartPizza.Series.Clear();
            Series sPizza = new Series("Distribuição")
            {
                ChartType = SeriesChartType.Pie,
                ChartArea = "ChartArea2",
                Legend = "Legend2"
            };

            sPizza.Points.AddXY("Repetidos", somaRepetidos);
            sPizza.Points.AddXY("Outros", somaOutros);

            chartPizza.Series.Add(sPizza);
        }
    }
}
