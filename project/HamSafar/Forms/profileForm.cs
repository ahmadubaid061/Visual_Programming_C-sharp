using HamSafar.Classes;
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

namespace HamSafar.Forms
{
    public partial class profileForm : Form
    {
        public profileForm()
        {
            InitializeComponent();
        }

        private void txtConfirmPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void profileForm_Load(object sender, EventArgs e)
        {
            try
            {
                var user = Database.GetUser(Session.UserId).Rows[0];
                txtName.Text = user["Name"].ToString();
                txtPhone.Text = user["Phone"].ToString();
            }
            catch (SqlException ex) { MessageBox.Show("Database error: " + ex.Message); }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtName.Text.Trim() == "" || txtPhone.Text.Trim() == "")
            {
                MessageBox.Show("Name and phone are required.");
                return;
            }
            try
            {
                Database.UpdateProfile(Session.UserId, txtName.Text.Trim(),
                                       txtPhone.Text.Trim(), txtNewPassword.Text);
                Session.Name = txtName.Text.Trim();
                txtNewPassword.Clear();
                MessageBox.Show("Profile updated.");
            }
            catch (SqlException ex) { MessageBox.Show("Database error: " + ex.Message); }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
