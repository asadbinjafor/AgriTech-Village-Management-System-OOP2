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
    public partial class AssignTask : Form
    {
        private TaskController taskController;
        private UserController userController;

        public AssignTask()
        {
            InitializeComponent();
            taskController = new TaskController();
            userController = new UserController();
        }

        private void AssignTask_Load(object sender, EventArgs e)
        {
            LoadTasksData();
            LoadFarmersIntoDropdown();
        }


        private void LoadFarmersIntoDropdown()
        {
            try
            {
    
                List<string> farmerIds = new List<string>
                {
                    "FARM001",
                    "FARM002",
                    "FARM003",
                    "farmer71",
                    "sesir1234"
                };

    
                if (txtEmployeeId != null)
                {
                    AutoCompleteStringCollection autoCompleteCollection = new AutoCompleteStringCollection();
                    autoCompleteCollection.AddRange(farmerIds.ToArray());

                    txtEmployeeId.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                    txtEmployeeId.AutoCompleteSource = AutoCompleteSource.CustomSource;
                    txtEmployeeId.AutoCompleteCustomSource = autoCompleteCollection;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading farmers: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTasksData()
        {
            try
            {
                List<AgriTech_Village.Model.Task> tasks = taskController.GetAllTasks();
                dataGridView1.DataSource = tasks;

    
                if (dataGridView1.Columns.Count > 0)
                {
                    dataGridView1.Columns["TaskId"].HeaderText = "ID";
                    dataGridView1.Columns["TaskTitle"].HeaderText = "Task Title";
                    dataGridView1.Columns["TaskDescription"].HeaderText = "Description";
                    dataGridView1.Columns["AssignedTo"].HeaderText = "Assigned To (Farmer ID)";
                    dataGridView1.Columns["AssignedBy"].HeaderText = "Assigned By (Manager)";
                    dataGridView1.Columns["Status"].HeaderText = "Status";
                    dataGridView1.Columns["Priority"].HeaderText = "Priority";
                    dataGridView1.Columns["AssignDate"].HeaderText = "Assign Date";
                    dataGridView1.Columns["DueDate"].HeaderText = "Due Date";

    
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (row.Cells["Status"].Value != null && row.Cells["Priority"].Value != null)
                        {
                            string status = row.Cells["Status"].Value.ToString();
                            string priority = row.Cells["Priority"].Value.ToString();

        
                            switch (status.ToLower())
                            {
                                case "pending":
                                    row.DefaultCellStyle.BackColor = Color.LightYellow;
                                    break;
                                case "inprogress":
                                    row.DefaultCellStyle.BackColor = Color.LightBlue;
                                    break;
                                case "completed":
                                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                                    break;
                            }

        
                            if (priority.ToLower() == "high")
                            {
                                row.DefaultCellStyle.Font = new Font(dataGridView1.Font, FontStyle.Bold);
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

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidateInput())
                {
                    AgriTech_Village.Model.Task newTask = new AgriTech_Village.Model.Task
                    {
                        TaskTitle = "Assigned Task", // Default title
                        TaskDescription = txtDescription?.Text ?? "",
                        AssignedTo = txtEmployeeId?.Text ?? "", // IMPORTANT: This is the Farmer ID (e.g., FARM001, farmer71, etc.)
                        AssignedBy = "MGR001", // Manager ID who assigns the task
                        Status = "Pending",
                        Priority = "Medium", // Default priority
                        AssignDate = dateTimePicker1.Value,
                        DueDate = dateTimePicker2.Value
                    };

                    taskController.AddTask(newTask);
                    MessageBox.Show("Task assigned successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadTasksData();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error assigning task: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow != null && ValidateInput())
                {
                    int taskId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["TaskId"].Value);

                    AgriTech_Village.Model.Task updatedTask = new AgriTech_Village.Model.Task
                    {
                        TaskId = taskId,
                        TaskTitle = "Updated Task", // Default title
                        TaskDescription = txtDescription?.Text ?? "",
                        AssignedTo = txtEmployeeId?.Text ?? "", // IMPORTANT: This is the Farmer ID being updated
                        Status = "Pending", // Default status
                        Priority = "Medium", // Default priority
                        DueDate = dateTimePicker2.Value
                    };

                    taskController.UpdateTask(updatedTask);
                    MessageBox.Show("Task updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadTasksData();
                    ClearForm();
                }
                else
                {
                    MessageBox.Show("Please select a task to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating task: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            LoadTasksData();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string searchTerm = txtSearch?.Text?.Trim();
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    List<AgriTech_Village.Model.Task> tasks = taskController.GetAllTasks();
                    var filteredTasks = tasks.Where(t =>
                        t.TaskDescription.ToLower().Contains(searchTerm.ToLower()) ||
                        t.AssignedTo.ToLower().Contains(searchTerm.ToLower()) // IMPORTANT: This searches by Farmer ID
                    ).ToList();

                    dataGridView1.DataSource = filteredTasks;
                }
                else
                {
                    LoadTasksData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching tasks: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // Fill form fields with selected task data
                if (txtDescription != null) txtDescription.Text = row.Cells["TaskDescription"].Value?.ToString() ?? "";
                if (txtEmployeeId != null) txtEmployeeId.Text = row.Cells["AssignedTo"].Value?.ToString() ?? ""; // IMPORTANT: This loads the Farmer ID
                if (row.Cells["AssignDate"].Value != null)
                    dateTimePicker1.Value = Convert.ToDateTime(row.Cells["AssignDate"].Value);
                if (row.Cells["DueDate"].Value != null)
                    dateTimePicker2.Value = Convert.ToDateTime(row.Cells["DueDate"].Value);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void txtDescription_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtEmployeeId_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtDescription?.Text) ||
                string.IsNullOrWhiteSpace(txtEmployeeId?.Text))
            {
                MessageBox.Show("Please fill all required fields (Description, Farmer ID).", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning); // CHANGED: Employee ID to Farmer ID
                return false;
            }

            // ADDED: Validate farmer ID format
            string farmerId = txtEmployeeId.Text.Trim();
            if (farmerId.Length < 3)
            {
                MessageBox.Show("Please enter a valid Farmer ID (e.g., FARM001, farmer71, sesir1234).", "Invalid Farmer ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (dateTimePicker2.Value <= dateTimePicker1.Value)
            {
                MessageBox.Show("Due date must be after assign date.", "Invalid Date", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            txtDescription?.Clear();
            txtEmployeeId?.Clear();
            txtSearch?.Clear();
            dateTimePicker1.Value = DateTime.Now;
            dateTimePicker2.Value = DateTime.Now.AddDays(7);
            txtDescription?.Focus();

            // ADDED: Show placeholder text to guide the manager
            if (txtEmployeeId != null)
            {
                txtEmployeeId.Text = "";
                txtEmployeeId.Tag = "Enter Farmer ID (e.g., FARM001, farmer71)"; // Placeholder hint
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide(); // Hide current form
        }
    }
}
