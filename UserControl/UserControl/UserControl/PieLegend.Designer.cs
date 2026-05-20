namespace UserControlApp
{
    partial class PieLegend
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.PieLChart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.PieLChart)).BeginInit();
            this.SuspendLayout();
            // 
            // PieLChart
            // 
            this.PieLChart.BackColor = System.Drawing.SystemColors.ActiveCaption;
            chartArea1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            chartArea1.Name = "ChartArea1";
            this.PieLChart.ChartAreas.Add(chartArea1);
            legend1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            legend1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            legend1.IsTextAutoFit = false;
            legend1.Name = "Legend1";
            legend1.Title = "Legend";
            legend1.TitleAlignment = System.Drawing.StringAlignment.Near;
            legend1.TitleFont = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.PieLChart.Legends.Add(legend1);
            this.PieLChart.Location = new System.Drawing.Point(0, 0);
            this.PieLChart.Name = "PieLChart";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series1.Label = "#AXISLABEL\\n#PERCENT";
            series1.Legend = "Legend1";
            series1.LegendText = "#AXISLABEL - #PERCENT";
            series1.Name = "Pie";
            this.PieLChart.Series.Add(series1);
            this.PieLChart.Size = new System.Drawing.Size(450, 228);
            this.PieLChart.TabIndex = 5;
            this.PieLChart.Text = "chart1";
            // 
            // PieLegend
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.PieLChart);
            this.Name = "PieLegend";
            this.Size = new System.Drawing.Size(453, 226);
            ((System.ComponentModel.ISupportInitialize)(this.PieLChart)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart PieLChart;
    }
}
