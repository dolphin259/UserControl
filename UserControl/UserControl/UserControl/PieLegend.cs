using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace UserControlApp
{
    public partial class PieLegend : UserControl
    {
        public PieLegend()
        {
            InitializeComponent();
        }
        public void DrawChart(List<Stock> stocks)
        {
            var series = PieLChart.Series[0];
            series.Points.Clear();

            foreach (var stock in stocks)
            {
                int index = series.Points.AddXY(stock.Name, stock.Price);
                series.Points[index].Color = stock.StockColor;
            }
        }
    }
}
