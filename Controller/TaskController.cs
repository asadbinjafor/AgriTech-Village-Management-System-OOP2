using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using AgriTech_Village.Model;

namespace AgriTech_Village.Controller
{
    public class TaskController
    {
        Tasks tasks = new Tasks();

        public void AddTask(AgriTech_Village.Model.Task task)
        {
            tasks.AddTask(task);
        }

        public void UpdateTask(AgriTech_Village.Model.Task task)
        {
            tasks.UpdateTask(task);
        }

        public void UpdateTaskStatus(int taskId, string status)
        {
            tasks.UpdateTaskStatus(taskId, status);
        }

        public void DeleteTask(int taskId)
        {
            tasks.DeleteTask(taskId);
        }

        public List<AgriTech_Village.Model.Task> GetTasksByFarmer(string farmerId)
        {
            return tasks.GetTasksByFarmer(farmerId);
        }

        public List<AgriTech_Village.Model.Task> GetTasksByManager(string managerId)
        {
            return tasks.GetTasksByManager(managerId);
        }

        public List<AgriTech_Village.Model.Task> GetAllTasks()
        {
            return tasks.GetAllTasks();
        }

        public List<AgriTech_Village.Model.Task> GetPendingTasks()
        {
            return tasks.GetTasksByStatus("Pending");
        }

        public List<AgriTech_Village.Model.Task> GetCompletedTasks()
        {
            return tasks.GetTasksByStatus("Completed");
        }

        public List<AgriTech_Village.Model.Task> GetInProgressTasks()
        {
            return tasks.GetTasksByStatus("InProgress");
        }

        public void CompleteTask(int taskId)
        {
            tasks.UpdateTaskStatus(taskId, "Completed");
        }

        public void AssignTask(string taskTitle, string taskDescription, string assignedTo, string assignedBy, DateTime dueDate, string priority)
        {
            AgriTech_Village.Model.Task newTask = new AgriTech_Village.Model.Task(taskTitle, taskDescription, assignedTo, assignedBy, dueDate, priority);
            tasks.AddTask(newTask);
        }
    }
} 