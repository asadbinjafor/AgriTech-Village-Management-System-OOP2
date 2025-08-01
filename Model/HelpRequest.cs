using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriTech_Village.Model
{
    public class HelpRequest
    {
        private int requestId;
        private string requestTitle;
        private string requestDescription;
        private string requestType;
        private string requestedBy;
        private DateTime requestDate;
        private string status;
        private string priority;
        private string assignedTo;
        private DateTime? resolvedDate;
        private string resolution;

        public HelpRequest() { }

        public HelpRequest(string requestTitle, string requestDescription, string requestType, string requestedBy, string priority)
        {
            this.RequestTitle = requestTitle;
            this.RequestDescription = requestDescription;
            this.RequestType = requestType;
            this.RequestedBy = requestedBy;
            this.RequestDate = DateTime.Now;
            this.Status = "Open";
            this.Priority = priority;
        }

        public int RequestId { get => requestId; set => requestId = value; }
        public string RequestTitle { get => requestTitle; set => requestTitle = value; }
        public string RequestDescription { get => requestDescription; set => requestDescription = value; }
        public string RequestType { get => requestType; set => requestType = value; }
        public string RequestedBy { get => requestedBy; set => requestedBy = value; }
        public DateTime RequestDate { get => requestDate; set => requestDate = value; }
        public string Status { get => status; set => status = value; }
        public string Priority { get => priority; set => priority = value; }
        public string AssignedTo { get => assignedTo; set => assignedTo = value; }
        public DateTime? ResolvedDate { get => resolvedDate; set => resolvedDate = value; }
        public string Resolution { get => resolution; set => resolution = value; }
    }
} 