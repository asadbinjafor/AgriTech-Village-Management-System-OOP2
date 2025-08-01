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
    public partial class FarmerHelpRequest : Form
    {
        private HelpRequestController helpRequestController;
        private string currentFarmerId;

        public FarmerHelpRequest()
        {
            InitializeComponent();
            helpRequestController = new HelpRequestController();
            currentFarmerId = "FARM001";
        }


        public FarmerHelpRequest(string farmerUsername)
        {
            InitializeComponent();
            helpRequestController = new HelpRequestController();
            currentFarmerId = string.IsNullOrEmpty(farmerUsername) ? "FARM001" : farmerUsername;
        }

        private void FarmerHelpRequest_Load(object sender, EventArgs e)
        {
            LoadFarmerRequests();
        }

        private void LoadFarmerRequests()
        {
            try
            {
                List<HelpRequest> requests = helpRequestController.GetHelpRequestsByFarmer(currentFarmerId);
                dataGridView1.DataSource = requests;

                if (dataGridView1.Columns.Count > 0)
                {
                    if (dataGridView1.Columns["RequestId"] != null)
                        dataGridView1.Columns["RequestId"].HeaderText = "ID";
                    if (dataGridView1.Columns["RequestTitle"] != null)
                        dataGridView1.Columns["RequestTitle"].HeaderText = "Title";
                    if (dataGridView1.Columns["RequestDescription"] != null)
                        dataGridView1.Columns["RequestDescription"].HeaderText = "Description";
                    if (dataGridView1.Columns["RequestType"] != null)
                        dataGridView1.Columns["RequestType"].HeaderText = "Type";
                    if (dataGridView1.Columns["Status"] != null)
                        dataGridView1.Columns["Status"].HeaderText = "Status";
                    if (dataGridView1.Columns["Priority"] != null)
                        dataGridView1.Columns["Priority"].HeaderText = "Priority";
                    if (dataGridView1.Columns["RequestDate"] != null)
                        dataGridView1.Columns["RequestDate"].HeaderText = "Request Date";
                    if (dataGridView1.Columns["Resolution"] != null)
                        dataGridView1.Columns["Resolution"].HeaderText = "Resolution";

        
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (row.Cells["Status"] != null && row.Cells["Status"].Value != null)
                        {
                            string status = row.Cells["Status"].Value.ToString();
                            switch (status.ToLower())
                            {
                                case "open":
                                case "pending":
                                    row.DefaultCellStyle.BackColor = Color.LightYellow;
                                    break;
                                case "inprogress":
                                    row.DefaultCellStyle.BackColor = Color.LightBlue;
                                    break;
                                case "resolved":
                                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                                    break;
                                case "closed":
                                    row.DefaultCellStyle.BackColor = Color.LightGray;
                                    break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading help requests: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnsend_request_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidateInput())
                {
                    HelpRequest newRequest = new HelpRequest
                    {
                        RequestTitle = "Help Request",
                        RequestDescription = txtDescription?.Text ?? "",
                        RequestType = txtType?.Text ?? "General",
                        RequestedBy = currentFarmerId,
                        RequestDate = DateTime.Now,
                        Status = "Open",
                        Priority = "Medium",
                        AssignedTo = txtAssignedTo?.Text ?? "",
                        Resolution = ""
                    };

                    helpRequestController.AddHelpRequest(newRequest);
                    MessageBox.Show("Help request sent successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadFarmerRequests();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error sending help request: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnSend_Click(object sender, EventArgs e)
        {
            btnsend_request_Click(sender, e);
        }


        private void btnaccept_request_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow != null)
                {
                    int requestId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["RequestId"].Value);
                    string currentStatus = dataGridView1.CurrentRow.Cells["Status"].Value?.ToString() ?? "";

                    if (currentStatus.ToLower() == "open")
                    {
                        helpRequestController.UpdateHelpRequestStatus(requestId, "InProgress", currentFarmerId, "Request accepted by farmer");
                        MessageBox.Show("Help request accepted!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadFarmerRequests();
                    }
                    else
                    {
                        MessageBox.Show("Only open requests can be accepted.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Please select a request to accept.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error accepting request: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

    
                string title = row.Cells["RequestTitle"]?.Value?.ToString() ?? "";
                string description = row.Cells["RequestDescription"]?.Value?.ToString() ?? "";
                string type = row.Cells["RequestType"]?.Value?.ToString() ?? "";
                string status = row.Cells["Status"]?.Value?.ToString() ?? "";
                string priority = row.Cells["Priority"]?.Value?.ToString() ?? "";
                string requestDate = row.Cells["RequestDate"]?.Value?.ToString() ?? "";

                string resolution = row.Cells["Resolution"]?.Value?.ToString() ?? "";

                string message = $"Help Request Details:\n\n" +
                               $"Title: {title}\n" +
                               $"Description: {description}\n" +
                               $"Type: {type}\n" +
                               $"Status: {status}\n" +
                               $"Priority: {priority}\n" +
                               $"Request Date: {requestDate}\n" +
                               $"Resolution: {resolution}";

                MessageBox.Show(message, "Help Request Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView1_CellContentClick_1(sender, e);
        }


        private void txtAssignedTo_TextChanged_1(object sender, EventArgs e)
        {
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtDescription?.Text))
            {
                MessageBox.Show("Please enter a description for your help request.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            txtDescription?.Clear();
            txtType?.Clear();
            txtAssignedTo?.Clear();
            txtDescription?.Focus();
        }

        private void loginPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide(); 
        }
    }
} 