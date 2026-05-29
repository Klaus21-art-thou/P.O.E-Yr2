using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Media;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;

namespace TurboSecurityBot
{
    public partial class MainWindow : Window
    {
        // --- SECTION 5: Memory States ---
        private string userName = null;
        private string favoriteTopic = null;

        // --- SECTION 4: Context / State Tracking ---
        private string currentContext = null;

        // --- SECTION 2 & 3: Array Collections for Randomization ---
        private readonly Dictionary<string, string[]> _responses;

        // --- SECTION 6: Emotion / Sentiment Triggers ---
        private readonly Dictionary<string, string> _sentimentTriggers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "worried", "It is completely normal to feel worried about online safety. Taking small habits makes you highly secure!" },
            { "frustrated", "I understand your frustration. Cyber security rules can feel confusing, but I am here to help map it out smoothly." },
            { "scammed", "Take a deep breath. If you suspect a scam, disconnect from the site immediately and do not share passwords." }
        };

        private readonly Random _random = new Random();

        public MainWindow()
        {
            InitializeComponent();

            // Section 2 & 3: Upgraded your explicit topics to use multi-string arrays for dynamic choices
            _responses = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
            {
                { "Hello", new[] {
                    "Hi! Ask me about cyber security topics such as malware, phishing, or online safety.",
                    "Greetings! Ready to secure your digital workspace? Ask me about safe browsing or passwords."
                }},
                { "Turbo Security", new[] { "I'm Turbo Security, an interactive assistant configured to protect and explain foundational security concepts." }},
                { "What can you do", new[] { "I can clarify security threats, detail defense habits, explain malware types, and provide safe browsing frameworks." }},
                { "Purpose", new[] { "My design purpose is to act as your digital guard rail and demystify standard system defense mechanics." }},
                { "Cyber Security", new[] {
                    "Cyber security is the practice of protecting systems, networks, and data from unauthorized access or damage.",
                    "Think of cyber security as digital self-defense: shielding personal accounts and hardware infrastructures from malicious intent."
                }},
                { "Types", new[] { "Common threats include malware, viruses, phishing, social engineering, and weak configuration passwords." }},
                { "Computer", new[] { "An electronic processing hub executing local instructions, processing datasets, and accessing network points." }},
                { "Virus", new[] {
                    "A virus is malicious software that replicates and crawls across files by anchoring onto executable application layers.",
                    "Viruses are self-replicating programs that latch onto files to disrupt your operating environment."
                }},
                { "Online Safety", new[] {
                    "Use strong unique passwords, enable two-factor authentication (2FA), and analyze external hyperlinks before interaction.",
                    "Always monitor account tracking changes, avoid unencrypted public Wi-Fi access, and keep system patches up to date."
                }},
                { "Phishing", new[] {
                    "Phishing is when attackers impersonate trusted companies via look-alike domains to harvest credential logs or plant payloads.",
                    "Be wary of urgent emails asking for passwords or banking verification; phishing heavily mimics institutional identities."
                }},
                { "Malware", new[] {
                    "Malware represents any software designed to exploit, damage, or compromise network data nodes (e.g., trojans, ransomware).",
                    "Malicious applications built explicitly to disrupt or hijack user permissions on host hardware platforms."
                }},
                { "Social engineering", new[] { "The psychology-based strategy of manipulative trickery used to force users into relinquishing high-value security permissions." }},
                { "Safe Browsing", new[] { "Safe browsing means keeping your browser updated, preferring HTTPS paths, validating external file paths, and employing a VPN." }},
                { "Chat", new[] { "We can explore data defense systems, run down identity habits, or provide safe web navigation overviews." }},
                { "Help", new[] { "Ask about 'Cyber Security', 'Types', 'Phishing', 'Safe Browsing', or say 'Hello'. Ready whenever you are." }},
                { "How are you?", new[] { "Systems are fully patched and processing normally! What security field are we checking today?" }},
                { "Im tired", new[] { "Understood. Let's make this brief and focus directly on core protection essentials to keep things easy." }},
                { "Can you help me", new[] { "Absolutely! Prompt me with any questions dealing with cyber architecture, security habits, or malware definitions." }},
                { "Bye", new[] { "Goodbye! Stay safe online, keep your firewalls active, and preserve solid security habits!" }}
            };

            // Section 1: Play Startup Audio File safely
            string wavFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "Turbo_Cybersecurity.wav");
            PlayStartupSound(wavFilePath);

            // Print Header Greeting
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

            AppendChat("You", userInput, false);
            InputBox.Clear();

            if (IsExitCommand(userInput))
            {
                AppendChat("Turbo Security", _responses["Bye"][0], true);
                InputBox.IsEnabled = false;
                SendButton.IsEnabled = false;
                return;
            }

            // Section 7: Enclosing the entire response generator within defensive checks
            string botReply;
            try
            {
                botReply = GenerateDynamicResponse(userInput);
            }
            catch (Exception)
            {
                botReply = "An internal engine variance trace was handled, but system operations remain steady. Let's continue.";
            }

            AppendChat("Turbo Security", botReply, true);
        }

        private bool IsExitCommand(string input)
        {
            return input.Equals("bye", StringComparison.OrdinalIgnoreCase) ||
                   input.Equals("goodbye", StringComparison.OrdinalIgnoreCase) ||
                   input.Equals("exit", StringComparison.OrdinalIgnoreCase);
        }

        private string GenerateDynamicResponse(string input)
        {
            string rawInput = input.ToLower();

            // --- SECTION 5: Extract Name and Interest Memory ---
            if (rawInput.Contains("my name is"))
            {
                userName = input.Substring(rawInput.IndexOf("is", StringComparison.OrdinalIgnoreCase) + 2).Trim();
                return $"Acknowledged. Splendid to meet you, {userName}! I've logged your profile info into my temporary session cache.";
            }
            if (rawInput.Contains("interested in") || rawInput.Contains("favorite topic is"))
            {
                foreach (var topic in _responses.Keys)
                {
                    if (rawInput.Contains(topic.ToLower()))
                    {
                        favoriteTopic = topic;
                        return $"Profile parameter saved! I've marked your area of interest as '{favoriteTopic}'. Ask me more about it anytime.";
                    }
                }
            }

            // --- SECTION 4: Contextual Continuations ("Tell me more") ---
            string[] continuationKeywords = { "give me another tip", "explain more", "tell me more", "continue" };
            if (continuationKeywords.Any(kw => rawInput.Contains(kw)) && currentContext != null)
            {
                string[] alternatives = _responses[currentContext];
                string randomSelection = alternatives[_random.Next(alternatives.Length)];
                return $"Expanding contextual detail on our ongoing topic [{currentContext}]: {randomSelection}";
            }

            // --- SECTION 6: Empathetic Sentiment Splice-Processing ---
            foreach (var emotion in _sentimentTriggers)
            {
                if (rawInput.Contains(emotion.Key))
                {
                    // Check if an explicit domain topic was also introduced in the same sentence
                    foreach (var topic in _responses.Keys)
                    {
                        if (rawInput.Contains(topic.ToLower()))
                        {
                            currentContext = topic;
                            string[] topicOptions = _responses[topic];
                            string contentPayload = topicOptions[_random.Next(topicOptions.Length)];

                            // Combine reassuring phrase with target topic in a single response flight
                            return $"{emotion.Value} Regarding your question on {topic}: {contentPayload}";
                        }
                    }
                    return emotion.Value; // Reassure if no direct topic key matched
                }
            }

            // Identity Inquiry Handlers
            if (rawInput.Contains("who am i") || rawInput.Contains("what do you know about me"))
            {
                if (userName != null || favoriteTopic != null)
                {
                    return $"Session memory profile: Target user name is '{userName ?? "Unknown"}'. Main system focus interest is listed as '{favoriteTopic ?? "General Overview"}'.";
                }
                return "My local variable logs are blank! Tell me your name using 'My name is...' or list your topic focus preferences.";
            }

            // --- SECTION 2 & 3: Match Keys and Randomize Selections ---
            if (_responses.ContainsKey(input))
            {
                currentContext = input;
                string[] options = _responses[input];
                string baseResult = options[_random.Next(options.Length)];

                if (favoriteTopic != null && favoriteTopic.Equals(input, StringComparison.OrdinalIgnoreCase))
                    return $"[Tailored to your favorite interest] {baseResult}";

                return baseResult;
            }

            // Substring Index Fallback Loop
            foreach (var key in _responses.Keys.OrderByDescending(k => k.Length))
            {
                if (input.IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    currentContext = key;
                    string[] options = _responses[key];
                    string baseResult = options[_random.Next(options.Length)];

                    if (favoriteTopic != null && favoriteTopic.Equals(key, StringComparison.OrdinalIgnoreCase))
                        return $"[Tailored to your favorite interest] {baseResult}";

                    return baseResult;
                }
            }

            // Fallback Response Block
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
                        player.Play(); // Play asynchronously so the interface displays instantly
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