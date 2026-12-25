using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using DatabaseProject;   

namespace Humsafar
{
    public partial class Form1 : Form
    {
        private readonly DBAccess db = new DBAccess();
        private readonly List<IVehicle> vehicles = new List<IVehicle>();
        private readonly string[] destinations = { "Committee Chowk", "Saddar", "Faizabad", "Blue Area", "Airport" };
        private readonly decimal[] distancesKm = { 4, 6, 8, 15, 35 };

        public Form1()
        {
            InitializeComponent();
            SetupControls();
        }

        private void SetupControls()
        {
            cmbDestination.Items.Clear();
            cmbDestination.Items.AddRange(destinations);

            dgvVehicles.Columns.Clear();
            dgvVehicles.Columns.Add("Licence", "Licence No");
            dgvVehicles.Columns.Add("Type", "Type");
            dgvVehicles.Columns.Add("Model", "Model");
            dgvVehicles.Columns.Add("Rate", "Rs. / km");
            dgvVehicles.Columns.Add("Speed", "km / min");
            dgvVehicles.Columns.Add("Away", "Distance");
            dgvVehicles.Columns.Add("Status", "Status");

            dgvVehicles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVehicles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVehicles.MultiSelect = false;
            dgvVehicles.ReadOnly = true;
            dgvVehicles.AllowUserToAddRows = false;
            dgvVehicles.RowHeadersVisible = false;

            Load += Form1_Load;
            dgvVehicles.SelectionChanged += dgvVehicles_SelectionChanged;

            cmbDestination.SelectedIndexChanged -= cmbDestination_SelectedIndexChanged;
            cmbDestination.SelectedIndexChanged += cmbDestination_SelectedIndexChanged;

            btnBook.Click -= btnBook_Click;
            btnBook.Click += btnBook_Click;

            btnCancel.Click -= btnCancel_Click;
            btnCancel.Click += btnCancel_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadVehicles();
        }
        private void LoadVehicles()
        {
            try
            {
                DataTable table = new DataTable();
                db.readDatathroughAdapter("SELECT * FROM Vehicles ORDER BY MinutesAway", table);

                vehicles.Clear();
                cmbDestination.SelectedIndex = -1;
                foreach (DataRow row in table.Rows)
                {
                    vehicles.Add(CreateVehicle(row));
                }

                ShowVehicles();
            }
            catch (Exception ex)
            {
                ShowError("Could not load vehicles.", ex);
            }
            finally
            {
                db.closeConn();
            }
        }
        private IVehicle CreateVehicle(DataRow row)
        {
            string licence = row["LicenceNo"].ToString();
            string model = row["Model"].ToString();
            decimal rate = Convert.ToDecimal(row["RatePerKm"]);
            decimal speed = Convert.ToDecimal(row["SpeedPerMin"]);
            int away = Convert.ToInt32(row["MinutesAway"]);
            bool available = Convert.ToBoolean(row["IsAvailable"]);

            if (row["VehicleType"].ToString() == "Car")
                return new Car(licence, model, rate, speed, away, available);

            return new Bike(licence, model, rate, speed, away, available);
        }

        private void ShowVehicles()
        {
            dgvVehicles.Rows.Clear();

            foreach (IVehicle v in vehicles)
            {
                int i = dgvVehicles.Rows.Add(v.LicenceNo, v.Type, v.Model, v.RatePerKm, v.SpeedPerMin,
                                             v.MinutesAway + " min away",
                                             v.IsAvailable ? "Available" : "Booked");
                dgvVehicles.Rows[i].Tag = v;   
            }

            dgvVehicles.CurrentCell = null;
            dgvVehicles.ClearSelection();
            UpdateEstimate();
        }

        private void Execute(string sql, params SqlParameter[] parameters)
        {
            try
            {
                using (SqlCommand command = new SqlCommand(sql))
                {
                    command.Parameters.AddRange(parameters);
                    db.executeQuery(command);
                }
            }
            finally
            {
                db.closeConn();
            }
        }

        private IVehicle SelectedVehicle()
        {
            if (dgvVehicles.SelectedRows.Count == 0)
                return null;

            return dgvVehicles.SelectedRows[0].Tag as IVehicle;
        }

        private void UpdateEstimate()
        {
            IVehicle vehicle = SelectedVehicle();
            int index = cmbDestination.SelectedIndex;

            if (vehicle == null || index < 0)
            {
                lblRent.Text = "Total rent: -";
                lblTime.Text = "Time: -";
                return;
            }

            decimal distance = distancesKm[index];
            lblRent.Text = "Total rent: Rs. " + vehicle.CalculateRent(distance).ToString("N0");
            lblTime.Text = "Time: " + vehicle.CalculateMinutes(distance) + " min";
        }

        private void ShowError(string message, Exception ex)
        {
            MessageBox.Show(message + "\n" + ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void dgvVehicles_SelectionChanged(object sender, EventArgs e)
        {
            UpdateEstimate();
        }

        private void cmbDestination_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateEstimate();
        }

        private void btnBook_Click(object sender, EventArgs e)
        {
            IVehicle vehicle = SelectedVehicle();
            int index = cmbDestination.SelectedIndex;

            if (vehicle == null || index < 0)
            {
                MessageBox.Show("Please select a vehicle and a destination.");
                return;
            }

            if (!vehicle.IsAvailable)
            {
                MessageBox.Show("This vehicle is already booked.");
                return;
            }

            try
            {
                decimal rent = vehicle.CalculateRent(distancesKm[index]);
                int minutes = vehicle.CalculateMinutes(distancesKm[index]);

                Execute(@"SET XACT_ABORT ON;
                          BEGIN TRANSACTION;
                          INSERT INTO Bookings (LicenceNo, Destination, TotalRent, TravelMins)
                          VALUES (@licence, @destination, @rent, @minutes);
                          UPDATE Vehicles SET IsAvailable = 0 WHERE LicenceNo = @licence;
                          COMMIT;",
                        new SqlParameter("@licence", vehicle.LicenceNo),
                        new SqlParameter("@destination", destinations[index]),
                        new SqlParameter("@rent", rent),
                        new SqlParameter("@minutes", minutes));

                MessageBox.Show("Booked! Your " + vehicle.Model + " will arrive in "
                                + vehicle.MinutesAway + " minutes.");
                LoadVehicles();
            }
            catch (Exception ex)
            {
                ShowError("Booking failed.", ex);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            IVehicle vehicle = SelectedVehicle();

            if (vehicle == null || vehicle.IsAvailable)
            {
                MessageBox.Show("Please select a booked vehicle to cancel.");
                return;
            }

            try
            {
                Execute(@"SET XACT_ABORT ON;
                          BEGIN TRANSACTION;
                          DELETE FROM Bookings WHERE LicenceNo = @licence;
                          UPDATE Vehicles SET IsAvailable = 1 WHERE LicenceNo = @licence;
                          COMMIT;",
                        new SqlParameter("@licence", vehicle.LicenceNo));

                MessageBox.Show("Booking cancelled.");
                LoadVehicles();
            }
            catch (Exception ex)
            {
                ShowError("Cancellation failed.", ex);
            }
        }
        private void button1_Click(object sender, EventArgs e) { }
        private void dgvVehicles_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void lblRent_Click(object sender, EventArgs e) { }
        private void lblTime_Click(object sender, EventArgs e) { }
    }
}