using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriTech_Village.Model
{
    public class Task
    {
        private int taskId;
        private string taskTitle;
        private string taskDescription;
        private string assignedTo;
        private string assignedBy;
        private DateTime assignDate;
        private DateTime dueDate;
        private string status;
        private string priority;
        private DateTime? completedDate;

        public Task() { }

        public Task(string taskTitle, string taskDescription, string assignedTo, string assignedBy, DateTime dueDate, string priority)
        {
            this.TaskTitle = taskTitle;
            this.TaskDescription = taskDescription;
            this.AssignedTo = assignedTo;
            this.AssignedBy = assignedBy;
            this.AssignDate = DateTime.Now;
            this.DueDate = dueDate;
            this.Status = "Pending";
            this.Priority = priority;
        }

        public int TaskId { get => taskId; set => taskId = value; }
        public string TaskTitle { get => taskTitle; set => taskTitle = value; }
        public string TaskDescription { get => taskDescription; set => taskDescription = value; }
        public string AssignedTo { get => assignedTo; set => assignedTo = value; }
        public string AssignedBy { get => assignedBy; set => assignedBy = value; }
        public DateTime AssignDate { get => assignDate; set => assignDate = value; }
        public DateTime DueDate { get => dueDate; set => dueDate = value; }
        public string Status { get => status; set => status = value; }
        public string Priority { get => priority; set => priority = value; }
        public DateTime? CompletedDate { get => completedDate; set => completedDate = value; }
    }
} 