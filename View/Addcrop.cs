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
    public partial class Addcrop : Form
    {
        private CropController cropController;

        public Addcrop()
        {
            InitializeComponent();
            cropController = new CropController();
        }

        private void Addcrop_Load(object sender, EventArgs e)
        {
            LoadCropsData();
            InitializeComboBoxes();
        }

        private void InitializeComboBoxes()
        {

        }

        private void LoadCropsData()
        {
            try
            {
                List<Crop> crops = cropController.GetAllCrops();
                dataGridView1.DataSource = crops;


                if (dataGridView1.Columns.Count > 0)
                {
                    dataGridView1.Columns["CropId"].HeaderText = "ID";
                    dataGridView1.Columns["CropName"].HeaderText = "Crop Name";
                    dataGridView1.Columns["CropType"].HeaderText = "Type";
                    dataGridView1.Columns["Season"].HeaderText = "Season";
                    dataGridView1.Columns["Price"].HeaderText = "Buying Price";
                    dataGridView1.Columns["Quantity"].HeaderText = "Quantity";
                    dataGridView1.Columns["Unit"].HeaderText = "Unit";
                    dataGridView1.Columns["Description"].HeaderText = "Description";


                    dataGridView1.Columns["Price"].DefaultCellStyle.Format = "C2";


                    if (dataGridView1.Columns["AddedBy"] != null)
                        dataGridView1.Columns["AddedBy"].Visible = false;
                    if (dataGridView1.Columns["AddedDate"] != null)
                        dataGridView1.Columns["AddedDate"].Visible = false;
                }


                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.Cells["Quantity"].Value != null)
                    {
                        int quantity = Convert.ToInt32(row.Cells["Quantity"].Value);
                        if (quantity == 0)
                        {
                            row.DefaultCellStyle.BackColor = Color.LightCoral;
                        }
                        else if (quantity < 10)
                        {
                            row.DefaultCellStyle.BackColor = Color.LightYellow;
                        }
                        else
                        {
                            row.DefaultCellStyle.BackColor = Color.LightGreen;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading crops data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker3_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtPrice_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidateInput())
                {
                    Crop newCrop = new Crop
                    {
                        CropName = txtName?.Text,
                        CropType = "General",
                        Season = "All Season",
                        Price = decimal.Parse(txtPrice?.Text ?? "0"),
                        Quantity = int.Parse(txtQuantity?.Text ?? "0"),
                        Unit = "kg",
                        Description = $"Planted: {dateTimePicker1.Value:d}, Harvest: {dateTimePicker2.Value:d}, Fertilized: {dateTimePicker3.Value:d}",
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >=0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];


                if (txtName != null) txtName.Text = row.Cells["CropName"].Value?.ToString();
                if (txtPrice != null) txtPrice.Text = row.Cells["Price"].Value?.ToString();
                if (txtQuantity != null) txtQuantity.Text = row.Cells["Quantity"].Value?.ToString();
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            LoadCropsData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow != null && ValidateInput())
                {
                    int cropId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["CropId"].Value);

                    Crop updatedCrop = new Crop
                    {
                        CropId = cropId,
                        CropName = txtName?.Text,
                        CropType = "General",
                        Season = "All Season",
                        Price = decimal.Parse(txtPrice?.Text ?? "0"),
                        Quantity = int.Parse(txtQuantity?.Text ?? "0"),
                        Unit = "kg",
                        Description = $"Updated: {DateTime.Now:d}"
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

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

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

            if (!decimal.TryParse(txtPrice?.Text, out _))
            {
                MessageBox.Show("Please enter a valid price.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
