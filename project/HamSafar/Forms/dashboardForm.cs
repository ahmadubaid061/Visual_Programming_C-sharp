using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HamSafar.Forms
{
    public partial class dashboardForm : Form
    {
        public dashboardForm()
        {
            InitializeComponent();
        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {

        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnBookRide_Click(object sender, EventArgs e)
        {
            Hide();
            new bookRideForm().ShowDialog();
            Show();
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            Hide();
            new rideHistoryForm().ShowDialog();
            Show();
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            Hide();
            new profileForm().ShowDialog();
            Show();
        }
    }
}
