using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AgriTech_Village.Model;

namespace AgriTech_Village.Controller
{
    public class InventoryController
    {
        Inventories inventories = new Inventories();

        public void AddInventory(Inventory inventory)
        {
            inventories.AddInventory(inventory);
        }

        public void AddInventoryItem(Inventory inventory)
        {
            inventories.AddInventory(inventory);
        }

        public void UpdateInventory(Inventory inventory)
        {
            inventories.UpdateInventory(inventory);
        }

        public void UpdateInventoryItem(Inventory inventory)
        {
            inventories.UpdateInventory(inventory);
        }

        public void DeleteInventory(int inventoryId)
        {
            inventories.DeleteInventory(inventoryId);
        }

        public void UpdateQuantity(int inventoryId, int newQuantity)
        {
            inventories.UpdateQuantity(inventoryId, newQuantity);
        }

        public Inventory GetInventoryById(int inventoryId)
        {
            return inventories.GetInventoryById(inventoryId);
        }

        public List<Inventory> GetAllInventory()
        {
            return inventories.GetAllInventory();
        }

        public List<Inventory> GetAllInventoryItems()
        {
            return inventories.GetAllInventory();
        }

        public List<Inventory> GetInventoryByType(string itemType)
        {
            return inventories.GetInventoryByType(itemType);
        }

        public List<Inventory> GetLowStockItems(int threshold = 10)
        {
            return inventories.GetLowStockItems(threshold);
        }

        public List<Inventory> GetExpiringItems(int daysFromNow = 30)
        {
            return inventories.GetExpiringItems(daysFromNow);
        }

        public void AddNewInventoryItem(string itemName, string itemType, int quantity, string unit, decimal purchasePrice, decimal sellingPrice, string supplier, string addedBy)
        {
            Inventory newItem = new Inventory(itemName, itemType, quantity, unit, purchasePrice, sellingPrice, supplier, addedBy);
            inventories.AddInventory(newItem);
        }

        public List<Inventory> GetSeeds()
        {
            return inventories.GetInventoryByType("Seeds");
        }

        public List<Inventory> GetFertilizers()
        {
            return inventories.GetInventoryByType("Fertilizer");
        }

        public List<Inventory> GetTools()
        {
            return inventories.GetInventoryByType("Tools");
        }

        public List<Inventory> GetEquipment()
        {
            return inventories.GetInventoryByType("Equipment");
        }
    }
} 