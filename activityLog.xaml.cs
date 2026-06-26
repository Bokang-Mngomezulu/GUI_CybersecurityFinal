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

namespace Whitney
{
    /// <summary>
    /// Interaction logic for activityLog.xaml
    /// </summary>
    public partial class activityLog : Window
    {
        public activityLog()
        {
            InitializeComponent();

            // Populate the ListView automatically with all saved background logs
            PopulateLogView();
        }

        private void PopulateLogView()
        {
            show_activity.Items.Clear();

            if (App.GlobalLogs.Count == 0)
            {
                show_activity.Items.Add("System Notice: No activities recorded yet.");
            }
            else
            {
                foreach (string logItem in App.GlobalLogs)
                {
                    show_activity.Items.Add(logItem);
                }
            }
        }

        // The "Back" button event to return to your main window
        private void Backtomain(object sender, RoutedEventArgs e)
        {
            //Track user navigation back to the main dashboard
            Dialog mainDashboard = new Dialog();
            mainDashboard.Show();
            this.Close();
        }
    }
}
