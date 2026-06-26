using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Whitney
{
    /// <summary>
    /// Interaction logic for taskManager.xaml
    /// </summary>
    public partial class taskManager : Window
    {
        //create an instance for the class task
        //with an object name manage_tasks
        tasks manage_tasks = new tasks();

        //global variable to the task details
        string task_name, task_description, task_dueDate, task_status = string.Empty;

        public taskManager()
        {//start of the constructor for the taskManager class
            InitializeComponent();


            //call the testing method for the connection
            manage_tasks.test_connection();

        }//end of the constructor for the taskManager class

        private void addTask(object sender, RoutedEventArgs e)
        { // start of eventhandler addtask

            // Get and trim the user input
            string user_input = Task.Text.Trim();

            // Check if the input is completely empty
            if (string.IsNullOrEmpty(user_input))
            {
                MessageBox.Show("Please enter a command or task phrase before clicking send.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return; // Stop the execution early so empty fields aren't processed
            }

            //Check if user is adding a task
            if (user_input.ToLower().StartsWith("add task"))
            { // start of if add task
                // add the response to the listview as part of chats
                showTask.Items.Add("Great! I have added your task, would you like a reminder for it?");

                // filter to get task name
                task_name = user_input.Replace("add task", "").Trim();

                task_description = "assign to what the ai return when searching for the answer";
            } // end of if add task

            // Check if the user wants to set a reminder
            else if (user_input.ToLower().StartsWith("yes, remind me in"))
            { // start of if reminder
                // replace the prefix string to isolate the number segment
                string reminder = user_input.Replace("yes, remind me in", "");

                // get the number inside the reminder variable using Regex
                string days_number = Regex.Replace(reminder, @"[^0-9]", "");

                if (!string.IsNullOrEmpty(days_number))
                {
                    // cast the days_number string to an integer safely
                    int days = int.Parse(days_number);

                    // add the days the user chose to do the task to the current date
                    DateTime user_reminder = DateTime.Now.AddDays(days);

                    // format the date like: June 26 2026
                    string format_date = user_reminder.ToString("MMMM dd yyyy");

                    // assign the formatted properties
                    task_dueDate = format_date;
                    task_status = "pending";

                    showTask.Items.Add("Good, I will remind you in " + days + " days, on " + format_date + ".");

                    // call the database insert method to store the data permanently
                    manage_tasks.insert_task(task_name, task_description, task_dueDate, task_status);
                }
            } // end of if reminder

            //Clear the input text box ready for the next entry
            Task.Clear();
            Task.Focus(); // Puts the typing cursor back in the box automatically
        } // end of eventhandler addtask
    }
}
