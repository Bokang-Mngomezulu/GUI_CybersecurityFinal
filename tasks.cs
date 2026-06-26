
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic; // Fixes List error
using System.Windows;
using System.Windows.Controls;

namespace Whitney
{
    public class tasks
    {
        // Global connection string variable to connect to the database
        string connection = @"Server=(localdb)\whitney_chatbot;Initial Catalog=whitney_task;Integrated Security=True;";

        // Method to test connection to the database
        public void test_connection()
        {
            SqlConnection connect = new SqlConnection(connection);
            try
            {
                connect.Open();
                MessageBox.Show("connected..");
                connect.Close();
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message);
            }
        }

        // Method to insert or store the tasks (Upgraded with Safe SQL Parameters)
        public void insert_task(string name, string description, string dueDate, string status)
        {
            string query = "INSERT INTO tasks_manager VALUES (@name, @desc, @date, @status)";

            try
            {
                using (SqlConnection connects = new SqlConnection(connection))
                {
                    connects.Open();
                    using (SqlCommand run_query = new SqlCommand(query, connects))
                    {
                        run_query.Parameters.AddWithValue("@name", name);
                        run_query.Parameters.AddWithValue("@desc", description);
                        run_query.Parameters.AddWithValue("@date", dueDate);
                        run_query.Parameters.AddWithValue("@status", status);

                        run_query.ExecuteNonQuery();
                    }
                    connects.Close();
                }

                //Logs successful creation of cybersecurity tasks
                App.LogAction($"Database: Successfully inserted new task entry: '{name}'.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save task: " + ex.Message);
            }
        }

        // Fetches rows dynamically out of SQL Server for taskViewer window
        public List<TaskItem> GetAllTasks()
        {
            List<TaskItem> taskList = new List<TaskItem>();
            string query = "SELECT task_name, task_description, task_dueDate, task_status FROM tasks_manager";

            try
            {
                using (SqlConnection connects = new SqlConnection(connection))
                {
                    connects.Open();
                    using (SqlCommand run_query = new SqlCommand(query, connects))
                    {
                        using (SqlDataReader reader = run_query.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                TaskItem task = new TaskItem
                                {
                                    Title = reader["task_name"].ToString(),
                                    Description = reader["task_description"].ToString(),
                                    DueDate = reader["task_dueDate"].ToString(),
                                    Status = reader["task_status"].ToString()
                                };
                                taskList.Add(task);
                            }
                        }
                    }
                    connects.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading tasks: " + ex.Message);
            }

            return taskList;
        }

        // Method to auto load the formatted text string summary details of tasks into the ListView
        public void load_tasks(ListView view_task)
        {
            // Retrieve your data model list array structures
            List<TaskItem> freshTasksList = GetAllTasks();

            if (view_task != null)
            {
                // Clear out any old elements to prevent list duplication bugs
                view_task.Items.Clear();

                // Counter to number your list records sequentially
                int taskNumber = 1;

                // Loop through each task record and build the exact descriptive string layout
                foreach (TaskItem task in freshTasksList)
                {
                    // Build the string statement matching your application window style
                    string taskDetailsLine = $"{taskNumber} {task.Title} with {task.Description} due on {task.DueDate} and is {task.Status}";

                    // Push the plain string straight into the UI ListView lines collection
                    view_task.Items.Add(taskDetailsLine);

                    taskNumber++;
                }
            }
        }

        // Updates a task's status 
        public void update_task_status(string taskTitle, string newStatus)
        {
            string query = "UPDATE tasks_manager SET task_status = @status WHERE task_name = @name";
            try
            {
                using (SqlConnection connects = new SqlConnection(connection))
                {
                    connects.Open();
                    using (SqlCommand run_query = new SqlCommand(query, connects))
                    {
                        run_query.Parameters.AddWithValue("@status", newStatus);
                        run_query.Parameters.AddWithValue("@name", taskTitle);
                        run_query.ExecuteNonQuery();
                    }
                }

                //Logs updates made to individual tasks
                App.LogAction($"Database: Updated task status for '{taskTitle}' to '{newStatus}'.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update execution error: " + ex.Message);
            }
        }

        // Deletes a specific task permanently from the database logs
        public void delete_task(string taskTitle)
        {
            string query = "DELETE FROM tasks_manager WHERE task_name = @name";
            try
            {
                using (SqlConnection connects = new SqlConnection(connection))
                {
                    connects.Open();
                    using (SqlCommand run_query = new SqlCommand(query, connects))
                    {
                        run_query.Parameters.AddWithValue("@name", taskTitle);
                        run_query.ExecuteNonQuery();
                    }
                }

                //Logs permanent drops from the database records table
                App.LogAction($"Database: Permanently removed task entry: '{taskTitle}'.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete execution error: " + ex.Message);
            }
        }
    }
}