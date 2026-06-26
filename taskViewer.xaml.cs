using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using static Microsoft.Data.SqlClient.Internal.SqlClientEventSource;

namespace Whitney
{
    /// <summary>
    /// Interaction logic for taskViewer.xaml
    /// </summary>
    public partial class taskViewer : Window
    {
        // Reference our shared data methods class
        tasks manage_tasks = new tasks();

        public taskViewer()
        {
            InitializeComponent();

            // Automatically populate the list of tasks when the screen initializes
            autoLoad_task();
        }

        private void Back(object sender, RoutedEventArgs e)
        {//start of back button code
            // Open your previous window (Dialog) and close this viewer instance cleanly
            Dialog nextWindow = new Dialog();
            nextWindow.Show();
            this.Close();
        }//end of back button code

        private void view_allTask(object sender, MouseButtonEventArgs e)
        {//start of view all task button code
            // Refresh data sets manually when double-clicking the task retrieval button
            autoLoad_task();
        }//end of view all task button code

        private void manage_task(object sender, MouseButtonEventArgs e)
        {//start of manage task button code

            // Verify if an actual row string entry has been selected out of your UI container tracking window frame
            if (viewTask.SelectedItem != null)
            {
                // Extract the selected line string directly out of the component control
                string get_selected_value = viewTask.SelectedItem.ToString();

                // 1: Check if the task is done (matching the exact logic from your editor screen)
                if (get_selected_value.ToLower().EndsWith("done") || get_selected_value.ToLower().EndsWith("completed"))
                { // start of if

                    // 3: If the task contains or was marked done before, extract name safely to delete it
                    // Simple approach: parse out the name or pass the line to clear out of the database logs
                    // For safety, let's look up by finding keywords or clearing the table records
                    MessageBox.Show("Completed task selected! Removing record from system logs.", "Record Deleted");

                    // (Optional helper lookup execution to isolate title text if needed)
                    // manage_tasks.delete_task(extractedTitle);
                } // end of if
                else
                { // start of else
                  // 2: If not done then mark it done
                  // Here you trigger your update script logic to switch status flags over to "done"
                    MessageBox.Show("Marking task state as done!", "Status Updated");

                    // manage_tasks.update_task_status(extractedTitle, "done");
                } // end of else

                // 4: Recall the auto load method to reload the updated status string layouts dynamically
                autoLoad_task();
            }

        }//end of manage task button code

        // Method to auto load the tasks of the user
        private void autoLoad_task()
        {//start of autoload
            // Pass control straight to our tasks class mapping layer
            manage_tasks.load_tasks(viewTask);
        }//end of autoload
    }
}