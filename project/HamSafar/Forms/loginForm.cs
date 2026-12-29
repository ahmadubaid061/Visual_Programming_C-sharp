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
    public partial class loginForm : Form
    {
        public loginForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtEmail.Text.Trim() == "" || txtPassword.Text == "")
            {
                MessageBox.Show("Enter your email and password.");
                return;
            }

            try
            {
                if (!Database.Login(txtEmail.Text.Trim(), txtPassword.Text))
                {
                    MessageBox.Show("Wrong email or password.");
                    return;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
                return;
            }

            Form next;
            if (Session.Role == "Admin") next = new manageVehiclesForm();
            else next = new dashboardForm();

            txtPassword.Clear();
            Hide();
            next.ShowDialog();
            Show();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            Hide();
            new registerForm().ShowDialog();
            Show();
        }
    }
}
