using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace int_vs_double
{
    public partial class Form1 : Form
    {
        public void CalculateBill(int quantity,double price)
        {
            result1.Text = (quantity * price).ToString();
        }
        public void CalculateBill2(int quantity,double price) {
            result2.Text = (quantity * (int)price).ToString();  //parsed double to int
        }

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
            if (int.TryParse(intValue.Text, out int num) && double.TryParse(doubleValue.Text, out double price)) {
               int quantity= num;
               double unit_price = price;
                CalculateBill(quantity, unit_price);
                CalculateBill2(quantity, unit_price);
            }
            else
            {
                result1.Text = "invalid input";
                result2.Text = "invalid input";
            }
        }

        private void resetBtn_Click(object sender, EventArgs e)
        {
            intValue.Clear();
            doubleValue.Clear();
            result1.Clear();
            result2.Clear();
        }
    }
}
