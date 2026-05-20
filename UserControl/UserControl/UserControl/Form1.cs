using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Xml.Linq;

namespace UserControlApp
{
    public partial class StockChart : Form
    {
        List<Stock> myStocks = new List<Stock>();
        Color selectedColor = Color.White;
        public StockChart()
        {
            InitializeComponent();
        }
        private void UpdateUI()
        {
            lvwStocks.Items.Clear();
            foreach (var stock in myStocks)
            {
                ListViewItem item = new ListViewItem(stock.Name);
                item.SubItems.Add(stock.Price.ToString());
                item.Tag = stock;
                lvwStocks.Items.Add(item);
            }
            pieLengend1.DrawChart(myStocks);
        }

        private void btnSetColor_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                selectedColor = colorDialog1.Color;
                btnSetColor.BackColor = selectedColor;
            }
        }

        private void btnAddStock_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtName.Text) && double.TryParse(txtPrice.Text, out double price))
            {
                myStocks.Add(new Stock(txtName.Text, price, selectedColor));
                UpdateUI();
                txtName.Clear(); txtPrice.Clear(); btnSetColor.BackColor = SystemColors.Control;
            }
            else { MessageBox.Show("Hãy nhập đúng thông tin"); }
        }

        private void removeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (lvwStocks.SelectedItems.Count > 0)
            {
                Stock selectedStock = (Stock)lvwStocks.SelectedItems[0].Tag;
                myStocks.Remove(selectedStock);
                UpdateUI();
            }
        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (lvwStocks.SelectedItems.Count > 0)
            {
                Stock selectedStock = (Stock)lvwStocks.SelectedItems[0].Tag;
                Update frm = new Update(selectedStock.Name, selectedStock.Price);

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    selectedStock.Name = frm.UpdatedName;

                    selectedStock.Price = frm.UpdatedPrice; 
                    UpdateUI();
                }
            }
        }
    }
}
