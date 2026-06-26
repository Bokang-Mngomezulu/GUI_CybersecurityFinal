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
{//start of miniGame class
    /// <summary>
    /// Interaction logic for miniGame.xaml
    /// </summary>
    public partial class miniGame : Window
    {
        // Game state tracking fields
        private int quizScore = 0;
        private int activeQuestion = 0;
        private string currentCorrectAnswer = "";

        // Embedded 10-Question Bank Matrix
        private string[,] matchBank = new string[,]
        {
            { "What is 2FA?", "Two-Factor Authentication", "To-Find-All", "Two-Factor Authentication" },
            { "What does a firewall shield do?", "Block entry traffic", "Delete emails", "Block entry traffic" },
            { "What do you do with a suspicious link?", "Ignore/Report it", "Click it fast", "Ignore/Report it" },
            { "What does malware stand for?", "Malicious software", "Mainly hardware", "Malicious software" },
            { "Which protocol is secure for browsing?", "HTTPS", "HTTP", "HTTPS" },
            { "What is a network attack using fake sites called?", "Phishing", "Slamming", "Phishing" },
            { "What type of virus locks files for cash?", "Ransomware", "Spyware", "Ransomware" },
            { "What represents the weakest security link?", "Human error", "Strong routers", "Human error" },
            { "What creates ultra secure passwords?", "Passphrases", "Short words", "Passphrases" },
            { "What is an internal security threat called?", "Insider threat", "Outer breach", "Insider threat" }
        };

        public miniGame()
        {//start of miniGame constructor
            InitializeComponent();

            // Render the first question onto the UI list container right away
            showNextQuestion();
        }//end of miniGame constructor

        private void answer(object sender, RoutedEventArgs e)
        {//start of answer method

            string userAnswer = Question.Text.Trim();

            if (string.IsNullOrEmpty(userAnswer))
            {
                MessageBox.Show("Please type an answer before clicking Enter.", "Input Missing");
                return;
            }

            // Evaluate if user string input matches key flag answers text
            if (userAnswer.ToLower() == currentCorrectAnswer.ToLower())
            {
                quizScore++;
                mini_game.Items.Add("System: Correct choice configuration match verified.");
            }
            else
            {
                mini_game.Items.Add($"System: Option mismatched. Correct phrase was: {currentCorrectAnswer}");
            }

            // Increment row question pointer index forward
            activeQuestion++;
            Question.Clear();

            // Loop step iteration handler invocation block
            showNextQuestion();

        }//end of answer method

        private void showNextQuestion()
        {
            int totalQuestions = matchBank.GetLength(0);

            if (activeQuestion < totalQuestions)
            {
                string questionText = matchBank[activeQuestion, 0];
                string optA = matchBank[activeQuestion, 1];
                string optB = matchBank[activeQuestion, 2];
                currentCorrectAnswer = matchBank[activeQuestion, 3];

                // Render options layout cleanly down into the UI chat history panel tracker list
                mini_game.Items.Add("");
                mini_game.Items.Add($"Question {activeQuestion + 1} / {totalQuestions}: {questionText}");
                mini_game.Items.Add($"[Type your selection]: '{optA}' OR '{optB}'");

                // Automatically scroll the layout focus down to show active rows clearly
                mini_game.ScrollIntoView(mini_game.Items[mini_game.Items.Count - 1]);
            }
            else
            {
                // Terminal game engine conditions met (10/10 questions processed)
                mini_game.Items.Add("");
                mini_game.Items.Add("========================================");
                mini_game.Items.Add($"CHALLENGE ROUND COMPLETE! Final Score: {quizScore} / {totalQuestions}");
                mini_game.Items.Add("========================================");

                Question.IsEnabled = false;

                // for activity logging purposes, record the final score in the global log list
                App.LogAction($"Completed Cybersecurity Mini-Game. Scored: {quizScore} out of 10.");
            }
        }

    }
}
