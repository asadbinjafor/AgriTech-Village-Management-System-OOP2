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
    public partial class AdminDashboard : Form
    {
        public AdminDashboard(AgriTech_Village.Model.Login loggedInUser )
        {
            InitializeComponent();
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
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

        private void btnUserManagement_Click(object sender, EventArgs e)
        {
            AdminUserManagement userManagementForm = new AdminUserManagement();
            CenterFormOnParent(userManagementForm);
            userManagementForm.ShowDialog();
        }


        private void comboBoxManageResources_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedOption = comboBoxManageResources.SelectedItem?.ToString();

            if (selectedOption == "Crops")
            {
                var addCropsForm = new AdminAddCrops();
                CenterFormOnParent(addCropsForm);
                addCropsForm.ShowDialog();
            }
             if (selectedOption == "Inventory")
            {
                var addInventoryForm = new AdminAddInventory();
                CenterFormOnParent(addInventoryForm);
                addInventoryForm.ShowDialog();
            }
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
    }
} 