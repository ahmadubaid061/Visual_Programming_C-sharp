using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PatientRegistrationForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        int id = 0; //for each new row id will be id+1

        private void button2_Click(object sender, EventArgs e)
        {

            if (!ValidateForm())
                return;
            dataGridView1.Rows.Add(
                id++,      
                NameField1.Text,
                Namefield2.Text,
                GenderField.Text,
                AgeField.Text,
                RelationField.Text,
                BloodGroupField.Text,
                DisablilityField.Text,
                WeightField.Text,
                HomeAdressField.Text,
                WorkAddressField.Text,
                KinNameField.Text,
                PhoneField.Text,
                KinAddressField.Text
            );

            ClearFields();
        }
        private void ClearFields()
        {
            NameField1.Clear();
            Namefield2.Clear();
            AgeField.Clear();
            GenderField.SelectedIndex = -1;
            RelationField.SelectedIndex = -1;
            BloodGroupField.SelectedIndex = -1;
            DisablilityField.SelectedIndex = -1;
            WeightField.Clear();
            HomeAdressField.Clear();
            WorkAddressField.Clear();
            KinNameField.Clear();
            PhoneField.Clear();
            KinAddressField.Clear();
           

        }

        private bool ValidateForm()
        {

            var namePattern = @"^[\p{L}][\p{L} '\-]{1,49}$";

            if (!Regex.IsMatch(NameField1.Text.Trim(), namePattern))
            {
                return Fail("First name is required and must contain letters only (2-50 characters).", NameField1);
            }
            if (!Regex.IsMatch(Namefield2.Text.Trim(), namePattern))
            {
                return Fail("Surname is required and must contain letters only (2-50 characters).", Namefield2);
            }

            if (!int.TryParse(AgeField.Text, out int age) || age < 0 || age > 120)
            {
                return Fail("Please enter a valid age between 0 and 120.", AgeField);
            }

            if (GenderField.SelectedIndex == -1)
                return Fail("Please select a Gender.", GenderField);

            if (BloodGroupField.SelectedIndex == -1)
                return Fail("Please select a blood group.", BloodGroupField);

            if (DisablilityField.SelectedIndex == -1)
                return Fail("Please select a disability option.", DisablilityField);

            if (!decimal.TryParse(WeightField.Text, out decimal weight) || weight <= 0 || weight > 500)
            {
                return Fail("Please enter a valid body weight in kg (e.g. 70 or 68.5).", WeightField);
            }

            if (string.IsNullOrWhiteSpace(HomeAdressField.Text))
                return Fail("Please enter the home address.", HomeAdressField);

            if (!Regex.IsMatch(KinNameField.Text.Trim(), namePattern))
                return Fail("Please enter the next of kin's name (letters only).", KinNameField);

            
            

            return true;
        }

        private bool Fail(string message, Control control)
        {
            MessageBox.Show(message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            control.Focus();
            return false;
        }

    }
}
