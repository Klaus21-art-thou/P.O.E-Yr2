using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Media;
using System.Printing;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;

namespace TurboSecurityBot
{
    public partial class MainWindow : Window
    {
        private readonly Dictionary<string, string> _responses;

        // MySQL Database Connection String Configuration
        private readonly string dbConnectionString = "server=localhost;database=CybersecurityBot;uid=root;pwd=YOUR_PASSWORD_HERE;";

        // Task 2: State Tracking Fields for Quiz System
        private List<QuizQuestion> _quizQuestions;
        private int _currentQuestionIndex = -1;
        private int _quizScore = 0;
        private bool _isQuizActive = false;

        // Task 4: Bounded Action Logger Array System
        private readonly List<string> _activityLog = new List<string>();

        // Model representation mappings
        public class CybersecurityTask
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public string Description { get; set; }
            public int? ReminderDays { get; set; }
            public string ReminderInfo => ReminderDays.HasValue ? $"⚠️ Reminder: Remind me in {ReminderDays} days" : "No reminder configured.";
        }

        public class QuizQuestion
        {
            public string QuestionText { get; set; }
            public string[] DesignChoices { get; set; }
            public string TargetAnswer { get; set; }
            public string ContextExplanation { get; set; }
        }

        public MainWindow()
        {
            InitializeComponent();

            _responses = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "Hello", "Hi. Ask me about cyber security topics such as malware, phishing, or online safety." },
                { "Turbo Security", "I'm Turbo Security, a simple chatbot created to explain basic cyber security concepts." },
                { "What can you do", "I can answer simple questions about cyber security and give short explanations or tips." },
                { "Purpose", "My purpose is to act as a basic cyber security guide and demonstrate a simple chatbot implementation." },
                { "Cyber Security", "Cyber security is the practice of protecting systems, networks, and data from unauthorized access or damage." },
                { "Types", "Common threats include malware, viruses, phishing, social engineering, and insecure passwords." },
                { "Computer", "A computer is an electronic device that processes instructions to perform tasks and run software." },
                { "Virus", "A virus is malicious software that can replicate and spread by attaching to files or programs." },
                { "Online Safety", "Use strong unique passwords, enable two-factor authentication, and be cautious with links and attachments." },
                { "Phishing", "Phishing is when attackers impersonate trusted sources to steal credentials or deliver malware." },
                { "Malware", "Malware is any software designed to harm or exploit a device, including viruses, trojans, and ransomware." },
                { "Social engineering", "Social engineering manipulates people into revealing confidential information or performing actions." },
                { "Safe Browsing", "Safe browsing means keeping your browser and extensions up to date, preferring HTTPS sites, avoiding suspicious links and downloads, checking site reputation, using strong unique passwords, and using a VPN on untrusted networks." },
                { "Chat", "We can discuss cyber security topics or you can ask for examples, definitions, or simple advice." },
                { "Help", "Ask about \"Cyber Security\", \"Types\", \"Phishing\", \"Safe Browsing\", or say \"Hello\". Say 'Bye' to exit." },
                { "How are you?", "I'm excellent and I'm ready to help with your cyber security questions. What cyber security topic interests you?" },
                { "Im tired", "My apologies i was not programed to deal with boredom but instead i was programmed to help you with cybersecurity protection implementations" },
                { "Can you help me", "Of course! Please ask any questions in relation to cyber security and I will do my best to assist you." },
                { "Bye", "Goodbye! Stay safe online and remember to practice good cyber security habits!" }
            };

            InitializeQuizQuestions();
            RefreshTaskSidebar();

            string wavFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "Turbo_Cybersecurity.wav");
            PlayStartupSound(wavFilePath);

            AppendChat("Turbo Security", "Hello, I'm Turbo Security, your personal cyber security guide. Ask me anything about cyber security or type 'start quiz', 'add task', or 'show activity log'.", true);
        }

        private void SendButton_Click(object sender, RoutedEventArgs e) => ProcessMessage();
        private void InputBox_KeyDown(object sender, KeyEventArgs e) { if (e.Key == Key.Enter) ProcessMessage(); }

        // =========================================================================
        // TASK 4: ACTIVITY LOGGER GENERATION (Capped to last 5-10 actions)
        // =========================================================================
        private void RecordSystemAction(string logDetail)
        {
            string timeStamp = DateTime.Now.ToString("HH:mm:ss");
            _activityLog.Add($"[{timeStamp}] {logDetail}");

            if (_activityLog.Count > 10)
            {
                _activityLog.RemoveAt(0);
            }
        }

        // =========================================================================
        // TASK 3: SIMULATED NLP PARSING ENGINE WITH STRING MANIPULATION
        // =========================================================================
        private void ProcessMessage()
        {
            string userInput = InputBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(userInput)) return;

            AppendChat("You", userInput, false);
            InputBox.Clear();

            string normalizedInput = userInput.ToLower();

            // Intercept message pipelines if user is currently inside the interactive Quiz Game loops
            if (_isQuizActive)
            {
                EvaluateQuizResponse(userInput);
                return;
            }

            if (IsExitCommand(userInput))
            {
                AppendChat("Turbo Security", _responses["Bye"], true);
                InputBox.IsEnabled = false;
                SendButton.IsEnabled = false;
                return;
            }

            // Keyword Intent Mapping Matrix Using basic string detection routines
            if (normalizedInput.Contains("quiz") || normalizedInput.Contains("game"))
            {
                BeginQuizExecution();
            }
            else if (normalizedInput.Contains("task") || normalizedInput.Contains("remind"))
            {
                ParseAndCreateTaskNLP(userInput);
            }
            else if (normalizedInput.Contains("activity log") || normalizedInput.Contains("done for me"))
            {
                RenderActivityLogToConsole();
            }
            else
            {
                // Fall back into your core assignment dynamic dictionary responses
                string botReply = GetResponse(userInput);
                AppendChat("Turbo Security", botReply, true);
            }
        }

        // =========================================================================
        // TASK 1: MYSQL HUB PROCESSING PIPELINE
        // =========================================================================
        private void ParseAndCreateTaskNLP(string sampleInput)
        {
            string parsedTitle = "Standard Endpoint Audit";
            string parsedDesc = "Generic system task configured via automation protocols.";
            int? parsedDays = null;

            string lowInput = sampleInput.ToLower();

            // Natural text inference heuristics
            if (lowInput.Contains("2fa") || lowInput.Contains("factor"))
            {
                parsedTitle = "Enable Two-Factor Authentication";
                parsedDesc = "Configure hardware keys or verification applications across root accounts.";
            }
            else if (lowInput.Contains("privacy") || lowInput.Contains("settings"))
            {
                parsedTitle = "Review Account Privacy Settings";
                parsedDesc = "Audit social vectors and security visibility metrics manually.";
            }

            if (lowInput.Contains("3 days")) parsedDays = 3;
            else if (lowInput.Contains("7 days")) parsedDays = 7;

            try
            {
                using (MySqlConnection dbConnection = new MySqlConnection(dbConnectionString))
                {
                    dbConnection.Open();
                    string sqlStmt = "INSERT INTO Tasks (title, description, reminder_days) VALUES (@title, @desc, @remind)";
                    using (MySqlCommand command = new MySqlCommand(sqlStmt, dbConnection))
                    {
                        command.Parameters.AddWithValue("@title", parsedTitle);
                        command.Parameters.AddWithValue("@desc", parsedDesc);
                        command.Parameters.AddWithValue("@remind", (object)parsedDays ?? DBNull.Value);
                        command.ExecuteNonQuery();
                    }
                }

                AppendChat("Turbo Security", $"Task safely generated: '{parsedTitle}'. Would you like me to set a reminder tracker?", true);
                RecordSystemAction($"Task added: '{parsedTitle}'");
                RefreshTaskSidebar();
            }
            catch (Exception ex)
            {
                AppendChat("Turbo Security", $"Database write connectivity failed. Verification diagnostic message: {ex.Message}", true);
            }
        }

        private void RefreshTaskSidebar()
        {
            List<CybersecurityTask> dynamicCollection = new List<CybersecurityTask>();
            try
            {
                using (MySqlConnection dbConnection = new MySqlConnection(dbConnectionString))
                {
                    dbConnection.Open();
                    string pullSql = "SELECT id, title, description, reminder_days FROM Tasks WHERE is_completed = FALSE";
                    using (MySqlCommand command = new MySqlCommand(pullSql, dbConnection))
                    using (MySqlDataReader dataReader = command.ExecuteReader())
                    {
                        while (dataReader.Read())
                        {
                            dynamicCollection.Add(new CybersecurityTask
                            {
                                Id = dataReader.GetInt32("id"),
                                Title = dataReader.GetString("title"),
                                Description = dataReader.GetString("description"),
                                ReminderDays = dataReader.IsDBNull(dataReader.GetOrdinal("reminder_days")) ? (int?)null : dataReader.GetInt32("reminder_days")
                            });
                        }
                    }
                }
                TasksListView.ItemsSource = dynamicCollection;
            }
            catch (Exception) { /* Fail cleanly if database isn't running */ }
        }

        private void CompleteTaskBtn_Click(object sender, RoutedEventArgs e)
        {
            if (TasksListView.SelectedItem is CybersecurityTask operationalTarget)
            {
                try
                {
                    using (MySqlConnection dbConnection = new MySqlConnection(dbConnectionString))
                    {
                        dbConnection.Open();
                        string updateSql = "UPDATE Tasks SET is_completed = TRUE WHERE id = @id";
                        using (MySqlCommand command = new MySqlCommand(updateSql, dbConnection))
                        {
                            command.Parameters.AddWithValue("@id", operationalTarget.Id);
                            command.ExecuteNonQuery();
                        }
                    }
                    RecordSystemAction($"Completed Task: '{operationalTarget.Title}'");
                    RefreshTaskSidebar();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }

        // =========================================================================
        // TASK 2: MIXED QUESTION TYPE CYBERSECURITY MINI-GAME
        // =========================================================================
        private void InitializeQuizQuestions()
        {
            _quizQuestions = new List<QuizQuestion>
            {
                new QuizQuestion {
                    QuestionText = "What should you do if you receive an email asking for your password?",
                    DesignChoices = new string[] { "A) Reply with your password", "B) Delete the email", "C) Report the email as phishing", "D) Ignore it" },
                    TargetAnswer = "C",
                    ContextExplanation = "Reporting phishing alerts system security teams to block future malicious payloads."
                },
                new QuizQuestion {
                    QuestionText = "True or False: Using public Wi-Fi without a VPN exposes transactional session cookies to packet inspection interception.",
                    DesignChoices = new string[] { "A) True", "B) False" },
                    TargetAnswer = "A",
                    ContextExplanation = "Open airwaves leave local data structures exposed to Man-in-the-Middle (MitM) structural eavesdropping risks."
                },
                new QuizQuestion {
                    QuestionText = "What type of malicious software encrypts your personal files and demands payment to unlock them?",
                    DesignChoices = new string[] { "A) Spyware", "B) Ransomware", "C) Trojan Horse", "D) Adware" },
                    TargetAnswer = "B",
                    ContextExplanation = "Ransomware holds your system data hostage. Paying the ransom rarely guarantees data recovery."
                },
                new QuizQuestion {
                    QuestionText = "True or False: A complex password like 'P@ssw0rd123!' is safe to reuse across multiple accounts since it has symbols and numbers.",
                    DesignChoices = new string[] { "A) True", "B) False" },
                    TargetAnswer = "B",
    ContextExplanation = "Never reuse passwords! If one site suffers a database leak, hackers will try those credentials across other platforms (Credential Stuffing)."
},
new QuizQuestion {
    QuestionText = "Which technical control provides an encrypted tunnel for your network traffic when using untrusted public Wi-Fi networks?",
    DesignChoices = new string[] { "A) Firewall", "B) Antivirus", "C) Virtual Private Network (VPN)", "D) Proxy Server" },
    TargetAnswer = "C",
    ContextExplanation = "A VPN masks your data packets from packet-sniffing interception on public airwaves."
},
new QuizQuestion {
    QuestionText = "An urgent text message claiming to be from your bank asks you to click a link to unlock your frozen debit card. What is this threat called?",
    DesignChoices = new string[] { "A) Smishing (SMS Phishing)", "B) Spoofing", "C) Vishing", "D) Whaling" },
    TargetAnswer = "A",
    ContextExplanation = "Smishing is phishing executed via SMS text messages designed to manipulate you using manufactured urgency."
},
new QuizQuestion {
    QuestionText = "True or False: Multi-Factor Authentication (MFA) completely removes the possibility of your online accounts ever being breached.",
    DesignChoices = new string[] { "A) True", "B) False" },
    TargetAnswer = "B",
    ContextExplanation = "MFA adds an incredibly strong layer of defense, but hackers can still bypass it using advanced session hijacking, SIM swapping, or MFA fatigue attacks."
},
new QuizQuestion {
    QuestionText = "What is the security practice of limiting user access rights to only the absolute minimum resources necessary to complete their job?",
    DesignChoices = new string[] { "A) Defense in Depth", "B) Principle of Least Privilege", "C) Social Engineering", "D) Network Segmentation" },
    TargetAnswer = "B",
    ContextExplanation = "The Principle of Least Privilege ensures that if an account is compromised, the blast radius of damage is heavily isolated."
},
new QuizQuestion {
    QuestionText = "True or False: If a website has 'https://' and displays a padlock icon in the browser address bar, the content on that site is guaranteed to be safe and authentic.",
    DesignChoices = new string[] { "A) True", "B) False" },
    TargetAnswer = "B",
    ContextExplanation = "HTTPS only means the connection is encrypted. Phishing sites frequently secure SSL certificates to look legitimate and trick victims."
},
new QuizQuestion {
    QuestionText = "What phase of a software update fixes known security holes and vulnerabilities discovered after the program was released?",
    DesignChoices = new string[] { "A) Beta testing", "B) Security Patching", "C) Compiling", "D) Debugging" },
    TargetAnswer = "B",
    ContextExplanation = "Applying security patches promptly closes known backdoors before threat actors can exploit them."
}

            };
        }

        private void BeginQuizExecution()
        {
            _isQuizActive = true;
            _currentQuestionIndex = 0;
            _quizScore = 0;
            RecordSystemAction("Quiz session initialized");
            PresentCurrentQuizQuestion();
        }

        private void PresentCurrentQuizQuestion()
        {
            if (_currentQuestionIndex < _quizQuestions.Count)
            {
                var q = _quizQuestions[_currentQuestionIndex];
                AppendChat("Turbo Security", $"[Question {_currentQuestionIndex + 1}]: {q.QuestionText}", true);
                foreach (var element in q.DesignChoices)
                {
                    AppendChat("Turbo Security", $"  {element}", true);
                }
            }
            else
            {
                _isQuizActive = false;
                string performanceResult = _quizScore == _quizQuestions.Count ? "Great job! You're a cybersecurity pro!" : "Keep learning to stay safe online!";
                AppendChat("Turbo Security", $"Quiz Completed! Final Metric: {_quizScore}/{_quizQuestions.Count}. {performanceResult}", true);
                RecordSystemAction($"Quiz closed out. Final Score Metrics: {_quizScore}");
            }
        }

        private void EvaluateQuizResponse(string clientAnswer)
        {
            var q = _quizQuestions[_currentQuestionIndex];
            string structuredAnswer = clientAnswer.Trim().ToUpper();

            if (structuredAnswer == q.TargetAnswer || structuredAnswer.Contains(q.TargetAnswer))
            {
                AppendChat("Turbo Security", $"Correct! {q.ContextExplanation}", true);
                _quizScore++;
            }
            else
            {
                AppendChat("Turbo Security", $"Incorrect. The right alternative response was '{q.TargetAnswer}'. {q.ContextExplanation}", true);
            }

            _currentQuestionIndex++;
            PresentCurrentQuizQuestion();
        }

        private void RenderActivityLogToConsole()
        {
            AppendChat("Turbo Security", "Here's a summary of recent internal actions:", true);
            if (_activityLog.Count == 0) AppendChat("Turbo Security", "- History storage structures currently remain clear.", true);
            foreach (var record in _activityLog)
            {
                AppendChat("Turbo Security", record, true);
            }
            RecordSystemAction("User verified system activity log array context");
        }

        // =========================================================================
        // COMPLEMENTARY EXISTING HELPERS & ROUTINES
        // =========================================================================
        private bool IsExitCommand(string input)
        {
            return input.Equals("bye", StringComparison.OrdinalIgnoreCase) ||
                   input.Equals("goodbye", StringComparison.OrdinalIgnoreCase) ||
                   input.Equals("exit", StringComparison.OrdinalIgnoreCase);
        }

        private string GetResponse(string input)
        {
            if (_responses.TryGetValue(input, out var response))
                return response;

            foreach (var key in _responses.Keys.OrderByDescending(k => k.Length))
            {
                if (input.IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0)
                    return _responses[key];
            }

            return "I'm not sure I understand. Try asking about \"Cyber Security\", \"Types\", \"Safe Browsing\", or say \"Hello\".";
        }

        private void AppendChat(string sender, string message, bool isBot)
        {
            Paragraph paragraph = new Paragraph();

            Run senderRun = new Run($"{sender}: ")
            {
                FontWeight = FontWeights.Bold,
                Foreground = isBot ? new SolidColorBrush(Color.FromRgb(0, 255, 255)) : new SolidColorBrush(Colors.White)
            };

            Run messageRun = new Run(message)
            {
                Foreground = isBot ? new SolidColorBrush(Color.FromRgb(0, 255, 255)) : new SolidColorBrush(Colors.White)
            };

            paragraph.Inlines.Add(senderRun);
            paragraph.Inlines.Add(messageRun);
            ChatDocument.Blocks.Add(paragraph);

            ChatScrollViewer.ScrollToBottom();
        }

        private void PlayStartupSound(string filePath)
        {
            if (Environment.GetEnvironmentVariable("GITHUB_ACTIONS") == "true") return;

            try
            {
                if (File.Exists(filePath))
                {
                    using (var player = new SoundPlayer(filePath))
                    {
                        player.Load();
                        player.Play();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error playing sound: {ex.Message}");
            }
        }
    }
}

