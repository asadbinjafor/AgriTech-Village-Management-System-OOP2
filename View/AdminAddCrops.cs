using AgriTech_Village.Controller;
using AgriTech_Village.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace AgriTech_Village.View
{
    public partial class AdminAddCrops : Form
    {
        private CropController cropController;

        public AdminAddCrops()
        {
            InitializeComponent();
            cropController = new CropController();
            //InitializeDatePickers();
            textBox1.Enabled = false;
        }


        private void AdminAddCrops_Load(object sender, EventArgs e)
        {
            LoadCropsData();
        }

        /*private void InitializeDatePickers()
        {
            try
            {
                // Set all DateTimePicker controls to current date to ensure valid SQL DateTime range
                DateTime safeDate = DateTime.Now;

                if (dateTimePicker1 != null)
                {
                    dateTimePicker1.Value = safeDate;
                    dateTimePicker1.MinDate = new DateTime(1753, 1, 1);
                    dateTimePicker1.MaxDate = new DateTime(9999, 12, 31);
                }

                if (dateTimePicker2 != null)
                {
                    dateTimePicker2.Value = safeDate.AddDays(30); // Default harvest 30 days after planting
                    dateTimePicker2.MinDate = new DateTime(1753, 1, 1);
                    dateTimePicker2.MaxDate = new DateTime(9999, 12, 31);
                }

                if (dateTimePicker3 != null)
                {
                    dateTimePicker3.Value = safeDate.AddDays(15); // Default fertilization 15 days after planting
                    dateTimePicker3.MinDate = new DateTime(1753, 1, 1);
                    dateTimePicker3.MaxDate = new DateTime(9999, 12, 31);
                }
            }
            catch (Exception)
            {
                // If any error occurs during initialization, ignore it
            }
        }*/

        private void LoadCropsData()
        {
            try
            {
                List<Crop> crops = cropController.GetAllCrops();

                // Select only needed columns
                var filteredData = crops.Select(c => new
                {
                    c.CropId,
                    c.CropName,
                    Price = c.Price.ToString("F2"), // shows 80.00 instead of $80.00

                    c.Quantity,
                    c.Unit,
                    AddedDate = c.AddedDate.ToString("d") // format as "6/27/2025"
                }).ToList();

                dataGridView1.DataSource = filteredData;

                // Color code rows based on quantity (optional)
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.Cells["Quantity"].Value != null &&
                        int.TryParse(row.Cells["Quantity"].Value.ToString(), out int quantity))
                    {
                        if (quantity == 0)
                            row.DefaultCellStyle.BackColor = Color.LightCoral;
                        else if (quantity < 10)
                            row.DefaultCellStyle.BackColor = Color.LightYellow;
                        else
                            row.DefaultCellStyle.BackColor = Color.LightGreen;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading crops data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtName.Text = row.Cells["CropName"].Value?.ToString() ?? "";
                txtPrice.Text = row.Cells["Price"].Value?.ToString() ?? "";

                txtQuantity.Text = row.Cells["Quantity"].Value?.ToString() ?? "";

                txtQuantity_TextChanged(null, null); // Call manually to update total
            }
        }

        private void loginPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtName_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string priceText = txtPrice?.Text?.Replace("$", "").Trim();
                string quantityText = txtQuantity?.Text?.Trim();

                if (decimal.TryParse(priceText, out decimal price) && int.TryParse(quantityText, out int quantity))
                {
                    decimal total = price * quantity;
                    textBox1.Text = total.ToString("C2"); // Shows like $800.00
                }
                else
                {
                    textBox1.Text = ""; // Clear if input is invalid
                }
            }
            catch
            {
                textBox1.Text = "";
            }
        }

        private void dateTimePicker3_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtPrice_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnView_Click(object sender, EventArgs e)
        {
            LoadCropsData();
        }

        private void btnEdit_Click(object sender, EventArgs e)//update button click event
        {
            try
            {
                if (dataGridView1.CurrentRow != null && ValidateInput())
                {
                    int cropId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["CropId"].Value);

                    Crop updatedCrop = new Crop
                    {
                        CropId = cropId,
                        CropName = txtName?.Text ?? "",
                        CropType = "General", // Default type
                        Season = "All Season", // Default season
                        Price = decimal.Parse(txtPrice?.Text ?? "0"),
                        Quantity = int.Parse(txtQuantity?.Text ?? "0"),
                        Unit = "kg", // Default unit
                        Description = $"Updated: {DateTime.Now:d}",
                        AddedDate = DateTime.Now // Ensure valid AddedDate to prevent SqlDateTime overflow
                    };

                    cropController.UpdateCrop(updatedCrop);
                    MessageBox.Show("Crop updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadCropsData();
                    ClearForm();
                }
                else
                {
                    MessageBox.Show("Please select a crop to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating crop: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string searchTerm = txtSearch?.Text?.Trim();
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    List<Crop> crops = cropController.GetAllCrops();
                    var filteredCrops = crops.Where(c =>
                        c.CropName.ToLower().Contains(searchTerm.ToLower())
                    ).ToList();

                    dataGridView1.DataSource = filteredCrops;
                }
                else
                {
                    LoadCropsData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching crops: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            /* try
             {
                 if (ValidateInput())
                 {
                     // Safe date handling to avoid SqlDateTime overflow
                     string plantingDate = GetSafeDateString(dateTimePicker1?.Value);
                     string harvestDate = GetSafeDateString(dateTimePicker2?.Value);
                     string fertilizationDate = GetSafeDateString(dateTimePicker3?.Value);

                     Crop newCrop = new Crop
                     {
                         CropName = txtName?.Text ?? "",
                         CropType = "General", // Default type
                         Season = "All Season", // Default season  
                         Price = decimal.Parse(txtPrice?.Text ?? "0"),
                         Quantity = int.Parse(txtQuantity?.Text ?? "0"),
                         Unit = "kg", // Default unit
                         Description = $"Planted: {plantingDate}, Harvest: {harvestDate}, Fertilized: {fertilizationDate}",
                         AddedBy = "ADMIN001", // Should be from logged in user
                         AddedDate = DateTime.Now // Explicitly set to current date to avoid SqlDateTime overflow
                     };

                     cropController.AddCrop(newCrop);
                     MessageBox.Show("Crop added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                     LoadCropsData();
                     ClearForm();
                 }
             }
             catch (Exception ex)
             {
                 MessageBox.Show($"Error adding crop: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
             }*/
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtName?.Text) ||
                string.IsNullOrWhiteSpace(txtPrice?.Text) ||
                string.IsNullOrWhiteSpace(txtQuantity?.Text))
            {
                MessageBox.Show("Please fill all required fields (Crop Name, Price, Quantity).", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(txtPrice?.Text?.Replace("$", "").Trim(), out _))
            {
                MessageBox.Show("Please enter a valid price.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtQuantity?.Text, out _))
            {
                MessageBox.Show("Please enter a valid quantity.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Validate that DateTimePicker values are within valid SQL DateTime range
            //if (!IsValidSqlDateTime(dateTimePicker1?.Value) ||
            //    !IsValidSqlDateTime(dateTimePicker2?.Value) ||
            //     !IsValidSqlDateTime(dateTimePicker3?.Value))
            // {
            //     MessageBox.Show("One or more dates are outside the valid range. Please select dates between 1/1/1753 and 12/31/9999.", "Invalid Date Range", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //     InitializeDatePickers(); // Reset to safe values
            //      return false;
            //  }

            return true;
        }

        private void ClearForm()
        {
            txtName?.Clear();
            txtPrice?.Clear();
            txtQuantity?.Clear();
            txtSearch?.Clear();

            // Reset DateTimePicker controls to safe default values
            //InitializeDatePickers();

            txtName?.Focus();
        }

        private string GetSafeDateString(DateTime? dateValue)
        {
            try
            {
                if (dateValue == null)
                    return "Not Set";

                DateTime date = dateValue.Value;

                // Check if date is within valid SQL DateTime range (1/1/1753 to 12/31/9999)
                DateTime sqlMinDate = new DateTime(1753, 1, 1);
                DateTime sqlMaxDate = new DateTime(9999, 12, 31);

                if (date < sqlMinDate || date > sqlMaxDate)
                {
                    // Return current date if outside valid range
                    return DateTime.Now.ToString("d");
                }

                return date.ToString("d");
            }
            catch (Exception)
            {
                // If any error occurs, return current date
                return DateTime.Now.ToString("d");
            }
        }

        private bool IsValidSqlDateTime(DateTime? dateValue)
        {
            try
            {
                if (dateValue == null)
                    return true; // Null is acceptable

                DateTime date = dateValue.Value;

                // Check if date is within valid SQL DateTime range (1/1/1753 to 12/31/9999)
                DateTime sqlMinDate = new DateTime(1753, 1, 1);
                DateTime sqlMaxDate = new DateTime(9999, 12, 31);

                return date >= sqlMinDate && date <= sqlMaxDate;
            }
            catch (Exception)
            {
                // If any error occurs during validation, consider it invalid
                return false;
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click_1(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide(); // Hide current form
           
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

    }
}