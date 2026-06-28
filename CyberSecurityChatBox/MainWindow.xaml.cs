using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace CybersecurityChatbot
{
    public partial class MainWindow : Window
    {
        // Managers
        private readonly TaskManager _taskManager = new TaskManager();
        private readonly QuizManager _quizManager = new QuizManager();
        private readonly ActivityLogger _logger = ActivityLogger.Instance;

        // Quiz state
        private string _selectedAnswer = null;
        private bool _answered = false;

        // Chat memory (for follow-up)
        private string _lastTopic = "";

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Ensure database is created
            using var db = new ApplicationDbContext();
            db.Database.EnsureCreated();

            // Load tasks and logs into UI
            RefreshTaskList();
            RefreshLogList();

            // Send welcome message
            AppendChatMessage("Bot: Welcome to CyberGuard Assistant! I can help with cybersecurity tips, tasks, and quizzes.");
            AppendChatMessage("Bot: What's your name? (I'll remember it)");
        }

        // ---------- CHAT ----------
        private void BtnSend_Click(object sender, RoutedEventArgs e)
        {
            string input = txtChatInput.Text.Trim();
            if (string.IsNullOrEmpty(input)) return;

            AppendChatMessage("You: " + input);
            txtChatInput.Clear();

            // Process input
            string response = ProcessInput(input);
            AppendChatMessage("Bot: " + response);
        }

        private string ProcessInput(string input)
        {
            string lower = input.ToLower().Trim();

            // --- Intent detection (NLP) ---

            // 1. Task intent
            if (lower.Contains("add task") || lower.Contains("add a task") || lower.Contains("create task") ||
                (lower.Contains("enable") && lower.Contains("factor")) ||
                (lower.Contains("set up") && lower.Contains("authentication")))
            {
                string title = input;
                foreach (var phrase in new[] { "add task", "add a task", "create task", "i need to", "enable", "set up" })
                {
                    if (title.ToLower().Contains(phrase))
                        title = title.Substring(title.ToLower().IndexOf(phrase) + phrase.Length).Trim();
                }
                if (string.IsNullOrEmpty(title)) title = "cybersecurity task";
                var result = _taskManager.AddTask(title, "Added via chat", "");
                _logger.Log($"NLP recognised task intent from: '{input}'");
                RefreshTaskList();
                return result + " Would you like to set a reminder? (say 'remind me about X tomorrow')";
            }

            // 2. Reminder intent
            if (lower.Contains("remind me") || lower.Contains("reminder") || lower.Contains("set a reminder") || lower.Contains("don't forget"))
            {
                string reminderText = input.Replace("remind me", "").Replace("reminder", "").Replace("set a reminder", "").Trim();
                if (string.IsNullOrEmpty(reminderText)) reminderText = "something";
                _logger.Log($"Reminder set: '{reminderText}'");
                return $"I'll remind you about '{reminderText}'. (Note: actual reminder logic is not implemented yet, but it's logged!)";
            }

            // 3. Quiz intent
            if (lower.Contains("start quiz") || lower.Contains("take quiz") || lower.Contains("quiz me") ||
                lower.Contains("test my knowledge") || lower.Contains("play the game"))
            {
                _quizManager.Reset();
                DisplayQuestion();
                _logger.Log("Quiz started");
                return "Starting the cybersecurity quiz! Answer each question.";
            }

            // 4. Log intent
            if (lower.Contains("show activity log") || lower.Contains("what have you done") ||
                lower.Contains("what did you do") || lower.Contains("show log") || lower.Contains("recent actions"))
            {
                return GetLogSummary(10);
            }

            // 5. Fallback to Part 2 logic (keywords, sentiment, memory)
            return ProcessFallback(input);
        }

        private string ProcessFallback(string input)
        {
            string lower = input.ToLower();

            // Simple sentiment detection (positive/negative)
            if (lower.Contains("worried") || lower.Contains("scared") || lower.Contains("anxious") || lower.Contains("concerned"))
            {
                _logger.Log("Sentiment detected: worried - provided reassurance");
                return "I understand your concern. Cybersecurity is important, and I'm here to help. Let's review some safety tips.";
            }

            // Keyword detection (cybersecurity topics)
            string[] keywords = { "password", "phishing", "privacy", "scam", "malware", "2fa", "two-factor" };
            foreach (var kw in keywords)
            {
                if (lower.Contains(kw))
                {
                    _lastTopic = kw;
                    _logger.Log($"Keyword matched: {kw} - response delivered");
                    return GetRandomTip(kw);
                }
            }

            // Memory follow-up
            if (lower.Contains("tell me more") || lower.Contains("more details") || lower.Contains("continue"))
            {
                if (!string.IsNullOrEmpty(_lastTopic))
                {
                    _logger.Log("Follow-up on topic: " + _lastTopic);
                    return $"Here's more about {_lastTopic}: ... (additional details here)";
                }
                return "I don't have a current topic. Ask me about password safety, phishing, etc.";
            }

            // If name asked
            if (lower.Contains("my name is") || lower.Contains("i am"))
            {
                string name = input.Replace("my name is", "").Replace("i am", "").Trim();
                if (!string.IsNullOrEmpty(name))
                {
                    _logger.Log($"User introduced as: {name}");
                    return $"Nice to meet you, {name}! How can I help you today?";
                }
            }

            // Default
            return "I'm not sure how to respond to that. Try asking about cybersecurity topics, tasks, or quizzes.";
        }

        private string GetRandomTip(string topic)
        {
            var tips = new Dictionary<string, string[]>
            {
                ["password"] = new[] { "Use strong passwords with at least 12 characters.", "Enable two-factor authentication wherever possible." },
                ["phishing"] = new[] { "Never click on suspicious links in emails.", "Always verify the sender's address before replying." },
                ["privacy"] = new[] { "Review your privacy settings on social media regularly.", "Avoid sharing personal information publicly." },
                ["scam"] = new[] { "Be wary of unsolicited calls asking for money.", "If it sounds too good to be true, it probably is." },
                ["malware"] = new[] { "Keep your antivirus software up to date.", "Don't download files from untrusted sources." },
                ["2fa"] = new[] { "Two-factor authentication adds an extra layer of security.", "Use authenticator apps instead of SMS for 2FA." }
            };

            if (tips.ContainsKey(topic))
            {
                var list = tips[topic];
                return list[new Random().Next(list.Length)];
            }
            return "Stay safe online! Always think before you click.";
        }

        // ---------- TASKS ----------
        private void BtnAddTask_Click(object sender, RoutedEventArgs e)
        {
            string title = txtTaskTitle.Text.Trim();
            string desc = txtTaskDesc.Text.Trim();
            string reminder = txtReminder.Text.Trim();
            if (string.IsNullOrEmpty(title)) return;

            var result = _taskManager.AddTask(title, desc, reminder);
            RefreshTaskList();
            AppendChatMessage($"Bot: {result} (added via task panel)");
            txtTaskTitle.Clear(); txtTaskDesc.Clear(); txtReminder.Clear();
        }

        private void BtnMarkComplete_Click(object sender, RoutedEventArgs e)
        {
            if (lstTasks.SelectedItem is Task task)
            {
                _taskManager.MarkAsComplete(task.Id);
                RefreshTaskList();
            }
        }

        private void BtnDeleteTask_Click(object sender, RoutedEventArgs e)
        {
            if (lstTasks.SelectedItem is Task task)
            {
                _taskManager.DeleteTask(task.Id);
                RefreshTaskList();
            }
        }

        private void RefreshTaskList()
        {
            lstTasks.ItemsSource = _taskManager.GetAllTasks();
        }

        // ---------- QUIZ ----------
        private void BtnSubmitQuiz_Click(object sender, RoutedEventArgs e)
        {
            if (_answered || _quizManager.IsFinished()) return;
            if (string.IsNullOrEmpty(_selectedAnswer)) return;

            bool correct = _quizManager.SubmitAnswer(_selectedAnswer);
            _answered = true;
            btnSubmitQuiz.IsEnabled = false;
            btnNextQuiz.Visibility = Visibility.Visible;

            string feedback = correct ? "✅ Correct!" : "❌ Incorrect.";
            var current = _quizManager.GetCurrentQuestion(); // after submission, index advanced
            if (current != null)
                feedback += " " + current.Explanation;
            txtFeedback.Text = feedback;
            txtFeedback.Foreground = correct ? Brushes.Green : Brushes.Red;

            // Log the quiz progress
            _logger.Log($"Quiz answered: {(correct ? "correct" : "incorrect")}");

            UpdateScoreDisplay();

            if (_quizManager.IsFinished())
            {
                txtQuestion.Text = "Quiz finished!";
                optionsPanel.ItemsSource = null;
                btnSubmitQuiz.IsEnabled = false;
                btnNextQuiz.Visibility = Visibility.Collapsed;
                txtFeedback.Text = $"Final score: {_quizManager.GetFinalScore()} - {_quizManager.GetFinalMessage()}";
                _logger.Log($"Quiz completed - score: {_quizManager.GetFinalScore()}");
            }
        }

        private void BtnNextQuiz_Click(object sender, RoutedEventArgs e)
        {
            _answered = false;
            _selectedAnswer = null;
            btnSubmitQuiz.IsEnabled = true;
            btnNextQuiz.Visibility = Visibility.Collapsed;
            txtFeedback.Text = "";
            if (!_quizManager.IsFinished())
                DisplayQuestion();
            else
            {
                txtQuestion.Text = "Quiz finished!";
                optionsPanel.ItemsSource = null;
                btnSubmitQuiz.IsEnabled = false;
                txtFeedback.Text = $"Final score: {_quizManager.GetFinalScore()} - {_quizManager.GetFinalMessage()}";
            }
        }

        private void BtnRestartQuiz_Click(object sender, RoutedEventArgs e)
        {
            _quizManager.Reset();
            _answered = false;
            _selectedAnswer = null;
            btnSubmitQuiz.IsEnabled = true;
            btnNextQuiz.Visibility = Visibility.Collapsed;
            txtFeedback.Text = "";
            DisplayQuestion();
            _logger.Log("Quiz restarted");
        }

        private void DisplayQuestion()
        {
            var q = _quizManager.GetCurrentQuestion();
            if (q == null) return;
            txtQuestion.Text = q.Question;
            optionsPanel.ItemsSource = q.Options;
            UpdateScoreDisplay();
        }

        private void UpdateScoreDisplay()
        {
            txtScore.Text = $"Score: {_quizManager.GetFinalScore()}"; // Show current score (will show "0 out of 10" if not finished)
        }

        private void Option_Checked(object sender, RoutedEventArgs e)
        {
            var rb = sender as RadioButton;
            _selectedAnswer = rb?.Content.ToString();
        }

        // ---------- LOGS ----------
        private void RefreshLogList()
        {
            var logs = _logger.GetRecentLogs(10);
            lstLogs.ItemsSource = logs.Select(l => $"{l.CreatedAt} - {l.Description}");
        }

        private string GetLogSummary(int count)
        {
            var logs = _logger.GetRecentLogs(count);
            var sb = new StringBuilder("Here's a summary of recent actions:\n");
            int i = 1;
            foreach (var log in logs)
                sb.AppendLine($"{i++}. {log.Description} [{log.CreatedAt}]");
            if (_logger.GetAllLogs().Count > count)
                sb.AppendLine("(Use the Log tab or say 'show more' to see all)");
            return sb.ToString();
        }

        private void BtnShowMore_Click(object sender, RoutedEventArgs e)
        {
            var allLogs = _logger.GetAllLogs();
            lstLogs.ItemsSource = allLogs.Select(l => $"{l.CreatedAt} - {l.Description}");
            btnShowMore.IsEnabled = false; // or change text to "Less"
        }

        // ---------- HELPERS ----------
        private void AppendChatMessage(string message)
        {
            lstChatMessages.Items.Add(message);
            lstChatMessages.ScrollIntoView(message);
        }
    }
}