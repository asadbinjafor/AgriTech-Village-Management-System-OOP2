using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriTech_Village.Model
{
    public class Inventory
    {
        private int inventoryId;
        private string itemName;
        private string itemType;
        private int quantity;
        private string unit;
        private decimal purchasePrice;
        private decimal sellingPrice;
        private string supplier;
        private DateTime? purchaseDate;
        private DateTime? expiryDate;
        private string addedBy;
        private DateTime addedDate;

        public Inventory() 
        { 
            this.addedDate = DateTime.Now;
            this.purchaseDate = DateTime.Now;
            this.expiryDate = DateTime.Now.AddMonths(6);
        }

        public Inventory(string itemName, string itemType, int quantity, string unit, decimal purchasePrice, decimal sellingPrice, string supplier, string addedBy)
        {
            this.ItemName = itemName;
            this.ItemType = itemType;
            this.Quantity = quantity;
            this.Unit = unit;
            this.PurchasePrice = purchasePrice;
            this.SellingPrice = sellingPrice;
            this.Supplier = supplier;
            this.PurchaseDate = DateTime.Now;
            this.ExpiryDate = DateTime.Now.AddMonths(6);
            this.AddedBy = addedBy;
            this.AddedDate = DateTime.Now;
        }

        public int InventoryId { get => inventoryId; set => inventoryId = value; }
        public int ItemId { get => inventoryId; set => inventoryId = value; }
        public string ItemName { get => itemName; set => itemName = value ?? ""; }
        public string ItemType { get => itemType; set => itemType = value ?? ""; }
        public int Quantity { get => quantity; set => quantity = value; }
        public string Unit { get => unit; set => unit = value ?? ""; }
        public decimal PurchasePrice { get => purchasePrice; set => purchasePrice = value; }
        public decimal SellingPrice { get => sellingPrice; set => sellingPrice = value; }
        public string Supplier { get => supplier; set => supplier = value ?? ""; }
        public DateTime? PurchaseDate 
        { 
            get => purchaseDate; 
            set => purchaseDate = value ?? DateTime.Now;
        }
        public DateTime? ExpiryDate 
        { 
            get => expiryDate; 
            set => expiryDate = value ?? DateTime.Now.AddMonths(6);
        }
        public string AddedBy { get => addedBy; set => addedBy = value ?? ""; }
        public DateTime AddedDate 
        { 
            get => addedDate; 
            set => addedDate = value == DateTime.MinValue ? DateTime.Now : value;
        }
    }
} 