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
    public partial class AdminUserManagement : Form
    {
        private UserController userController;
        private LoginController loginController;

        public AdminUserManagement()
        {
            InitializeComponent();
            userController = new UserController();
            loginController = new LoginController();
        }

        private void AdminUserManagement_Load(object sender, EventArgs e)
        {
            LoadUsersData();
        }

        private void LoadUsersData()
        {
            try
            {
                List<User> users = userController.GetAllUsers();
                List<AgriTech_Village.Model.Login> logins = loginController.GetAllLogins();

                // Join users with their roles from login table
                var usersWithRoles = from user in users
                                     join login in logins on user.UserId equals login.UserId
                                     select new
                                     {
                                         user.UserId,
                                         user.Name,
                                         user.Gender,
                                         user.Age,
                                         user.Salary,
                                         Role = loginController.GetUserRoleString(login.Role),

                                     };

                dataGridView1.DataSource = usersWithRoles.ToList();

                // Format DataGridView columns
                if (dataGridView1.Columns.Count > 0)
                {
                    dataGridView1.Columns["UserId"].HeaderText = "User ID";
                    dataGridView1.Columns["Name"].HeaderText = "Name";
                    dataGridView1.Columns["Gender"].HeaderText = "Gender";
                    dataGridView1.Columns["Age"].HeaderText = "Age";
                    dataGridView1.Columns["Salary"].HeaderText = "Salary";
                    dataGridView1.Columns["Role"].HeaderText = "Role";

                    // Format salary column
                    dataGridView1.Columns["Salary"].DefaultCellStyle.Format = "C2";

                    // Color code rows based on role
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (row.Cells["Role"].Value != null)
                        {
                            string role = row.Cells["Role"].Value.ToString();
                            switch (role.ToLower())
                            {
                                case "admin":
                                    row.DefaultCellStyle.BackColor = Color.LightCoral;
                                    break;
                                case "manager":
                                    row.DefaultCellStyle.BackColor = Color.LightBlue;
                                    break;
                                case "farmer":
                                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                                    break;
                                default:
                                    row.DefaultCellStyle.BackColor = Color.LightYellow;
                                    break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading users data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // Show a simple input dialog for new user
                string userId = Microsoft.VisualBasic.Interaction.InputBox("Enter User ID:", "Add User", "USR" + DateTime.Now.Ticks.ToString().Substring(10));
                string name = Microsoft.VisualBasic.Interaction.InputBox("Enter Name:", "Add User", "");
                string roleStr = Microsoft.VisualBasic.Interaction.InputBox("Enter Role (Admin/Manager/Farmer):", "Add User", "Farmer");

                if (!string.IsNullOrEmpty(userId) && !string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(roleStr))
                {
                    User newUser = new User(
                        userId,
                        name,
                        "Male", // Default
                        25, // Default

                        25000 // Default
                    );

                    userController.AddUser(newUser);

                    // Also create login entry
                    int roleNum = GetRoleNumber(roleStr);
                    AgriTech_Village.Model.Login newLogin = new AgriTech_Village.Model.Login
                    {
                        UserId = userId,
                        Password = "password123", // Default password
                        Role = roleNum,
                        SecurityAns = "answer" // Default
                    };

                    loginController.AddLogin(newLogin);

                    MessageBox.Show("User added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadUsersData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow != null)
                {
                    string userId = dataGridView1.CurrentRow.Cells["UserId"].Value?.ToString() ?? "";
                    string currentName = dataGridView1.CurrentRow.Cells["Name"].Value?.ToString() ?? "";

                    string newName = Microsoft.VisualBasic.Interaction.InputBox("Enter new name:", "Edit User", currentName);

                    if (!string.IsNullOrEmpty(newName) && newName != currentName)
                    {
                        User existingUser = userController.GetUserById(userId);
                        existingUser.Name = newName;

                        userController.UpdateUser(existingUser);
                        MessageBox.Show("User updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadUsersData();
                    }
                }
                else
                {
                    MessageBox.Show("Please select a user to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow != null)
                {
                    string userId = dataGridView1.CurrentRow.Cells["UserId"].Value?.ToString() ?? "";
                    string userName = dataGridView1.CurrentRow.Cells["Name"].Value?.ToString() ?? "";

                    DialogResult result = MessageBox.Show(
                        $"Are you sure you want to delete user '{userName}' and their login?",
                        "Confirm Delete",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );

                    if (result == DialogResult.Yes)
                    {
                        userController.DeleteUserAndLogin(userId); // ✅ Correct method and parameter
                        MessageBox.Show("User and login deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadUsersData(); // ✅ Refresh DataGridView
                    }
                }
                else
                {
                    MessageBox.Show("Please select a user to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnChangeRole_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow != null)
                {
                    string userId = dataGridView1.CurrentRow.Cells["UserId"].Value?.ToString() ?? "";
                    string currentRole = dataGridView1.CurrentRow.Cells["Role"].Value?.ToString() ?? "";

                    string newRole = Microsoft.VisualBasic.Interaction.InputBox("Enter new role (Admin/Manager/Farmer):", "Change Role", currentRole);

                    if (!string.IsNullOrEmpty(newRole) && newRole != currentRole)
                    {
                        // Update role in login table
                        var logins = loginController.GetAllLogins();
                        var userLogin = logins.FirstOrDefault(l => l.UserId == userId);

                        if (userLogin != null)
                        {
                            userLogin.Role = GetRoleNumber(newRole);
                            loginController.UpdateLogin(userLogin);

                            MessageBox.Show("User role changed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadUsersData();
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Please select a user to change role.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error changing role: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSalary_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow != null)
                {
                    string userId = dataGridView1.CurrentRow.Cells["UserId"].Value?.ToString() ?? "";
                    decimal currentSalary = Convert.ToDecimal(dataGridView1.CurrentRow.Cells["Salary"].Value ?? 0);

                    string newSalaryStr = Microsoft.VisualBasic.Interaction.InputBox("Enter new salary:", "Update Salary", currentSalary.ToString());

                    if (decimal.TryParse(newSalaryStr, out decimal newSalary) && newSalary != currentSalary)
                    {
                        User existingUser = userController.GetUserById(userId);
                        existingUser.Salary = newSalary;

                        userController.UpdateUser(existingUser);
                        MessageBox.Show("Salary updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadUsersData();
                    }
                }
                else
                {
                    MessageBox.Show("Please select a user to update salary.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating salary: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // Show user details
                string details = $"User Details:\n\n" +
                               $"ID: {row.Cells["UserId"].Value}\n" +
                               $"Name: {row.Cells["Name"].Value}\n" +
                               $"Role: {row.Cells["Role"].Value}\n" +
                               $"Salary: {row.Cells["Salary"].Value:C}";

                MessageBox.Show(details, "User Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private int GetRoleNumber(string roleString)
        {
            switch (roleString?.ToLower())
            {
                case "admin": return 1;
                case "manager": return 2;
                case "farmer": return 3;
                default: return 3;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide(); 
        }
    }
} 