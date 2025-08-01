using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;

namespace AgriTech_Village.Model
{
    public class Crops
    {
        SqlDbDataAccess sda = new SqlDbDataAccess();

        public void AddCrop(Crop crop)
        {
            SqlCommand cmd = sda.GetQuery("INSERT INTO Crops (CropName, CropType, Season, Price, Quantity, Unit, Description, AddedDate) VALUES (@cropName, @cropType, @season, @price, @quantity, @unit, @description, @addedDate);");
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@cropName", crop.CropName);
            cmd.Parameters.AddWithValue("@cropType", crop.CropType ?? "");
            cmd.Parameters.AddWithValue("@season", crop.Season ?? "");
            cmd.Parameters.AddWithValue("@price", crop.Price);
            cmd.Parameters.AddWithValue("@quantity", crop.Quantity);
            cmd.Parameters.AddWithValue("@unit", crop.Unit ?? "");
            cmd.Parameters.AddWithValue("@description", crop.Description ?? "");
            cmd.Parameters.AddWithValue("@addedDate", crop.AddedDate);

            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void UpdateCrop(Crop crop)
        {
            SqlCommand cmd = sda.GetQuery("UPDATE Crops SET CropName=@cropName, CropType=@cropType, Season=@season, Price=@price, Quantity=@quantity, Unit=@unit, Description=@description WHERE CropId=@cropId");
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@cropId", crop.CropId);
            cmd.Parameters.AddWithValue("@cropName", crop.CropName);
            cmd.Parameters.AddWithValue("@cropType", crop.CropType ?? "");
            cmd.Parameters.AddWithValue("@season", crop.Season ?? "");
            cmd.Parameters.AddWithValue("@price", crop.Price);
            cmd.Parameters.AddWithValue("@quantity", crop.Quantity);
            cmd.Parameters.AddWithValue("@unit", crop.Unit ?? "");
            cmd.Parameters.AddWithValue("@description", crop.Description ?? "");

            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void DeleteCrop(int cropId)
        {
            SqlCommand cmd = sda.GetQuery("DELETE FROM Crops WHERE CropId=@cropId");
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@cropId", cropId);

            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void UpdateQuantity(int cropId, int newQuantity)
        {
            SqlCommand cmd = sda.GetQuery("UPDATE Crops SET Quantity=@quantity WHERE CropId=@cropId");
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@cropId", cropId);
            cmd.Parameters.AddWithValue("@quantity", newQuantity);

            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public Crop GetCropById(int cropId)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Crops WHERE CropId=@cropId");
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@cropId", cropId);

            List<Crop> cropList = GetData(cmd);
            return cropList.Count > 0 ? cropList[0] : null;
        }

        public List<Crop> GetAllCrops()
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Crops ORDER BY AddedDate DESC");
            cmd.CommandType = CommandType.Text;
            return GetData(cmd);
        }

        public List<Crop> SearchCrops(string searchTerm)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Crops WHERE CropName LIKE @searchTerm OR CropType LIKE @searchTerm ORDER BY AddedDate DESC");
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@searchTerm", "%" + searchTerm + "%");
            return GetData(cmd);
        }

        public List<Crop> GetCropsBySeason(string season)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Crops WHERE Season=@season ORDER BY AddedDate DESC");
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@season", season);
            return GetData(cmd);
        }

        private List<Crop> GetData(SqlCommand cmd)
        {
            cmd.Connection.Open();
            SqlDataReader sdr = cmd.ExecuteReader();

            List<Crop> cropList = new List<Crop>();

            using (sdr)
            {
                while (sdr.Read())
                {
                    Crop c = new Crop();
                    c.CropId = sdr.GetInt32(0);
                    c.CropName = sdr.GetString(1);
                    c.CropType = sdr.IsDBNull(2) ? "" : sdr.GetString(2);
                    c.Season = sdr.IsDBNull(3) ? "" : sdr.GetString(3);
                    c.Price = sdr.IsDBNull(4) ? 0 : sdr.GetDecimal(4);
                    c.Quantity = sdr.IsDBNull(5) ? 0 : sdr.GetInt32(5);
                    c.Unit = sdr.IsDBNull(6) ? "" : sdr.GetString(6);
                    c.Description = sdr.IsDBNull(7) ? "" : sdr.GetString(7);
                    c.AddedDate = sdr.IsDBNull(9) ? DateTime.Now : sdr.GetDateTime(9);

                    cropList.Add(c);
                }
                sdr.Close();
            }

            cmd.Connection.Close();
            return cropList;
        }
    }
} 