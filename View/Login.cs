using AgriTech_Village.Controller;
using AgriTech_Village.Model;
using AgriTech_Village.View;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms;
using System.Xml.Linq;

namespace AgriTech_Village.View
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
           
            btnLogin_Click_1(sender, e);
        }


        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void label_forgot_Click(object sender, EventArgs e)
        {
            ForgotPassword forgotPassword = new ForgotPassword();
            forgotPassword.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Signup signup = new Signup();
            signup.Show();
            this.Hide();
        }

        private void btnHIdeUnhide_Click(object sender, EventArgs e)
        {

            if (txtPassword.PasswordChar == '\0')
            {
                txtPassword.PasswordChar = '*';
                btnHIdeUnhide.Text = "Show Password";
            }
            else
            {
                txtPassword.PasswordChar = '\0';
                btnHIdeUnhide.Text = "Hide Password";
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {

            txtUsername.Clear();
            txtPassword.Clear();
            txtUsername.Focus();
        }

        private void loginPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click_1(object sender, EventArgs e)
        {


        }

        private void btnHIdeUnhide_Click_1(object sender, EventArgs e)
        {
            if (txtPassword.PasswordChar == '\0')
            {
                txtPassword.PasswordChar = '*';

                btnHIdeUnhide.Text = "Show Password";
            }
            else
            {
                txtPassword.PasswordChar = '\0';

                btnHIdeUnhide.Text = "Hide Password";
            }
        }

        private void txtPassword_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {
            txtPassword.Clear();
            txtUsername.Clear();
            txtUsername.Focus();
        }

        private void label4_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            Signup signup = new Signup();
            signup.Show();
        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            string userId = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            
            if (string.IsNullOrEmpty(userId))
            {
                MessageBox.Show("Please enter username.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter password.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            LoginController loginController = new LoginController();

            
            AgriTech_Village.Model.Login userExists = loginController.GetLoginByUserId(userId);

            if (userExists == null)
            {
                MessageBox.Show("Invalid username.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUsername.Clear();
                txtUsername.Focus();
                return;
            }

            AgriTech_Village.Model.Login loggedInUser = loginController.SearchLogin(userId, password);

            if (loggedInUser != null)
            {
                
                this.Hide();
                if (loggedInUser.Role == 1) 
                {
                    AdminDashboard adminDashboard = new AdminDashboard(loggedInUser);
                    adminDashboard.Show();
                }
                else if (loggedInUser.Role == 2) 
                {
                    ManagerDashboard md = new ManagerDashboard(loggedInUser);
                    md.Show();
                }
                else if (loggedInUser.Role == 3) 
                {
                    FarmerDashboard farmerDashboard = new FarmerDashboard(loggedInUser);
                    farmerDashboard.Show();
                }
                else
                {
                    MessageBox.Show("Invalid role. Please contact support.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                
                MessageBox.Show("Wrong Password", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }



        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtUsername_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void loginPanel_Paint_1(object sender, PaintEventArgs e)
        {

        }
    }
}
