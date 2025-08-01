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
    public partial class FarmerViewCrops : Form
    {
        private CropController cropController;

        public FarmerViewCrops()
        {
            InitializeComponent();
            cropController = new CropController();
        }

        private void LoadCropsData()
        {
            try
            {
                List<Crop> crops = cropController.GetAllCrops();

    
                var displayData = crops.Select(c => new
                {
                    c.CropId,
                    c.CropName,
                    Price = c.Price.ToString("C2"),
                    c.Quantity,
                    c.Unit
                }).ToList();

                dataGridView1.DataSource = displayData;

    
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


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidateInput())
                {
                    

                    Crop newCrop = new Crop
                    {
                        CropName = txtName?.Text ?? "",
                        CropType = "General",
                        Season = "All Season",
                        Price = 0,
                        Quantity = int.Parse(txtQuantity?.Text ?? "0"),
                        Unit = "kg",
                        AddedDate = DateTime.Now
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
            }
        }



        private void btnView_Click(object sender, EventArgs e)
        {
            LoadCropsData();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }



        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }



        private void FarmerViewCrops_Load_1(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }


        private void label2_Click(object sender, EventArgs e)
        {

        }
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtName?.Text) ||
    string.IsNullOrWhiteSpace(txtQuantity?.Text))
            {
                MessageBox.Show("Please fill all required fields (Crop Name and Quantity).", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtQuantity?.Text, out _))
            {
                MessageBox.Show("Please enter a valid quantity.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }



            return true;
        }

        private void ClearForm()
        {
            txtName?.Clear();
            txtPrice?.Clear();
            txtQuantity?.Clear();
            txtSearch?.Clear();



            txtName?.Focus();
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



        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow != null)
                {
                    int cropId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["CropId"].Value);
                    string cropName = dataGridView1.CurrentRow.Cells["CropName"].Value?.ToString() ?? "this crop";

                    DialogResult result = MessageBox.Show(
                        $"Are you sure you want to delete '{cropName}'?",
                        "Confirm Delete",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning
                    );

                    if (result == DialogResult.Yes)
                    {
                        cropController.DeleteCrop(cropId);
                        MessageBox.Show("Crop deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadCropsData();
                    }
                }
                else
                {
                    MessageBox.Show("Please select a crop to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting crop: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide(); 
         

        }
    }

}