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
    public partial class Signup : Form
    {
        public Signup()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAge_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboPosition_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtContact_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtConPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            try
            {
            string userId = textBox1.Text?.Trim();
            string name = txtName.Text?.Trim();
            string gender = comboPosition.SelectedItem?.ToString();
            string selectedRole = comboBox1.SelectedItem?.ToString();
            string password = txtPassword.Text;
            string securityAns = comboBox_security.SelectedItem?.ToString();

            
            int age;
            if (!int.TryParse(txtAge.Text, out age))
            {
                    MessageBox.Show("Please enter a valid numeric age.", "Invalid Age", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(securityAns) ||
                string.IsNullOrWhiteSpace(selectedRole) || string.IsNullOrWhiteSpace(gender))
            {
                    string missingFields = "";
                    if (string.IsNullOrWhiteSpace(userId)) missingFields += "User ID, ";
                    if (string.IsNullOrWhiteSpace(name)) missingFields += "Name, ";
                    if (string.IsNullOrWhiteSpace(password)) missingFields += "Password, ";
                    if (string.IsNullOrWhiteSpace(securityAns)) missingFields += "Security Answer, ";
                    if (string.IsNullOrWhiteSpace(selectedRole)) missingFields += "Role, ";
                    if (string.IsNullOrWhiteSpace(gender)) missingFields += "Gender, ";
                    
                    missingFields = missingFields.TrimEnd(',', ' ');
                    MessageBox.Show($"Please fill in the following fields: {missingFields}", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                
                if (password.Length < 6)
                {
                    MessageBox.Show("Password must be at least 6 characters long.", "Weak Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            
            int role = 3;
            if (selectedRole == "Admin") role = 1;
            else if (selectedRole == "Manager") role = 2;
            else if (selectedRole == "Farmer") role = 3;
            
            System.Diagnostics.Debug.WriteLine($"Selected Role: {selectedRole}, Role Value: {role}");

                
                LoginController loginController = new LoginController();
                var existingLogins = loginController.GetAllLogins();
                if (existingLogins.Any(l => l.UserId == userId))
                {
                    MessageBox.Show("User ID already exists. Please choose a different User ID.", "Duplicate User ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    User user = new User();
                    user.UserId = userId;
                    user.Name = name;
                    user.Gender = gender;
                    user.Age = age;
                   
                    user.JoinDate = DateTime.Now;
                    user.Salary = 0;
                   
                    
                    UserController userController = new UserController();
                    userController.AddUser(user);
                }
                catch (Exception userEx)
                {
                    MessageBox.Show($"Failed to create user in Users table: {userEx.Message}", "User Creation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }


                try
                {
                    AgriTech_Village.Model.Login login = new AgriTech_Village.Model.Login(userId, password, role, securityAns);
                    loginController.AddLogin(login);
                }
                catch (Exception loginEx)
                {
                    MessageBox.Show($"User created but failed to create login credentials: {loginEx.Message}", "Login Creation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }


                try
                {
                    if (selectedRole == "Admin")
                    {
                        Admin admin = new Admin(userId, name, gender, age);
                        AdminController adminController = new AdminController();
                        adminController.AddAdmin(admin);
                    }
                    else if (selectedRole == "Manager")
                    {
                        Manager manager = new Manager(userId, name, gender, age);
                        ManagerController managerController = new ManagerController();
                        managerController.AddManager(manager);
                    }
                    else
                    {
                        Farmer farmer = new Farmer(userId, name, gender, age);
                        FarmerController farmerController = new FarmerController();
                        farmerController.AddFarmer(farmer);
                    }
                }
                catch (Exception roleEx)
                {
                    System.Diagnostics.Debug.WriteLine($"Role table error: {roleEx.Message}");
                }


                MessageBox.Show($"{selectedRole} registered successfully!\n\nUser ID: {userId}\nName: {name}\nRole: {selectedRole}\n\nYou can now login with your credentials.", "Registration Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                
                btnClear_Click(sender, e);
                textBox1.Clear();
            }
            catch (Exception ex)
            {
                string errorDetails = $"Registration failed: {ex.Message}";
                if (ex.InnerException != null)
                {
                    errorDetails += $"\n\nInner Exception: {ex.InnerException.Message}";
                }
                MessageBox.Show(errorDetails, "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            txtAge.Clear();
            txtName.Clear();
            txtPassword.Clear();
            comboPosition.SelectedIndex = -1;
            comboBox1.SelectedIndex = -1;
            comboBox_security.SelectedIndex = -1;
            txtName.Focus();
        }

        private void Signup_Load(object sender, EventArgs e)
        {

        }

        private void button_back_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            this.Hide();
            login.Show();

        }

        private void textBox_answer_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox_security_SelectedIndexChanged(object sender, EventArgs e)
        {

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

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void loginPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
