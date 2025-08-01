using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;

namespace AgriTech_Village.Model
{
    public class HelpRequests
    {
        SqlDbDataAccess sda = new SqlDbDataAccess();

        public void AddHelpRequest(HelpRequest helpRequest)
        {
            SqlCommand cmd = sda.GetQuery("INSERT INTO HelpRequests (RequestTitle, RequestDescription, RequestType, RequestedBy, RequestDate, Status, Priority) VALUES (@requestTitle, @requestDescription, @requestType, @requestedBy, @requestDate, @status, @priority);");
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@requestTitle", helpRequest.RequestTitle);
            cmd.Parameters.AddWithValue("@requestDescription", helpRequest.RequestDescription);
            cmd.Parameters.AddWithValue("@requestType", helpRequest.RequestType ?? "");
            cmd.Parameters.AddWithValue("@requestedBy", helpRequest.RequestedBy);
            cmd.Parameters.AddWithValue("@requestDate", helpRequest.RequestDate);
            cmd.Parameters.AddWithValue("@status", helpRequest.Status);
            cmd.Parameters.AddWithValue("@priority", helpRequest.Priority);

            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void UpdateHelpRequest(HelpRequest helpRequest)
        {
            SqlCommand cmd = sda.GetQuery("UPDATE HelpRequests SET RequestTitle=@requestTitle, RequestDescription=@requestDescription, RequestType=@requestType, Priority=@priority WHERE RequestId=@requestId");
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@requestId", helpRequest.RequestId);
            cmd.Parameters.AddWithValue("@requestTitle", helpRequest.RequestTitle);
            cmd.Parameters.AddWithValue("@requestDescription", helpRequest.RequestDescription);
            cmd.Parameters.AddWithValue("@requestType", helpRequest.RequestType ?? "");
            cmd.Parameters.AddWithValue("@priority", helpRequest.Priority);

            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void UpdateStatus(int requestId, string status, string assignedTo = null, string resolution = null)
        {
            string query = "UPDATE HelpRequests SET Status=@status";
            
            if (!string.IsNullOrEmpty(assignedTo))
                query += ", AssignedTo=@assignedTo";
                
            if (!string.IsNullOrEmpty(resolution))
                query += ", Resolution=@resolution, ResolvedDate=@resolvedDate";
                
            query += " WHERE RequestId=@requestId";

            SqlCommand cmd = sda.GetQuery(query);
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@requestId", requestId);
            cmd.Parameters.AddWithValue("@status", status);
            
            if (!string.IsNullOrEmpty(assignedTo))
                cmd.Parameters.AddWithValue("@assignedTo", assignedTo);
                
            if (!string.IsNullOrEmpty(resolution))
            {
                cmd.Parameters.AddWithValue("@resolution", resolution);
                cmd.Parameters.AddWithValue("@resolvedDate", DateTime.Now);
            }

            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void AssignRequest(int requestId, string assignedTo)
        {
            SqlCommand cmd = sda.GetQuery("UPDATE HelpRequests SET AssignedTo=@assignedTo, Status='InProgress' WHERE RequestId=@requestId");
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@requestId", requestId);
            cmd.Parameters.AddWithValue("@assignedTo", assignedTo);

            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void DeleteHelpRequest(int requestId)
        {
            SqlCommand cmd = sda.GetQuery("DELETE FROM HelpRequests WHERE RequestId=@requestId");
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@requestId", requestId);

            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public HelpRequest GetHelpRequestById(int requestId)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM HelpRequests WHERE RequestId=@requestId");
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@requestId", requestId);

            List<HelpRequest> requestList = GetData(cmd);
            return requestList.Count > 0 ? requestList[0] : null;
        }

        public List<HelpRequest> GetAllHelpRequests()
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM HelpRequests ORDER BY RequestDate DESC");
            cmd.CommandType = CommandType.Text;
            return GetData(cmd);
        }

        public List<HelpRequest> GetRequestsByFarmer(string farmerId)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM HelpRequests WHERE RequestedBy=@farmerId ORDER BY RequestDate DESC");
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@farmerId", farmerId);
            return GetData(cmd);
        }

        public List<HelpRequest> GetRequestsByStatus(string status)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM HelpRequests WHERE Status=@status ORDER BY RequestDate DESC");
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@status", status);
            return GetData(cmd);
        }

        public List<HelpRequest> GetRequestsByType(string requestType)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM HelpRequests WHERE RequestType=@requestType ORDER BY RequestDate DESC");
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@requestType", requestType);
            return GetData(cmd);
        }

        public List<HelpRequest> GetAssignedRequests(string assignedTo)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM HelpRequests WHERE AssignedTo=@assignedTo ORDER BY RequestDate DESC");
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@assignedTo", assignedTo);
            return GetData(cmd);
        }

        private List<HelpRequest> GetData(SqlCommand cmd)
        {
            cmd.Connection.Open();
            SqlDataReader sdr = cmd.ExecuteReader();

            List<HelpRequest> requestList = new List<HelpRequest>();

            using (sdr)
            {
                while (sdr.Read())
                {
                    HelpRequest h = new HelpRequest();
                    h.RequestId = sdr.GetInt32(0);
                    h.RequestTitle = sdr.GetString(1);
                    h.RequestDescription = sdr.GetString(2);
                    h.RequestType = sdr.IsDBNull(3) ? "" : sdr.GetString(3);
                    h.RequestedBy = sdr.GetString(4);
                    h.RequestDate = sdr.GetDateTime(5);
                    h.Status = sdr.GetString(6);
                    h.Priority = sdr.IsDBNull(7) ? "" : sdr.GetString(7);
                    h.AssignedTo = sdr.IsDBNull(8) ? "" : sdr.GetString(8);
                    h.ResolvedDate = sdr.IsDBNull(9) ? null : sdr.GetDateTime(9);
                    h.Resolution = sdr.IsDBNull(10) ? "" : sdr.GetString(10);

                    requestList.Add(h);
                }
                sdr.Close();
            }

            cmd.Connection.Close();
            return requestList;
        }
    }
} 