
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AgriTech_Village.Model;
using AgriTech_Village.Controller;

namespace AgriTech_Village.View
{
    public partial class FarmerDashboard : Form
    {
        private AgriTech_Village.Model.Login currentUser;

        public FarmerDashboard(AgriTech_Village.Model.Login loggedInUser)
        {
            InitializeComponent();
            currentUser = loggedInUser;
        }

        private void FarmerDashboard_Load(object sender, EventArgs e)
        {

        }

        private void CenterFormOnParent(Form childForm)
        {
            childForm.StartPosition = FormStartPosition.Manual;
            childForm.Location = new Point(
                this.Location.X + (this.Width - childForm.Width) / 2,
                this.Location.Y + (this.Height - childForm.Height) / 2
            );
        }

        private void btnViewTasks_Click(object sender, EventArgs e)
        {
            string farmerUsername = currentUser?.UserId ?? "FARM001";

            FarmerTask taskForm = new FarmerTask(farmerUsername, this);

            CenterFormOnParent(taskForm);
            taskForm.ShowDialog();
        }

        private void btnViewCrops_Click(object sender, EventArgs e)
        {
            this.Hide();
            FarmerViewCrops viewCropsForm = new FarmerViewCrops();
            CenterFormOnParent(viewCropsForm);
            viewCropsForm.ShowDialog();
        }

        private void btnHelpRequest_Click(object sender, EventArgs e)
        {
            string farmerUsername = currentUser?.UserId ?? "FARM001";
            FarmerHelpRequest helpRequestForm = new FarmerHelpRequest(farmerUsername);
            CenterFormOnParent(helpRequestForm);
            helpRequestForm.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Do you want to logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Login loginForm = new Login();
                loginForm.Show();
                this.Hide();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Do you want to close this application?", "Closing Window", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
                Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FarmerViewCrops viewCropsForm = new FarmerViewCrops();
            CenterFormOnParent(viewCropsForm);
            viewCropsForm.ShowDialog();
        }
    }
}