using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace UserControlApp
{
    public partial class Update : Form
    {
        public double UpdatedPrice { get; private set; }
        public string UpdatedName { get; set; }
        public Update(string Name, double Price)
        {
            InitializeComponent();
            txtNameUpdate.Text = Name;
            txtPriceUpdate.Text = Price.ToString();
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtPriceUpdate.Text, out double price))
            {
                UpdatedName = txtNameUpdate.Text;
                UpdatedPrice = price;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else { MessageBox.Show("Giá không hợp lệ"); }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
