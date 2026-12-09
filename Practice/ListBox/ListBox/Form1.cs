using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ListBox
{
    public partial class Form1 : Form
    {
        private DataTable dtCOurses=new DataTable();
        private DataTable SelectedCOurses = new DataTable();
        public Form1()
        {
            InitializeComponent();
            filldtCourses();
            fillSelected();
            ListBox1.DataSource = dtCOurses;
            ListBox1.DisplayMember = "CourseName";
            ListBox2.DataSource = SelectedCOurses;
            ListBox2.DisplayMember = "CourseName";
        }
        
        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (ListBox1.Items.Count > 0)
            {
                SelectedCOurses.ImportRow(dtCOurses.Rows[ListBox1.SelectedIndex]);
                dtCOurses.Rows[ListBox1.SelectedIndex].Delete();
            }
        }
        private void filldtCourses()
        {
            dtCOurses.Columns.Add("CourseID",typeof(int));
            dtCOurses.Columns.Add("COurseName");
            dtCOurses.Columns.Add("CourseDuration");


            dtCOurses.Rows.Add(1, "SDA", "16 weeks");
            dtCOurses.Rows.Add(2, "SADev", "18 weeks");
            dtCOurses.Rows.Add(3, "Maths", "10 weeks");
            dtCOurses.Rows.Add(4, "VP", "4 months");
            dtCOurses.Rows.Add(5,"DAA","5 months");

        }

        private void fillSelected()
        {
            SelectedCOurses.Columns.Add("CourseID", typeof(int));
            SelectedCOurses.Columns.Add("COurseName");
            SelectedCOurses.Columns.Add("CourseDuration");
        }

        
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (ListBox2.Items.Count > 0)
            {
                dtCOurses.ImportRow(SelectedCOurses.Rows[ListBox2.SelectedIndex]);
                SelectedCOurses.Rows[ListBox2.SelectedIndex].Delete();
            }
            
        }

        private void BtnAddAll_Click(object sender, EventArgs e)
        {
           
            if (ListBox1.Items.Count > 0) {
                int count = dtCOurses.Rows.Count;
                for (int i = count - 1; i >= 0; i--)
                {
                    SelectedCOurses.ImportRow(dtCOurses.Rows[i]);
                    dtCOurses.Rows[i].Delete();
                }
            }
        }

        private void BtnDeleteAll_Click(object sender, EventArgs e)
        {
            if (ListBox2.Items.Count > 0)
            {
                int count = SelectedCOurses.Rows.Count;
                for (int i = count - 1; i >= 0; i--)
                {
                    dtCOurses.ImportRow(SelectedCOurses.Rows[i]);
                    SelectedCOurses.Rows[i].Delete();
                }
            }
        }

        private void btnFinalize_Click(object sender, EventArgs e)
        {
            if (SelectedCOurses != null)
            {
                DialogResult dialog=MessageBox.Show("Are you sure!","Confirmation",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
                if (dialog == DialogResult.Yes) {
                    dataGridView1.DataSource = SelectedCOurses;
                    dataGridView1.Enabled = false;
                    dataGridView1.RowHeadersVisible = false;
                    dataGridView1.Columns["CourseID"].Visible = false;

                }
            }
            

        }
    }
}
