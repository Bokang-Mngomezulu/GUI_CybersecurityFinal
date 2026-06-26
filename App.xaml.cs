using System.Configuration;
using System.Data;
using System.Windows;

namespace Whitney
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        // Global shared activity log list accessible by all windows
        public static List<string> GlobalLogs = new List<string>();

        // Simple helper method anyone can call to log an action
        public static void LogAction(string actionDescription)
        {
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            GlobalLogs.Add($"[{timestamp}] {actionDescription}");
        }
    }
}