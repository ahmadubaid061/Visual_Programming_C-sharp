using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using joinQUery_dataFromDatabase;

namespace NotificationSystem
{
    public partial class Form1 : Form
    {
        public delegate void Notify(string message);

        public event Notify NotificationSent;

        private readonly DBAccess db = new DBAccess();

        private readonly List<Student> students = new List<Student>();

        private readonly ArrayList regNumbers = new ArrayList();

        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                DataTable table = new DataTable();
                db.readDatathroughAdapter(
                    "SELECT StudentName, RegNo, Batch, Semester FROM students", table);

                dataGridView1.DataSource = table;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                foreach (DataRow row in table.Rows)
                {
                    Student student = new Student(row["StudentName"].ToString().Trim(), listBox1);

                    students.Add(student);
                    regNumbers.Add(row["RegNo"].ToString().Trim());

                    NotificationSent += student.ReceiveNotification;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load students: " + ex.Message);
            }
            finally
            {
                db.closeConn();
            }
        }

      

        private void btnsend_Click_1(object sender, EventArgs e)
        {
            listBox1.Items.Clear();

            NotificationSent?.Invoke("Exams are near");
        }
    }

    internal class Student
    {
        private readonly string name;
        private readonly ListBox output;

        public Student(string name, ListBox output)
        {
            this.name = name;
            this.output = output;
        }

        public void ReceiveNotification(string message)
        {
            string firstName = name.Split(' ')[0];
            output.Items.Add($"Notification sent to {firstName}: {message}");
        }
    }
}