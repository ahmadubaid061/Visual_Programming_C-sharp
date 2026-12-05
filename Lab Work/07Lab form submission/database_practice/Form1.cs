using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace database_practice
{
    public partial class Form1 : Form
    {
        // Connection string for LocalDB
        private readonly string connString =@"Data Source=DESKTOP-S0H5V33;Initial Catalog=practice;Integrated Security=True;TrustServerCertificate=True";
        public Form1()
        {
            InitializeComponent();
        }

        // Runs when the form opens: show all records
        private void Form1_Load(object sender, EventArgs e)
        {
            LoadAll();
        }

        // Fills the grid with a query result
        private void FillGrid(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                adapter.SelectCommand.Parameters.AddRange(parameters);
                DataTable table = new DataTable();
                adapter.Fill(table);
                dataGridView1.DataSource = table;
            }
        }

        private void LoadAll()
        {
            FillGrid("SELECT Id, Name, Department FROM Employees");
        }
        private int RunNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddRange(parameters);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
        private void ClearFields()
        {
            idfield.Clear();
            namefield.Clear();
            depfield.Clear();
        }

    
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(idfield.Text, out int id))
            {
                MessageBox.Show("Please enter a valid numeric ID.");
                return;
            }
            try
            {
                RunNonQuery(
                    "INSERT INTO Employees (Id, Name, Department) VALUES (@id, @name, @dept)",
                    new SqlParameter("@id", id),
                    new SqlParameter("@name", namefield.Text),
                    new SqlParameter("@dept", depfield.Text));
                MessageBox.Show("Record added.");
                ClearFields();
                LoadAll();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not add record: " + ex.Message);
            }

        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(idfield.Text, out int id))
            {
                MessageBox.Show("Enter the ID of the record to remove.");
                return;
            }
            int rows = RunNonQuery("DELETE FROM Employees WHERE Id = @id",
                                   new SqlParameter("@id", id));
            MessageBox.Show(rows > 0 ? "Record removed." : "No record with that ID.");
            ClearFields();
            LoadAll();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(idfield.Text, out int id))
            {
                MessageBox.Show("Enter the ID of the record to update.");
                return;
            }
            int rows = RunNonQuery(
                "UPDATE Employees SET Name = @name, Department = @dept WHERE Id = @id",
                new SqlParameter("@id", id),
                new SqlParameter("@name", namefield.Text),
                new SqlParameter("@dept", depfield.Text));
            MessageBox.Show(rows > 0 ? "Record updated." : "No record with that ID.");
            ClearFields();
            LoadAll();

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (int.TryParse(idfield.Text, out int id))
            {
                // Search by ID
                FillGrid("SELECT Id, Name, Department FROM Employees WHERE Id = @id",
                         new SqlParameter("@id", id));
            }
            else if (!string.IsNullOrWhiteSpace(namefield.Text))
            {
                // No ID given: search by name
                FillGrid("SELECT Id, Name, Department FROM Employees WHERE Name LIKE @name",
                         new SqlParameter("@name", "%" + namefield.Text + "%"));
            }
            else
            {
                MessageBox.Show("Enter an ID or a Name to search.");
                return;
            }

            if (dataGridView1.Rows.Count == 0)
                MessageBox.Show("No matching record found.");
        }
    }
}
