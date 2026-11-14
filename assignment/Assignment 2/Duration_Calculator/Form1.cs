using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Duration_Calculator
{
    public partial class Form1 : Form
    {
        public void ConvertDuration(int totalSeconds)
        {
            int hours = totalSeconds / 3600;
            int remaining = totalSeconds % 3600;
            int minutes = remaining / 60;
            int seconds = remaining % 60;

            hoursBox.Text = hours.ToString();
            minutesBox.Text= minutes.ToString();
            secondsBox.Text= seconds.ToString();
        }

        public Form1()
        {
            InitializeComponent();
        }

        private void convert_Btn_Click(object sender, EventArgs e)
        {
            if (int.TryParse(input.Text, out int value) && value >= 0) {
                ConvertDuration(value);
            }
            else
            {
                convert_Btn.Text = "Invalid Input!";
            }
        }

        private void resetButton_Click(object sender, EventArgs e)
        {
            input.Clear();
            hoursBox.Clear();
            minutesBox.Clear();
            secondsBox.Clear();
            convert_Btn.Text = "Convert";
        }
    }
}
