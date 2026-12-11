using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace joinQUery_dataFromDatabase
{
    public partial class Form1 : Form
    {
        DBAccess access=new DBAccess();
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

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
                    "FROM Students s INNER JOIN Departments d ON s.DepID = d.DepID", table);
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
                    "SELECT * FROM Students WHERE DepID IN " +
                    "(SELECT DepID FROM Departments WHERE DepName LIKE '%Science%')", table);
                dataGridView1.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("BOW!");
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
