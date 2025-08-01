using AgriTech_Village.View;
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
    public partial class ManagerDashboard : Form
    {
        public ManagerDashboard(AgriTech_Village.Model.Login loggedInUser)
        {
            InitializeComponent();
        }

        private void btnManageInventory_Click(object sender, EventArgs e)
        {
            AddInventory addInventory = new AddInventory();
            CenterFormOnParent(addInventory);
            addInventory.ShowDialog();
        }

        private void btnViewAccount_Click(object sender, EventArgs e)
        {
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Do you want to logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Login loginForm = new Login();
                loginForm.Show();
                this.Hide();
            }

        }
        private void CenterFormOnParent(Form childForm)
        {
            childForm.StartPosition = FormStartPosition.Manual;
            childForm.Location = new Point(
                this.Location.X + (this.Width - childForm.Width) / 2,
                this.Location.Y + (this.Height - childForm.Height) / 2
            );
        }

        private void btnManagecrops_Click(object sender, EventArgs e)
        {
            Addcrop addCropForm = new Addcrop();
            CenterFormOnParent(addCropForm);
            addCropForm.ShowDialog();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnSellProducts_Click(object sender, EventArgs e)
        {

        }

        private void ManagerDashboard_Load(object sender, EventArgs e)
        {

        }

        private void btnViewTasks_Click(object sender, EventArgs e)
        {

            AssignTask assignTask = new AssignTask();
            CenterFormOnParent(assignTask);
            assignTask.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ManagerHelp_Req managerHelpReq = new ManagerHelp_Req();
            CenterFormOnParent(managerHelpReq);
            managerHelpReq.ShowDialog();
          

        }
    }
}
