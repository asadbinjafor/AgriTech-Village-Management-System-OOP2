using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;

namespace AgriTech_Village.Model
{
    public class Tasks
    {
        SqlDbDataAccess sda = new SqlDbDataAccess();

        public void AddTask(Task task)
        {
            SqlCommand cmd = sda.GetQuery("INSERT INTO Tasks (TaskTitle, TaskDescription, AssignedTo, AssignedBy, AssignDate, DueDate, Status, Priority) VALUES (@taskTitle, @taskDescription, @assignedTo, @assignedBy, @assignDate, @dueDate, @status, @priority);");
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@taskTitle", task.TaskTitle);
            cmd.Parameters.AddWithValue("@taskDescription", task.TaskDescription ?? "");
            cmd.Parameters.AddWithValue("@assignedTo", task.AssignedTo);
            cmd.Parameters.AddWithValue("@assignedBy", task.AssignedBy);
            cmd.Parameters.AddWithValue("@assignDate", task.AssignDate);
            cmd.Parameters.AddWithValue("@dueDate", task.DueDate);
            cmd.Parameters.AddWithValue("@status", task.Status);
            cmd.Parameters.AddWithValue("@priority", task.Priority);

            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void UpdateTaskStatus(int taskId, string status)
        {
            SqlCommand cmd = sda.GetQuery("UPDATE Tasks SET Status=@status, CompletedDate=@completedDate WHERE TaskId=@taskId");
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@taskId", taskId);
            cmd.Parameters.AddWithValue("@status", status);
            cmd.Parameters.AddWithValue("@completedDate", status == "Completed" ? DateTime.Now : (object)DBNull.Value);

            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void UpdateTask(Task task)
        {
            SqlCommand cmd = sda.GetQuery("UPDATE Tasks SET TaskTitle=@taskTitle, TaskDescription=@taskDescription, DueDate=@dueDate, Priority=@priority WHERE TaskId=@taskId");
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@taskId", task.TaskId);
            cmd.Parameters.AddWithValue("@taskTitle", task.TaskTitle);
            cmd.Parameters.AddWithValue("@taskDescription", task.TaskDescription ?? "");
            cmd.Parameters.AddWithValue("@dueDate", task.DueDate);
            cmd.Parameters.AddWithValue("@priority", task.Priority);

            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void DeleteTask(int taskId)
        {
            SqlCommand cmd = sda.GetQuery("DELETE FROM Tasks WHERE TaskId=@taskId");
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@taskId", taskId);

            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public List<Task> GetTasksByFarmer(string farmerId)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Tasks WHERE AssignedTo=@farmerId ORDER BY AssignDate DESC");
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@farmerId", farmerId);
            return GetData(cmd);
        }

        public List<Task> GetTasksByManager(string managerId)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Tasks WHERE AssignedBy=@managerId ORDER BY AssignDate DESC");
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@managerId", managerId);
            return GetData(cmd);
        }

        public List<Task> GetAllTasks()
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Tasks ORDER BY AssignDate DESC");
            cmd.CommandType = CommandType.Text;
            return GetData(cmd);
        }

        public List<Task> GetTasksByStatus(string status)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Tasks WHERE Status=@status ORDER BY AssignDate DESC");
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@status", status);
            return GetData(cmd);
        }

        private List<Task> GetData(SqlCommand cmd)
        {
            cmd.Connection.Open();
            SqlDataReader sdr = cmd.ExecuteReader();

            List<Task> taskList = new List<Task>();

            using (sdr)
            {
                while (sdr.Read())
                {
                    Task t = new Task();
                    t.TaskId = sdr.GetInt32(0);
                    t.TaskTitle = sdr.GetString(1);
                    t.TaskDescription = sdr.IsDBNull(2) ? "" : sdr.GetString(2);
                    t.AssignedTo = sdr.GetString(3);
                    t.AssignedBy = sdr.GetString(4);
                    t.AssignDate = sdr.GetDateTime(5);
                    t.DueDate = sdr.IsDBNull(6) ? DateTime.Now : sdr.GetDateTime(6);
                    t.Status = sdr.GetString(7);
                    t.Priority = sdr.GetString(8);
                    t.CompletedDate = sdr.IsDBNull(9) ? null : sdr.GetDateTime(9);

                    taskList.Add(t);
                }
                sdr.Close();
            }

            cmd.Connection.Close();
            return taskList;
        }
    }
} 