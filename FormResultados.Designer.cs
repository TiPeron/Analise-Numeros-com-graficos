namespace _20Numeros
{
    partial class FormResultados
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtResultados;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartBarras;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartPizza;

        private void InitializeComponent()
        {
            this.txtResultados = new System.Windows.Forms.TextBox();
            this.chartBarras = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartPizza = new System.Windows.Forms.DataVisualization.Charting.Chart();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            ((System.ComponentModel.ISupportInitialize)(this.chartBarras)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartPizza)).BeginInit();
            this.SuspendLayout();
            // 
            // txtResultados
            // 
            this.txtResultados.Location = new System.Drawing.Point(20, 350);
            this.txtResultados.Multiline = true;
            this.txtResultados.Name = "txtResultados";
            this.txtResultados.ReadOnly = true;
            this.txtResultados.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtResultados.Size = new System.Drawing.Size(730, 200);
            this.txtResultados.TabIndex = 0;
            // 
            // chartBarras
            // 
            chartArea1.Name = "ChartArea1";
            this.chartBarras.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartBarras.Legends.Add(legend1);
            this.chartBarras.Location = new System.Drawing.Point(20, 20);
            this.chartBarras.Name = "chartBarras";
            this.chartBarras.Size = new System.Drawing.Size(350, 300);
            this.chartBarras.TabIndex = 1;
            this.chartBarras.Text = "chartBarras";
            // 
            // chartPizza
            // 
            chartArea2.Name = "ChartArea2";
            this.chartPizza.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend2";
            this.chartPizza.Legends.Add(legend2);
            this.chartPizza.Location = new System.Drawing.Point(400, 20);
            this.chartPizza.Name = "chartPizza";
            this.chartPizza.Size = new System.Drawing.Size(350, 300);
            this.chartPizza.TabIndex = 2;
            this.chartPizza.Text = "chartPizza";
            // 
            // FormResultados
            // 
            this.ClientSize = new System.Drawing.Size(784, 561);
            this.Controls.Add(this.chartPizza);
            this.Controls.Add(this.chartBarras);
            this.Controls.Add(this.txtResultados);
            this.Name = "FormResultados";
            this.Text = "Resultados";
            ((System.ComponentModel.ISupportInitialize)(this.chartBarras)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartPizza)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
