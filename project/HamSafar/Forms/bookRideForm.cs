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
    public partial class bookRideForm : Form
    {
        private readonly CityGraph city = new CityGraph();
        private int vehicleId = 0;
        private decimal distance, fare;
        public bookRideForm()
        {
            InitializeComponent();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click_1(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ClearResults(null, null);

            if (cmbPickup.Text == cmbDestination.Text)
            {
                MessageBox.Show("Pickup and destination must be different.");
                return;
            }

            decimal? km = city.ShortestDistance(cmbPickup.Text, cmbDestination.Text);
            if (km == null)
            {
                MessageBox.Show("No route found between these places.");
                return;
            }

            distance = km.Value;
            lblDistance.Text = "Distance: " + distance + " km";

            try
            {
                dgvVehicles.DataSource = Database.GetAvailableVehicles(cmbType.Text);
                if (dgvVehicles.Rows.Count == 0) MessageBox.Show("No vehicle available.");
            }
            catch (SqlException ex) { MessageBox.Show("Database error: " + ex.Message); }

        }


        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (vehicleId == 0)
            {
                MessageBox.Show("Search and click a vehicle first.");
                return;
            }

            try
            {
                bool booked = Database.BookRide(Session.UserId, vehicleId,
                    (int)cmbPickup.SelectedValue, (int)cmbDestination.SelectedValue,
                    distance, fare);
                MessageBox.Show(booked ? "Ride booked!" : "That vehicle was just taken.");
                ClearResults(null, null);
            }
            catch (SqlException ex) { MessageBox.Show("Database error: " + ex.Message); }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        

        private void btnBack_Click_2(object sender, EventArgs e)
        {
            Close();
        }

        private void bookRideForm_Load(object sender, EventArgs e)
        {
            CityData.Load(city);
            FillLocations(cmbPickup);
            FillLocations(cmbDestination);

            cmbType.Items.Clear();
            cmbType.Items.Add(VehicleType.Car);
            cmbType.Items.Add(VehicleType.Bike);
            cmbType.SelectedIndex = 0;

            cmbPickup.SelectedIndexChanged += ClearResults;
            cmbDestination.SelectedIndexChanged += ClearResults;
            cmbType.SelectedIndexChanged += ClearResults;
            ClearResults(null, null);

        }

        private void dgvVehicles_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvVehicles.Rows[e.RowIndex];

            Vehicle v;
            if (cmbType.Text == "Car") v = new Car();
            else v = new Bike();
            v.FarePerKm = (decimal)row.Cells["FarePerKm"].Value;

            vehicleId = (int)row.Cells["VehicleId"].Value;
            fare = Math.Round(v.CalculateFare(distance), 2);
            lblFare.Text = "Fare: Rs " + fare;
        }

        private void FillLocations(ComboBox box)
        {
            box.DisplayMember = "Name";
            box.ValueMember = "LocationId";
            box.DataSource = Database.GetLocations();
        }

        private void ClearResults(object sender, EventArgs e)
        {
            vehicleId = 0;
            dgvVehicles.DataSource = null;
            lblDistance.Text = "Distance:";
            lblFare.Text = "Fare:";
        }
    }
}
