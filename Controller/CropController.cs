using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AgriTech_Village.Model;

namespace AgriTech_Village.Controller
{
    public class CropController
    {
        Crops crops = new Crops();

        public void AddCrop(Crop crop)
        {
            crops.AddCrop(crop);
        }

        public void UpdateCrop(Crop crop)
        {
            crops.UpdateCrop(crop);
        }

        public void DeleteCrop(int cropId)
        {
            crops.DeleteCrop(cropId);
        }

        public void UpdateQuantity(int cropId, int newQuantity)
        {
            crops.UpdateQuantity(cropId, newQuantity);
        }

        public Crop GetCropById(int cropId)
        {
            return crops.GetCropById(cropId);
        }

        public List<Crop> GetAllCrops()
        {
            return crops.GetAllCrops();
        }

        public List<Crop> SearchCrops(string searchTerm)
        {
            return crops.SearchCrops(searchTerm);
        }

        public List<Crop> GetCropsBySeason(string season)
        {
            return crops.GetCropsBySeason(season);
        }

        public void AddNewCrop(string cropName, string cropType, string season, decimal price, int quantity, string unit, string description)
        {
            Crop newCrop = new Crop(cropName, cropType, season, price, quantity, unit, description);
            crops.AddCrop(newCrop);
        }

        public List<Crop> GetAvailableCrops()
        {
            return crops.GetAllCrops().Where(c => c.Quantity > 0).ToList();
        }
    }
} 