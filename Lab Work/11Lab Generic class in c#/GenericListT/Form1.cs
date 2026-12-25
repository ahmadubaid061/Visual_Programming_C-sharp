using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace GenericListT
{
    public partial class Form1 : Form
    {
        private SortedList<int, string> students = new SortedList<int, string>();

        public Form1()
        {
            InitializeComponent();
            SetupGrid();
            RunTask();
        }

        private void RunTask()
        {
  
            AddStudents();
            DisplayList("After adding all values");

            students.Remove(73);
            DisplayList("After removing key 73 (by key)");

            int index = students.IndexOfKey(76);
            students.RemoveAt(index);
            DisplayList("After removing key 76 (by index " + index + ")");

            students.TrimExcess();
            DisplayList("After trimming the list");
        }

        private void AddStudents()
        {
            students.Add(70, "Sara");
            students.Add(71, "Ahmed");
            students.Add(72, "Zara");
            students.Add(73, "Ali");
            students.Add(74, "Kiran");
            students.Add(75, "sara");
            students.Add(76, "Ali");
            students.Add(77, "");       
            students.Add(78, "Kamran");
            students.Add(79, "Akbar");
            students.Add(80, "Ahad");
        }

        // Creates the columns of the grid
        private void SetupGrid()
        {
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add("colIndex", "Index");
            dataGridView1.Columns.Add("colKey", "Key");
            dataGridView1.Columns.Add("colByIndex", "Value (by Index)");
            dataGridView1.Columns.Add("colByKey", "Value (by Key)");

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.RowHeadersVisible = false;

           
        }

        // Adds a heading row, then one row for every item in the list
        private void DisplayList(string title)
        {
            string heading = title + "  |  Count: " + students.Count
                             + ", Capacity: " + students.Capacity;

            int headingRow = dataGridView1.Rows.Add("", "", heading, "");
            dataGridView1.Rows[headingRow].DefaultCellStyle.BackColor = Color.LightSteelBlue;

            for (int i = 0; i < students.Count; i++)
            {
                int key = students.Keys[i];

                string valueByIndex = students.Values[i];   
                string valueByKey = students[key];          

                dataGridView1.Rows.Add(i, key, valueByIndex, valueByKey);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}