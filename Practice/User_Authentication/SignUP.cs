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

namespace User_Authentication
{
    public partial class SignUp : Form
    {
        DBAccess dbAccess=new DBAccess();

        
        public SignUp()
        {
            InitializeComponent();
        }

        private void SignUp_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            String username=namefield.Text;
            String password=passwordfield.Text;
            String email=emailfield.Text;
            String country=countryfield.Text;
            if (username == "")
            {
                MessageBox.Show("Please Enter Name!");
            }
            else if (email == "")
            {
                MessageBox.Show("Please Enter Email!");
            }
            else if (password == "")
            {
                MessageBox.Show("Please Enter Password!");
            }
            else if (country == "")
            {
                MessageBox.Show("Please Select a Country!");
            }
            else
            {


                SqlCommand insertcommand = new SqlCommand("insert into users(Name,Email,Password,Country) values(@Name,@Email,@Password,@Country)");
                insertcommand.Parameters.AddWithValue("@Name", username);
                insertcommand.Parameters.AddWithValue("@Email", email);
                insertcommand.Parameters.AddWithValue("@password", password);
                insertcommand.Parameters.AddWithValue("@Country", country);

                int row=dbAccess.executeQuery(insertcommand);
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
    }
}
