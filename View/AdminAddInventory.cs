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
    public partial class AdminAddInventory : Form
    {
        private InventoryController inventoryController;
        private Inventory selectedItem;

        public AdminAddInventory()
        {
            InitializeComponent();
            inventoryController = new InventoryController();
        }

        private void AdminAddInventory_Load(object sender, EventArgs e)
        {
            LoadInventoryData();
        }

        private void LoadInventoryData()
        {
            try
            {
                List<Inventory> inventoryItems = inventoryController.GetAllInventoryItems();

                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.Columns.Clear();

                // Add only selected columns
                dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "InventoryId",
                    HeaderText = "Inventory ID",
                    Name = "InventoryId"
                });

                dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "ItemName",
                    HeaderText = "Item Name",
                    Name = "ItemName"
                });

                dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "ItemType",
                    HeaderText = "Category",
                    Name = "ItemType"
                });

                dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "Quantity",
                    HeaderText = "Quantity",
                    Name = "Quantity"
                });

                dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "PurchasePrice",
                    HeaderText = "Purchase Price",
                    Name = "PurchasePrice",
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }
                });

                dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "AddedDate",
                    HeaderText = "Added Date",
                    Name = "AddedDate"
                });

                dataGridView1.DataSource = inventoryItems;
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
                MessageBox.Show($"Error loading inventory data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidateInput())
                {
                    Inventory newItem = new Inventory
                    {
                        ItemName = txtItemName?.Text ?? "",
                        ItemType = txtCategory?.Text ?? "General",
                        Quantity = int.Parse(txtQuantity?.Text ?? "0"),
                        Unit = "pcs", // Default unit
                        PurchasePrice = decimal.Parse(txtPrice?.Text ?? "0"),
                        SellingPrice = decimal.Parse(txtPrice?.Text ?? "0") * 1.2m, // 20% markup
                        Supplier = "Default Supplier",
                        PurchaseDate = DateTime.Now,
                        ExpiryDate = DateTime.Now.AddMonths(6), // Default 6 months
                        AddedBy = "ADMIN001" // Should be from logged in user
                    };

                    inventoryController.AddInventoryItem(newItem);
                    MessageBox.Show("Inventory item added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadInventoryData();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding inventory item: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow != null && ValidateInput())
                {
                    int inventoryId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["InventoryId"].Value);

                    Inventory updatedItem = new Inventory
                    {
                        InventoryId = inventoryId,
                        ItemName = txtItemName?.Text ?? "",
                        ItemType = txtCategory?.Text ?? "",
                        Quantity = int.Parse(txtQuantity?.Text ?? "0"),
                        Unit = "pieces", // Default unit
                        PurchasePrice = decimal.Parse(txtPrice?.Text ?? "0"),
                        SellingPrice = decimal.Parse(txtPrice?.Text ?? "0") * 1.2m, // 20% markup
                        Supplier = "Default Supplier", // Default
                        PurchaseDate = DateTime.Now,
                        ExpiryDate = DateTime.Now.AddMonths(6) // Default 6 months
                    };

                    inventoryController.UpdateInventoryItem(updatedItem);
                    MessageBox.Show("Inventory item updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadInventoryData();
                    ClearForm();
                }
                else
                {
                    MessageBox.Show("Please select an item to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating inventory item: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            LoadInventoryData();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string searchTerm = txtSearch?.Text?.Trim();
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    List<Inventory> inventoryItems = inventoryController.GetAllInventoryItems();
                    var filteredItems = inventoryItems.Where(i =>
                        i.ItemName.ToLower().Contains(searchTerm.ToLower()) ||
                        i.ItemType.ToLower().Contains(searchTerm.ToLower()) ||
                        i.Supplier.ToLower().Contains(searchTerm.ToLower())
                    ).ToList();

                    dataGridView1.DataSource = filteredItems;
                }
                else
                {
                    LoadInventoryData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching inventory: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // Fill form fields with selected item data with null checks
                if (row.Cells["ItemName"] != null && txtItemName != null)
                    txtItemName.Text = row.Cells["ItemName"].Value?.ToString() ?? "";
                if (row.Cells["ItemType"] != null && txtCategory != null)
                    txtCategory.Text = row.Cells["ItemType"].Value?.ToString() ?? "";
                if (row.Cells["Quantity"] != null && txtQuantity != null)
                    txtQuantity.Text = row.Cells["Quantity"].Value?.ToString() ?? "";
                if (row.Cells["PurchasePrice"] != null && txtPrice != null)
                    txtPrice.Text = row.Cells["PurchasePrice"].Value?.ToString() ?? "";
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void txtItemName_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void loginPanel_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtItemName?.Text) ||
                string.IsNullOrWhiteSpace(txtQuantity?.Text) ||
                string.IsNullOrWhiteSpace(txtPrice?.Text))
            {
                MessageBox.Show("Please fill all required fields (Item Name, Quantity, Price).", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtQuantity?.Text, out _))
            {
                MessageBox.Show("Please enter a valid quantity.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(txtPrice?.Text, out _))
            {
                MessageBox.Show("Please enter a valid price.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            txtItemName?.Clear();
            txtCategory?.Clear();
            txtQuantity?.Clear();
            txtPrice?.Clear();
            txtSearch?.Clear();
            txtItemName?.Focus();
        }

        private void btnEdit_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow != null && ValidateInput())
                {
                    int inventoryId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["InventoryId"].Value);
                    Inventory updatedItem = new Inventory
                    {
                        InventoryId = inventoryId,
                        ItemName = txtItemName?.Text ?? "",
                        ItemType = txtCategory?.Text ?? "General",
                        Quantity = int.Parse(txtQuantity?.Text ?? "0"),
                        PurchasePrice = decimal.Parse(txtPrice?.Text ?? "0"),
                    };
                    inventoryController.UpdateInventoryItem(updatedItem);
                    MessageBox.Show("Inventory item updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadInventoryData();
                    ClearForm();

                }
                else
                {
                    MessageBox.Show("Please select an item to edit and ensure all fields are filled correctly.", "Invalid Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating inventory item: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide(); // Hide current form
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Hide(); // Hide current form
        }
    }
} 