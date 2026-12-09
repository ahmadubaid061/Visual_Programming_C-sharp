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

namespace signup
{
    public partial class Form1 : Form
    {
        DBAccess access = new DBAccess();
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnsubmit_Click(object sender, EventArgs e)
        {
            String fname=fnamefield.Text;
            String lname=lnamefield.Text;
            String email=emailfield.Text;
            String password=passwordfield.Text;
            String confirmation=confirmfield.Text;
            bool ischecked = checkBox1.Checked;

            if (ischecked) {
                if (fname == "")
                {
                    MessageBox.Show("First Name is Required!","Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (lname == "")
                {
                    MessageBox.Show("Last Name is Required!", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (email == "")
                {
                    MessageBox.Show("Email is Required!", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (password == "")
                {
                    MessageBox.Show("Password is Required!", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (confirmation!= password)
                {
                    MessageBox.Show("Confirmation must be same as Password", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    SqlCommand insertcommand = new SqlCommand("insert into users(FirtName,LastName,Email,Password) values(@firstname,@lastname,@email,@password)");
                    insertcommand.Parameters.AddWithValue("@firstname", fname);
                    insertcommand.Parameters.AddWithValue("@lastname", lname);
                    insertcommand.Parameters.AddWithValue("@email", email);
                    insertcommand.Parameters.AddWithValue("@password", password);


                    int row = access.executeQuery(insertcommand);
                    if (row == 1)
                    {
                        MessageBox.Show("Account Created Successfully!");
                        this.Hide();
                        SignIn login = new SignIn();
                        login.Show();
                    }
                    else
                    {
                        MessageBox.Show("Something went Wrong!!!");
                    }
                }

            }
            else
            {
                MessageBox.Show("Please Check The Privacy Licence!");
            }
        }

        private void lnamefield_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
