using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;

namespace AgriTech_Village.Model
{
    public class Inventories
    {
        SqlDbDataAccess sda = new SqlDbDataAccess();

        public void AddInventory(Inventory inventory)
        {
            SqlCommand cmd = sda.GetQuery("INSERT INTO Inventory (ItemName, ItemType, Quantity, Unit, PurchasePrice, SellingPrice, Supplier, PurchaseDate, ExpiryDate, AddedBy, AddedDate) VALUES (@itemName, @itemType, @quantity, @unit, @purchasePrice, @sellingPrice, @supplier, @purchaseDate, @expiryDate, @addedBy, @addedDate);");
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@itemName", inventory.ItemName);
            cmd.Parameters.AddWithValue("@itemType", inventory.ItemType ?? "");
            cmd.Parameters.AddWithValue("@quantity", inventory.Quantity);
            cmd.Parameters.AddWithValue("@unit", inventory.Unit ?? "");
            cmd.Parameters.AddWithValue("@purchasePrice", inventory.PurchasePrice);
            cmd.Parameters.AddWithValue("@sellingPrice", inventory.SellingPrice);
            cmd.Parameters.AddWithValue("@supplier", inventory.Supplier ?? "");
            cmd.Parameters.AddWithValue("@purchaseDate", (object)inventory.PurchaseDate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@expiryDate", (object)inventory.ExpiryDate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@addedBy", inventory.AddedBy ?? "");
            cmd.Parameters.AddWithValue("@addedDate", inventory.AddedDate);

            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void UpdateInventory(Inventory inventory)
        {
            SqlCommand cmd = sda.GetQuery("UPDATE Inventory SET ItemName=@itemName, ItemType=@itemType, Quantity=@quantity, Unit=@unit, PurchasePrice=@purchasePrice, SellingPrice=@sellingPrice, Supplier=@supplier, ExpiryDate=@expiryDate WHERE InventoryId=@inventoryId");
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@inventoryId", inventory.InventoryId);
            cmd.Parameters.AddWithValue("@itemName", inventory.ItemName);
            cmd.Parameters.AddWithValue("@itemType", inventory.ItemType ?? "");
            cmd.Parameters.AddWithValue("@quantity", inventory.Quantity);
            cmd.Parameters.AddWithValue("@unit", inventory.Unit ?? "");
            cmd.Parameters.AddWithValue("@purchasePrice", inventory.PurchasePrice);
            cmd.Parameters.AddWithValue("@sellingPrice", inventory.SellingPrice);
            cmd.Parameters.AddWithValue("@supplier", inventory.Supplier ?? "");
            cmd.Parameters.AddWithValue("@expiryDate", (object)inventory.ExpiryDate ?? DBNull.Value);

            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void DeleteInventory(int inventoryId)
        {
            SqlCommand cmd = sda.GetQuery("DELETE FROM Inventory WHERE InventoryId=@inventoryId");
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@inventoryId", inventoryId);

            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void UpdateQuantity(int inventoryId, int newQuantity)
        {
            SqlCommand cmd = sda.GetQuery("UPDATE Inventory SET Quantity=@quantity WHERE InventoryId=@inventoryId");
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@inventoryId", inventoryId);
            cmd.Parameters.AddWithValue("@quantity", newQuantity);

            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public Inventory GetInventoryById(int inventoryId)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Inventory WHERE InventoryId=@inventoryId");
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@inventoryId", inventoryId);

            List<Inventory> inventoryList = GetData(cmd);
            return inventoryList.Count > 0 ? inventoryList[0] : null;
        }

        public List<Inventory> GetAllInventory()
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Inventory ORDER BY AddedDate DESC");
            cmd.CommandType = CommandType.Text;
            return GetData(cmd);
        }

        public List<Inventory> GetInventoryByType(string itemType)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Inventory WHERE ItemType=@itemType ORDER BY AddedDate DESC");
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@itemType", itemType);
            return GetData(cmd);
        }

        public List<Inventory> GetLowStockItems(int threshold = 10)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Inventory WHERE Quantity <= @threshold ORDER BY Quantity ASC");
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@threshold", threshold);
            return GetData(cmd);
        }

        public List<Inventory> GetExpiringItems(int daysFromNow = 30)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Inventory WHERE ExpiryDate <= @expiryDate AND ExpiryDate IS NOT NULL ORDER BY ExpiryDate ASC");
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@expiryDate", DateTime.Now.AddDays(daysFromNow));
            return GetData(cmd);
        }

        private List<Inventory> GetData(SqlCommand cmd)
        {
            cmd.Connection.Open();
            SqlDataReader sdr = cmd.ExecuteReader();

            List<Inventory> inventoryList = new List<Inventory>();

            using (sdr)
            {
                while (sdr.Read())
                {
                    Inventory i = new Inventory();
                    i.InventoryId = sdr.GetInt32(0);
                    i.ItemName = sdr.GetString(1);
                    i.ItemType = sdr.IsDBNull(2) ? "" : sdr.GetString(2);
                    i.Quantity = sdr.GetInt32(3);
                    i.Unit = sdr.IsDBNull(4) ? "" : sdr.GetString(4);
                    i.PurchasePrice = sdr.IsDBNull(5) ? 0 : sdr.GetDecimal(5);
                    i.SellingPrice = sdr.IsDBNull(6) ? 0 : sdr.GetDecimal(6);
                    i.Supplier = sdr.IsDBNull(7) ? "" : sdr.GetString(7);
                    i.PurchaseDate = sdr.IsDBNull(8) ? null : sdr.GetDateTime(8);
                    i.ExpiryDate = sdr.IsDBNull(9) ? null : sdr.GetDateTime(9);
                    i.AddedBy = sdr.IsDBNull(10) ? "" : sdr.GetString(10);
                    i.AddedDate = sdr.IsDBNull(11) ? DateTime.Now : sdr.GetDateTime(11);

                    inventoryList.Add(i);
                }
                sdr.Close();
            }

            cmd.Connection.Close();
            return inventoryList;
        }
    }
} 