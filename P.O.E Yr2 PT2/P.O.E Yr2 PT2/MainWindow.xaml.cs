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
        // Your explicit response matrix dictionary definition
        private readonly Dictionary<string, string> _responses;

        public MainWindow()
        {
            InitializeComponent();

            // Populating data directly from your custom dataset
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

            // Trigger startup .wav audio sequence
            string wavFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "Turbo_Cybersecurity.wav");
            PlayStartupSound(wavFilePath);

            // Initial greeting matching your Console StartConversation entry point
            AppendChat("Turbo Security", "Hello, I'm Turbo Security, your personal cyber security guide. Ask me anything about cyber security and I'll do my best to help you. Ask for 'Help' to see topics you can ask about. Say 'Bye' to end the conversation.", true);
        }

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            ProcessMessage();
        }

        private void InputBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                ProcessMessage();
            }
        }

        private void ProcessMessage()
        {
            string userInput = InputBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(userInput)) return;

            // Log User message
            AppendChat("You", userInput, false);
            InputBox.Clear();

            // Check for exit strings matching your IsExitCommand rules
            if (IsExitCommand(userInput))
            {
                AppendChat("Turbo Security", _responses["Bye"], true);
                InputBox.IsEnabled = false;
                SendButton.IsEnabled = false;
                return;
            }

            // Fallback encapsulation wrap for execution safety
            string botReply;
            try
            {
                botReply = GetResponse(userInput);
            }
            catch (Exception)
            {
                botReply = "An internal safety engine exception occurred, but system integrity holds! Let's continue.";
            }

            AppendChat("Turbo Security", botReply, true);
        }

        private bool IsExitCommand(string input)
        {
            return input.Equals("bye", StringComparison.OrdinalIgnoreCase) ||
                   input.Equals("goodbye", StringComparison.OrdinalIgnoreCase) ||
                   input.Equals("exit", StringComparison.OrdinalIgnoreCase);
        }

        // Your exact parsing engine matching partial dictionary strings
        private string GetResponse(string input)
        {
            if (_responses.TryGetValue(input, out var response))
                return response;

            // Fallback: match partial keys (prefer longer)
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

            // Stylize Sender Label
            Run senderRun = new Run($"{sender}: ")
            {
                FontWeight = FontWeights.Bold,
                Foreground = isBot ? new SolidColorBrush(Color.FromRgb(0, 255, 255)) : new SolidColorBrush(Colors.White)
            };

            // Stylize Payload Text
            Run messageRun = new Run(message)
            {
                Foreground = isBot ? new SolidColorBrush(Color.FromRgb(0, 255, 255)) : new SolidColorBrush(Colors.White)
            };

            paragraph.Inlines.Add(senderRun);
            paragraph.Inlines.Add(messageRun);
            ChatDocument.Blocks.Add(paragraph);

            // Force view adjustment down to latest entry
            ChatScrollViewer.ScrollToBottom();
        }

        private void PlayStartupSound(string filePath)
        {
            if (Environment.GetEnvironmentVariable("GITHUB_ACTIONS") == "true")
            {
                return;
            }

            try
            {
                if (File.Exists(filePath))
                {
                    using (var player = new SoundPlayer(filePath))
                    {
                        player.Load();
                        player.Play(); // Background processing prevents GUI deadlocks during window render operations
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
