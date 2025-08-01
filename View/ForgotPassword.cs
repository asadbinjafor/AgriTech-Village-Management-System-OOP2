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
    public partial class ForgotPassword : Form
    {
        public ForgotPassword()
        {
            InitializeComponent();
        }

        private void ForgotPassword_Load(object sender, EventArgs e)
        {
            ClearForm();
            text_username.Focus();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_security_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string username = text_username.Text.Trim();
                string securityAnswer = txt_security.Text.Trim();
                string newPassword = text_password.Text;
                string confirmPassword = text_confirmpassword.Text;

                if (string.IsNullOrEmpty(username))
                {
                    MessageBox.Show("Please enter your username.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    text_username.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(securityAnswer))
                {
                    MessageBox.Show("Please enter your security answer.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txt_security.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(newPassword))
                {
                    MessageBox.Show("Please enter a new password.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    text_password.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(confirmPassword))
                {
                    MessageBox.Show("Please confirm your new password.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    text_confirmpassword.Focus();
                    return;
                }

                if (newPassword != confirmPassword)
                {
                    MessageBox.Show("New password and confirm password do not match.", "Password Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    text_password.Clear();
                    text_confirmpassword.Clear();
                    text_password.Focus();
                    return;
                }

                if (newPassword.Length < 6)
                {
                    MessageBox.Show("Password must be at least 6 characters long.", "Weak Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    text_password.Focus();
                    return;
                }

                LoginController loginController = new LoginController();
                AgriTech_Village.Model.Login userLogin = loginController.GetLoginByUserId(username);

                if (userLogin == null)
                {
                    MessageBox.Show("Username not found. Please check your username.", "User Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    text_username.Focus();
                    return;
                }


                if (!userLogin.SecurityAns.Equals(securityAnswer, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Security answer is incorrect. Please try again.", "Incorrect Security Answer", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txt_security.Clear();
                    txt_security.Focus();
                    return;
                }

                bool passwordUpdated = loginController.UpdatePassword(username, newPassword);

                if (passwordUpdated)
                {
                    MessageBox.Show("Password updated successfully! You can now login with your new password.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ClearForm();
                    Login login = new Login();
                    this.Hide();
                    login.Show();
                }
                else
                {
                    MessageBox.Show("Failed to update password. Please try again.", "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            text_username.Clear();
            txt_security.Clear();
            text_password.Clear();
            text_confirmpassword.Clear();
        }

        private void button_back_Click(object sender, EventArgs e)
        {

            Login login = new Login();
            this.Hide();
            login.Show();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void loginPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnHIdeUnhide_Click(object sender, EventArgs e)
        {
            if (text_password.PasswordChar == '\0')
            {
                text_password.PasswordChar = '*';

                btnHIdeUnhide.Text = "Show Password";
            }
            else
            {
                text_password.PasswordChar = '\0';

                btnHIdeUnhide.Text = "Hide Password";
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            
                if (text_confirmpassword.PasswordChar == '\0')
            {
                text_confirmpassword.PasswordChar = '*';

                btnHIdeUnhide.Text = "Show Password";
            }
            else
            {
                text_confirmpassword.PasswordChar = '\0';

                btnHIdeUnhide.Text = "Hide Password";
            }
        }
    }
}
