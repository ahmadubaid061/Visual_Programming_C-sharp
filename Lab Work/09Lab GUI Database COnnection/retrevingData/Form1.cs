using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace retrevingData
{
    public partial class Form1 : Form
    {
        DBAccesscs access=new DBAccesscs();
        public Form1()
        {
            InitializeComponent();
        }

        private void BtnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                access.createConn();
                MessageBox.Show("Connected to the database successfully!");
                BtnJoin.Enabled = true;
                BtnInner.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connection failed: " + ex.Message);
            }
        }

        private void BtnJoin_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable table = new DataTable();
                access.readDatathroughAdapter(
                    "SELECT s.StudentID, s.Name, s.Age, d.DepName " +
                    "FROM students s INNER JOIN departments d ON s.DepID = d.DepID", table);
                dataGridView1.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnInner_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable table = new DataTable();
                access.readDatathroughAdapter(
                    "SELECT * FROM students WHERE DepID IN " +
                    "(SELECT DepID FROM departments WHERE DepName LIKE '%Science%')", table);
                dataGridView1.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
