using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AgriTech_Village.Model;

namespace AgriTech_Village.Controller
{
    public class HelpRequestController
    {
        HelpRequests helpRequests = new HelpRequests();

        public void AddHelpRequest(HelpRequest helpRequest)
        {
            helpRequests.AddHelpRequest(helpRequest);
        }

        public void UpdateHelpRequest(HelpRequest helpRequest)
        {
            helpRequests.UpdateHelpRequest(helpRequest);
        }

        public void UpdateHelpRequestStatus(int requestId, string status, string assignedTo = null, string resolution = null)
        {
            helpRequests.UpdateStatus(requestId, status, assignedTo, resolution);
        }

        public void UpdateStatus(int requestId, string status, string assignedTo = null, string resolution = null)
        {
            helpRequests.UpdateStatus(requestId, status, assignedTo, resolution);
        }

        public void AssignRequest(int requestId, string assignedTo)
        {
            helpRequests.AssignRequest(requestId, assignedTo);
        }

        public void DeleteHelpRequest(int requestId)
        {
            helpRequests.DeleteHelpRequest(requestId);
        }

        public HelpRequest GetHelpRequestById(int requestId)
        {
            return helpRequests.GetHelpRequestById(requestId);
        }

        public List<HelpRequest> GetAllHelpRequests()
        {
            return helpRequests.GetAllHelpRequests();
        }

        public List<HelpRequest> GetHelpRequestsByFarmer(string farmerId)
        {
            return helpRequests.GetRequestsByFarmer(farmerId);
        }

        public List<HelpRequest> GetRequestsByFarmer(string farmerId)
        {
            return helpRequests.GetRequestsByFarmer(farmerId);
        }

        public List<HelpRequest> GetRequestsByStatus(string status)
        {
            return helpRequests.GetRequestsByStatus(status);
        }

        public List<HelpRequest> GetRequestsByType(string requestType)
        {
            return helpRequests.GetRequestsByType(requestType);
        }

        public List<HelpRequest> GetAssignedRequests(string assignedTo)
        {
            return helpRequests.GetAssignedRequests(assignedTo);
        }

        public void CreateHelpRequest(string requestTitle, string requestDescription, string requestType, string requestedBy, string priority)
        {
            HelpRequest newRequest = new HelpRequest(requestTitle, requestDescription, requestType, requestedBy, priority);
            helpRequests.AddHelpRequest(newRequest);
        }

        public List<HelpRequest> GetOpenRequests()
        {
            return helpRequests.GetRequestsByStatus("Open");
        }

        public List<HelpRequest> GetInProgressRequests()
        {
            return helpRequests.GetRequestsByStatus("InProgress");
        }

        public List<HelpRequest> GetResolvedRequests()
        {
            return helpRequests.GetRequestsByStatus("Resolved");
        }

        public List<HelpRequest> GetClosedRequests()
        {
            return helpRequests.GetRequestsByStatus("Closed");
        }

        public void ResolveRequest(int requestId, string resolution, string resolvedBy)
        {
            helpRequests.UpdateStatus(requestId, "Resolved", resolvedBy, resolution);
        }

        public void CloseRequest(int requestId)
        {
            helpRequests.UpdateStatus(requestId, "Closed");
        }
    }
} 