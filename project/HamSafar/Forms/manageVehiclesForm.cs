using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;
using HamSafar.Classes;

namespace HamSafar.Forms
{
    public partial class manageVehiclesForm : Form
    {
        private int selectedId = 0;
        
        
        private void LoadVehicles()
        {
            try { dgvVehicles.DataSource = Database.GetVehicles(); }
            catch (SqlException ex) { MessageBox.Show("Database error: " + ex.Message); }

            selectedId = 0;
            cmbType.SelectedIndex = 0;
            txtModel.Clear();
            txtColor.Clear();
            txtLicense.Clear();
            txtFare.Clear();
        }

        private void Save(int id)
        {
            decimal fare;
            if (txtModel.Text.Trim() == "" || txtColor.Text.Trim() == "" ||
                txtLicense.Text.Trim() == "" || !decimal.TryParse(txtFare.Text, out fare) || fare <= 0)
            {
                MessageBox.Show("Fill in all fields and enter a fare above 0.");
                return;
            }

            Vehicle v;
            if ((VehicleType)cmbType.SelectedItem == VehicleType.Car) v = new Car();
            else v = new Bike();

            v.Id = id;
            v.Model = txtModel.Text.Trim();
            v.Color = txtColor.Text.Trim();
            v.LicenseNo = txtLicense.Text.Trim();
            v.FarePerKm = fare;

            try
            {
                if (!Database.SaveVehicle(v))
                {
                    MessageBox.Show("This license number already exists.");
                    return;
                }
                LoadVehicles();
            }
            catch (SqlException ex) { MessageBox.Show("Database error: " + ex.Message); }
        }

        public manageVehiclesForm()
        {
            InitializeComponent();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == 0) MessageBox.Show("Click a vehicle in the grid first.");
            else Save(selectedId);
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Click a vehicle in the grid first.");
                return;
            }
            if (MessageBox.Show("Remove this vehicle?", "Confirm",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            try
            {
                if (!Database.RemoveVehicle(selectedId))
                    MessageBox.Show("A booked vehicle cannot be removed.");
                LoadVehicles();
            }
            catch (SqlException ex) { MessageBox.Show("Database error: " + ex.Message); }

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Save(0);
        }

        private void manageVehiclesForm_Load(object sender, EventArgs e)
        {

            cmbType.Items.Clear();
            cmbType.Items.Add(VehicleType.Car);
            cmbType.Items.Add(VehicleType.Bike);
            LoadVehicles();

        }

        private void dgvVehicles_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvVehicles.Rows[e.RowIndex];
            selectedId = (int)row.Cells["VehicleId"].Value;
            cmbType.SelectedItem = Enum.Parse(typeof(VehicleType), row.Cells["Type"].Value.ToString());
            txtModel.Text = row.Cells["Model"].Value.ToString();
            txtColor.Text = row.Cells["Color"].Value.ToString();
            txtLicense.Text = row.Cells["LicenseNo"].Value.ToString();
            txtFare.Text = row.Cells["FarePerKm"].Value.ToString();
        }
    }
}
