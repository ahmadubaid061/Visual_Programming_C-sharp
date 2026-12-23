using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentRecordManagement
{
    public partial class Form1 : Form
    {
        DBAccess access = new DBAccess();
        public Form1()
        {
            InitializeComponent();
            dataGridView1.Visible = false;
            BtnDisplay.Text = "Show All";
        }
        private void LoadGrid()
        {
            try
            {
                DataTable table = new DataTable();
                access.readDatathroughAdapter(
                    "SELECT StudentID, Name, Program, Semester, Email FROM Students ORDER BY StudentID",
                    table);
                dataGridView1.DataSource = table;
                dataGridView1.Visible = true;
                BtnDisplay.Text = "Hide";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load records: " + ex.Message);
            }

        }

        private void ClearForm()
        {
            idfield.Clear();
            namefield.Clear();
            programfield.Clear();
            emailfield.Clear();
            semesterfield.SelectedIndex = -1;
            idfield.ReadOnly = false;
            idfield.Focus();
        }

        private bool RecordExists(string sql, params SqlParameter[] parameters)
        {
            SqlCommand cmd = new SqlCommand(sql);
            cmd.Parameters.AddRange(parameters);
            DataTable table = new DataTable();
            access.readWithCommand(cmd, table);
            return table.Rows.Count > 0;
        }

        private bool ValidateInputs(out int id, out string name, out string program,
                                    out int semester, out string email)
        {
            id = 0;
            semester = 0;
            name = namefield.Text.Trim();
            program = programfield.Text.Trim();
            email = emailfield.Text.Trim();

            if (!int.TryParse(idfield.Text.Trim(), out id) || id <= 0)
            {
                MessageBox.Show("Student ID is required and must be a positive whole number.",
                    "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (name == "")
            {
                MessageBox.Show("Name is required.", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (name.Length > 100)
            {
                MessageBox.Show("Name must be 100 characters or fewer.", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (program == "")
            {
                MessageBox.Show("Program is required.", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (program.Length > 50)
            {
                MessageBox.Show("Program must be 50 characters or fewer.", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (semesterfield.SelectedItem == null ||
                !int.TryParse(semesterfield.SelectedItem.ToString(), out semester) ||
                semester < 1 || semester > 8)
            {
                MessageBox.Show("Please select a semester between 1 and 8.", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (email == "")
            {
                MessageBox.Show("Email is required.", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (email.Length > 100)
            {
                MessageBox.Show("Email must be 100 characters or fewer.", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            try
            {
                MailAddress m = new MailAddress(email);
                if (m.Address != email) throw new FormatException();
            }
            catch
            {
                MessageBox.Show("Please enter a valid email address.", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }


        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            int id, semester;
            string name, program, email;

            if (!ValidateInputs(out id, out name, out program, out semester, out email))
                return;

            try
            {
                if (RecordExists("SELECT 1 FROM Students WHERE StudentID = @id",
                        new SqlParameter("@id", id)))
                {
                    MessageBox.Show("A student with this ID already exists.", "Duplicate ID",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (RecordExists("SELECT 1 FROM Students WHERE Email = @email",
                        new SqlParameter("@email", email)))
                {
                    MessageBox.Show("This email is already used by another student.", "Duplicate Email",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Students (StudentID, Name, Program, Semester, Email) " +
                    "VALUES (@id, @name, @program, @semester, @email)");
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@program", program);
                cmd.Parameters.AddWithValue("@semester", semester);
                cmd.Parameters.AddWithValue("@email", email);

                if (access.executeQuery(cmd) == 1)
                {
                    MessageBox.Show("Student added successfully!");
                    ClearForm();
                    LoadGrid();
                }
                else
                {
                    MessageBox.Show("The student could not be added.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(idfield.Text.Trim(), out id) || id <= 0)
            {
                MessageBox.Show("Enter a valid Student ID to search.", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT StudentID, Name, Program, Semester, Email FROM Students WHERE StudentID = @id");
                cmd.Parameters.AddWithValue("@id", id);

                DataTable table = new DataTable();
                access.readWithCommand(cmd, table);

                if (table.Rows.Count == 0)
                {
                    MessageBox.Show("No student found with ID " + id + ".", "Not Found",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                DataRow row = table.Rows[0];
                idfield.Text = row["StudentID"].ToString();
                namefield.Text = row["Name"].ToString();
                programfield.Text = row["Program"].ToString();
                emailfield.Text = row["Email"].ToString();
                semesterfield.SelectedItem = Convert.ToInt32(row["Semester"]);

                idfield.ReadOnly = true;   // the ID of a loaded record cannot be changed
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            int id, semester;
            string name, program, email;

            if (!ValidateInputs(out id, out name, out program, out semester, out email))
                return;

            try
            {
                if (!RecordExists("SELECT 1 FROM Students WHERE StudentID = @id",
                        new SqlParameter("@id", id)))
                {
                    MessageBox.Show("No student with this ID exists. Use Search first.", "Not Found",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (RecordExists("SELECT 1 FROM Students WHERE Email = @email AND StudentID <> @id",
                        new SqlParameter("@email", email),
                        new SqlParameter("@id", id)))
                {
                    MessageBox.Show("This email is already used by another student.", "Duplicate Email",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                SqlCommand cmd = new SqlCommand(
                    "UPDATE Students SET Name = @name, Program = @program, " +
                    "Semester = @semester, Email = @email WHERE StudentID = @id");
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@program", program);
                cmd.Parameters.AddWithValue("@semester", semester);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@id", id);

                if (access.executeQuery(cmd) == 1)
                {
                    MessageBox.Show("Student updated successfully!");
                    ClearForm();
                    LoadGrid();
                }
                else
                {
                    MessageBox.Show("The student could not be updated.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(idfield.Text.Trim(), out id) || id <= 0)
            {
                MessageBox.Show("Enter or search for a valid Student ID to delete.", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete student " + id + "?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Students WHERE StudentID = @id");
                cmd.Parameters.AddWithValue("@id", id);

                if (access.executeQuery(cmd) == 1)
                {
                    MessageBox.Show("Student deleted successfully!");
                    ClearForm();
                    LoadGrid();
                }
                else
                {
                    MessageBox.Show("No student found with ID " + id + ".", "Not Found",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void BtnDisplay_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Visible)
            {
                dataGridView1.Visible = false;
                BtnDisplay.Text = "Show All";
            }
            else
            {
                LoadGrid();
            }


        }
    }
}
