using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using HamSafar.Classes;

namespace HamSafar.Forms
{
    public partial class registerForm : Form
    {
        public registerForm()
        {
            InitializeComponent();
        }

        private void registerForm_Load(object sender, EventArgs e)
        {

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();

            if (name == "" || email == "" || phone == "" || txtPassword.Text == "")
            {
                MessageBox.Show("Fill in all fields.");
                return;
            }
            if (!email.Contains("@"))
            {
                MessageBox.Show("Enter a valid email.");
                return;
            }
            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }

            try
            {
                if (!Database.Register(name, email, phone, txtPassword.Text))
                {
                    MessageBox.Show("This email is already registered.");
                    return;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
                return;
            }

            MessageBox.Show("Account created. Please log in.");
            Close();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
