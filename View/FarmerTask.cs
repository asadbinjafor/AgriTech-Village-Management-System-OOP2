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
    public partial class FarmerTask : Form
    {
        private TaskController taskController;
        private string currentFarmerUsername;
        private FarmerDashboard farmerDashboard;





        public FarmerTask(string username, FarmerDashboard dashboard)
        {
            InitializeComponent();
            taskController = new TaskController();


            if (string.IsNullOrEmpty(username))
            {
                currentFarmerUsername = "FARM001";
                farmerDashboard = dashboard;
            }
            else
            {
                currentFarmerUsername = username;
                farmerDashboard = dashboard;
            }
        }

        private void FarmerTask_Load(object sender, EventArgs e)
        {
            LoadTasksData();
        }

        private void LoadTasksData()
        {
            try
            {
                List<AgriTech_Village.Model.Task> tasks = taskController.GetTasksByFarmer(currentFarmerUsername);

                if (tasks.Count == 0)
                {
                    tasks = TryFindTasksWithCommonUsernames();

                    if (tasks.Count == 0)
                    {
                        List<AgriTech_Village.Model.Task> allTasks = taskController.GetAllTasks();
                        var assignedUsernames = allTasks.Select(t => t.AssignedTo).Distinct().ToList();
                        string userList = string.Join(", ", assignedUsernames);
                        MessageBox.Show($"No tasks assigned to you yet. Available assigned usernames: {userList}", "No Tasks", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                TaskdataGridView1.DataSource = tasks;


                if (TaskdataGridView1.Columns.Count > 0)
                {
                    TaskdataGridView1.Columns["TaskId"].HeaderText = "ID";
                    TaskdataGridView1.Columns["TaskTitle"].HeaderText = "Task Title";
                    TaskdataGridView1.Columns["TaskDescription"].HeaderText = "Description";
                    TaskdataGridView1.Columns["AssignedTo"].HeaderText = "Assigned To";
                    TaskdataGridView1.Columns["AssignedBy"].HeaderText = "Assigned By";
                    TaskdataGridView1.Columns["Status"].HeaderText = "Status";
                    TaskdataGridView1.Columns["Priority"].HeaderText = "Priority";
                    TaskdataGridView1.Columns["AssignDate"].HeaderText = "Assign Date";
                    TaskdataGridView1.Columns["DueDate"].HeaderText = "Due Date";


                    foreach (DataGridViewRow row in TaskdataGridView1.Rows)
                    {
                        if (row.Cells["Status"].Value != null && row.Cells["DueDate"].Value != null)
                        {
                            string status = row.Cells["Status"].Value.ToString();
                            DateTime dueDate = Convert.ToDateTime(row.Cells["DueDate"].Value);

                            switch (status.ToLower())
                            {
                                case "pending":
                                    if (dueDate <= DateTime.Now)
                                        row.DefaultCellStyle.BackColor = Color.LightCoral;
                                    else if (dueDate <= DateTime.Now.AddDays(2))
                                        row.DefaultCellStyle.BackColor = Color.LightYellow;
                                    else
                                        row.DefaultCellStyle.BackColor = Color.LightBlue;
                                    break;
                                case "inprogress":
                                    row.DefaultCellStyle.BackColor = Color.Orange;
                                    break;
                                case "completed":
                                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                                    break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading tasks: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void taskbutton1_Click(object sender, EventArgs e)
        {
            try
            {
                if (TaskdataGridView1.CurrentRow != null)
                {
                    int taskId = Convert.ToInt32(TaskdataGridView1.CurrentRow.Cells["TaskId"].Value);
                    string currentStatus = TaskdataGridView1.CurrentRow.Cells["Status"].Value?.ToString() ?? "";

                    if (currentStatus.ToLower() != "completed")
                    {
                        taskController.UpdateTaskStatus(taskId, "Completed");
                        MessageBox.Show("Task marked as completed!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadTasksData();
                    }
                    else
                    {
                        MessageBox.Show("This task is already completed.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Please select a task to complete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating task status: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = TaskdataGridView1.Rows[e.RowIndex];

                string title = row.Cells["TaskTitle"].Value?.ToString() ?? "";
                string description = row.Cells["TaskDescription"].Value?.ToString() ?? "";
                string status = row.Cells["Status"].Value?.ToString() ?? "";
                string priority = row.Cells["Priority"].Value?.ToString() ?? "";
                string assignDate = row.Cells["AssignDate"].Value?.ToString() ?? "";
                string dueDate = row.Cells["DueDate"].Value?.ToString() ?? "";

                string message = $"Task Details:\n\n" +
                               $"Title: {title}\n" +
                               $"Description: {description}\n" +
                               $"Status: {status}\n" +
                               $"Priority: {priority}\n" +
                               $"Assigned Date: {assignDate}\n" +
                               $"Due Date: {dueDate}";

                MessageBox.Show(message, "Task Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            farmerDashboard.Show();

        }

        private List<AgriTech_Village.Model.Task> TryFindTasksWithCommonUsernames()
        {

            string[] commonUsernames = {
                "FARM001", "FARM002", "farmer71", "sesir1234",
                currentFarmerUsername, currentFarmerUsername.ToUpper(),
                currentFarmerUsername.ToLower()
            };

            foreach (string username in commonUsernames)
            {
                if (!string.IsNullOrEmpty(username))
                {
                    List<AgriTech_Village.Model.Task> tasks = taskController.GetTasksByFarmer(username);
                    if (tasks.Count > 0)
                    {
                        MessageBox.Show($"Found {tasks.Count} tasks for username '{username}'! Using this username.", "Tasks Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        currentFarmerUsername = username;
                        return tasks;
                    }
                }
            }

            return new List<AgriTech_Village.Model.Task>();
        }
    }
}