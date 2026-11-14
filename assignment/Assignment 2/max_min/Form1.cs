using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace max_min
{
    public partial class Form1 : Form
    {
        List<int> values = new List<int>();
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void MaxBtn_Click(object sender, EventArgs e)
        {
            if (validate_form())
            {
                int max = values.Max();
                Result.Text= max.ToString();
            }
            
        }

        public bool validate_form()
        {
            //add values to list if they are integer numbers

            if (int.TryParse(textBox1.Text, out int value) && int.TryParse(textBox2.Text, out int value2) && int.TryParse(textBox3.Text, out int value3))
            {
                values.Add(value);
                values.Add(value2);
                values.Add(value3);
                return true;
            }
            else
            {
                Result.Text = "Please provide Integer Value";
                return false;
            }
        }

        private void MinBtn_Click(object sender, EventArgs e)
        {
            if (validate_form())
            {
                int min = values.Min();
                Result.Text= min.ToString();

            }
        }

        private void AveBtn_Click(object sender, EventArgs e)
        {
            double average = values.Average();
            Result.Text= average.ToString();
        }

        private void ResetBtn_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            Result.Text = "OUTPUT:";
        }
    }
}
