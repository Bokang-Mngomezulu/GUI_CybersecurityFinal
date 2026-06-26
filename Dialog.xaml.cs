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
    /// Interaction logic for Dialog.xaml
    /// </summary>
    public partial class Dialog : Window
    {
        public Dialog()
        {
            InitializeComponent();
        }

        private void addTask_click(object sender, MouseButtonEventArgs e)
        {
            //Track entry into the Task Manager setup window
            App.LogAction("Navigation: User opened the Task Creation Creator (taskManager) window.");

            //instance to open the chat window
            taskManager nextWindow = new taskManager();

            //shows the next window and hides the current one
            nextWindow.Show();

            //closes the current window
            this.Close();
        }

        private void questions(object sender, RoutedEventArgs e)
        {
            //Track entry into the standard chatbot query window
            App.LogAction("Navigation: User accessed the standard Chatbot Questions window.");

            //instance to open the chat window
            questions nextWindow = new questions();

            //shows the next window and hides the current one
            nextWindow.Show();

            //closes the current window
            this.Close();
        }//end of questions method

        private void taskViewer(object sender, MouseButtonEventArgs e)
        {
            //Track entry into the task list viewing panel
            App.LogAction("Navigation: User launched the Task Board Summary Viewer (taskViewer) dashboard.");

            //instance to open the chat window
            taskViewer nextWindow = new taskViewer();

            //shows the next window and hides the current one
            nextWindow.Show();

            //closes the current window
            this.Close();
        }

        private void Quiz(object sender, MouseButtonEventArgs e)
        {
            //Track entry into the 10-Question interactive trivia mini-game
            App.LogAction("Navigation: User launched the Cybersecurity Trivia Mini-Game window.");

            //instance to open the game window
            miniGame nextWindow = new miniGame();

            //shows the next window and hides the current one
            nextWindow.Show();

            //closes the current window
            this.Close();
        }

        private void Button_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            // ADDED: Track entry into the system action activity history list view window
            App.LogAction("Navigation: User double-clicked to view the System Audit Activity Logs.");

            //instance to open the game window
            activityLog nextWindow = new activityLog();

            //shows the next window and hides the current one
            nextWindow.Show();

            //closes the current window
            this.Close();
        }
    }
}
