using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriTech_Village.Model
{
    public class Crop
    {
        private int cropId;
        private string cropName;
        private string cropType;
        private string season;
        private decimal price;
        private int quantity;
        private string unit;
        private string description;
        private DateTime addedDate;

        public Crop() { }

        public Crop(string cropName, string cropType, string season, decimal price, int quantity, string unit, string description)
        {
            this.CropName = cropName;
            this.CropType = cropType;
            this.Season = season;
            this.Price = price;
            this.Quantity = quantity;
            this.Unit = unit;
            this.Description = description;
            this.AddedDate = DateTime.Now;
        }

        public int CropId { get => cropId; set => cropId = value; }
        public string CropName { get => cropName; set => cropName = value; }
        public string CropType { get => cropType; set => cropType = value; }
        public string Season { get => season; set => season = value; }
        public decimal Price { get => price; set => price = value; }
        public int Quantity { get => quantity; set => quantity = value; }
        public string Unit { get => unit; set => unit = value; }
        public string Description { get => description; set => description = value; }
        public DateTime AddedDate { get => addedDate; set => addedDate = value; }
    }
} 