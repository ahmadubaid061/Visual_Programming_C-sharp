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
    public partial class rideHistoryForm : Form
    {
        public rideHistoryForm()
        {
            InitializeComponent();
        }
        private void LoadRides()
        {
            try { dgvRides.DataSource = Database.GetRides(Session.UserId); }
            catch (SqlException ex) { MessageBox.Show("Database error: " + ex.Message); }
        }

        private void Finish(RideStatus status)
        {
            if (dgvRides.CurrentRow == null)
            {
                MessageBox.Show("Select a ride first.");
                return;
            }
            int rideId = (int)dgvRides.CurrentRow.Cells["RideId"].Value;

            try
            {
                if (!Database.FinishRide(rideId, Session.UserId, status))
                    MessageBox.Show("Only a booked ride can be changed.");
                LoadRides();
            }
            catch (SqlException ex) { MessageBox.Show("Database error: " + ex.Message); }
        }


        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void rideHistoryForm_Load(object sender, EventArgs e)
        {
            LoadRides();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnComplete_Click(object sender, EventArgs e)
        {
            Finish(RideStatus.Completed);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Finish(RideStatus.Cancelled);
        }

        private void dgvRides_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
