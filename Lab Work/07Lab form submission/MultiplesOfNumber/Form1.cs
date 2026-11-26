using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MultiplesOfNumber
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }

        private void submit_btn_Click(object sender, EventArgs e)
        {
            int num1 = int.Parse(value1.Text);
            int num2 = int.Parse(value2.Text);
            int num3 = int.Parse(value3.Text);

            if (num1 <= 0||num2<=0 || num3<=0)
            {
                throw new Exception("value must be positive");
            }

            for(int i=num1; i <= num2; i++)
            {
                output.Items.Add($"{i} times {num3} = {i * num3}");
            }

        }

        private void Reset_Click(object sender, EventArgs e)
        {
            value1.Clear();
            value2.Clear();
            value3.Clear();
            output.Items.Clear(); 
        }
    }
}
