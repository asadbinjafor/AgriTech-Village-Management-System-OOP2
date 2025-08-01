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
    public partial class ManagerHelp_Req : Form
    {
        private HelpRequestController helpRequestController;
        private string currentManagerId = "MGR001";
        
        public ManagerHelp_Req()
        {
            InitializeComponent();
            helpRequestController = new HelpRequestController();
        }

        private void ManagerHelp_Req_Load(object sender, EventArgs e)
        {
            LoadHelpRequests();
            SetupButtons();
        }
        
        private void SetupButtons()
        {
            button_send.Click += ButtonSend_Click;
        }
        
        private void LoadHelpRequests()
        {
            try
            {
                List<HelpRequest> helpRequests = helpRequestController.GetAllHelpRequests();
                
                dataGridView1.DataSource = null; 
                dataGridView1.DataSource = helpRequests;
                dataGridView1.Refresh();
                
                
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
                    if (dataGridView1.Columns["RequestedBy"] != null)
                        dataGridView1.Columns["RequestedBy"].HeaderText = "Requested By";
                    if (dataGridView1.Columns["Status"] != null)
                    {
                        dataGridView1.Columns["Status"].HeaderText = "Manager Task";
                    }
                    
                  
                    
                    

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
                            

                            if (row.Cells["Priority"] != null && row.Cells["Priority"].Value != null)
                            {
                                string priority = row.Cells["Priority"].Value.ToString();
                            if (priority.ToLower() == "high")
                            {
                                row.DefaultCellStyle.Font = new Font(dataGridView1.Font, FontStyle.Bold);
                                }
                            }
                        }
                    }
                }
                
                
                UpdateFormTitle(helpRequests);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading help requests: {ex.Message}\n\nStack trace: {ex.StackTrace}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void UpdateFormTitle(List<HelpRequest> requests)
        {
            int openCount = requests.Count(r => r.Status.ToLower() == "open" || r.Status.ToLower() == "pending");
            int totalCount = requests.Count;
            this.Text = $"Help Requests - {openCount} Open / {totalCount} Total";
        }

        private void ButtonComment_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow != null)
                {
                    int requestId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["RequestId"].Value);
                    string currentResolution = dataGridView1.CurrentRow.Cells["Resolution"].Value?.ToString() ?? "";
                    
                    string comment = Microsoft.VisualBasic.Interaction.InputBox("Enter your comment/resolution:", "Add Comment", currentResolution);
                    
                    if (!string.IsNullOrEmpty(comment))
                    {
                        helpRequestController.UpdateHelpRequestStatus(requestId, "InProgress", currentManagerId, comment);
                        MessageBox.Show("Comment added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadHelpRequests();
                    }
                }
                else
                {
                    MessageBox.Show("Please select a help request to comment on.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding comment: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonSend_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow != null)
                {
                    int requestId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["RequestId"].Value);
                    string currentStatus = dataGridView1.CurrentRow.Cells["Status"].Value?.ToString() ?? "";
                    
                    if (currentStatus.ToLower() != "resolved")
                    {
                        string resolution = Microsoft.VisualBasic.Interaction.InputBox("Enter resolution details:", "Resolve Request", "");
                        
                        if (!string.IsNullOrEmpty(resolution))
                        {
                            helpRequestController.UpdateHelpRequestStatus(requestId, "Resolved", currentManagerId, resolution);
                            MessageBox.Show("Help request resolved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadHelpRequests();
                        }
                    }
                    else
                    {
                        MessageBox.Show("This request is already resolved.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Please select a help request to resolve.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error resolving help request: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                
                

                string id = row.Cells["RequestId"].Value?.ToString() ?? "";
                string title = row.Cells["RequestTitle"].Value?.ToString() ?? "";
                string description = row.Cells["RequestDescription"].Value?.ToString() ?? "";
                string type = row.Cells["RequestType"].Value?.ToString() ?? "";
                string requestedBy = row.Cells["RequestedBy"].Value?.ToString() ?? "";
                string status = row.Cells["Status"].Value?.ToString() ?? "";
                

                string message = $"Help Request Details:\n\n" +
                               $"ID: {id}\n" +
                               $"Title: {title}\n" +
                               $"Description: {description}\n" +
                               $"Type: {type}\n" +
                               $"Requested By: {requestedBy}\n" +
                               $"Manager Task: {status}";
                
                MessageBox.Show(message, "Help Request Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
