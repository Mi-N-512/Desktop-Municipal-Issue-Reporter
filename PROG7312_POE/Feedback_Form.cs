using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PROG7312_POE
{
    public partial class Feedback_Form : Form
    {
        private int currentQuestion = 0;
        private readonly string[] questions =
        {
            "Is this application fast and responsive?",
            "Did the application upload the submitted information quickly?",
            "Are you using a device newer than 2015?"
        };

        private readonly string[] answers = new string[3];
        private readonly string[] extraAnswers = new string[3];

        private Panel whitePanel;
        private Panel contentPanel;
        private FlowLayoutPanel rightProgressPanel;
        private Panel[] progressDots;
        private Label progressCounter;

        private Button prevButton;
        private Button nextButton;
        private Button submitButton;

        // Keep references to current extra controls (if any)
        private Label currentExtraPrompt;
        private TextBox currentExtraBox;

        public Feedback_Form()
        {
            InitializeComponent();
            SetupForm();
            LoadQuestion();
        }

        private void SetupForm()
        {
            this.Text = "Feedback";
            this.BackColor = Color.LightPink;
            this.WindowState = FormWindowState.Maximized;
            this.MinimumSize = new Size(1000, 700);

            Button backButton = new Button
            {
                Text = "← Back",
                Size = new Size(110, 40),
                Location = new Point(20, 20),
                Font = new Font("Segoe UI", 11),
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            backButton.FlatAppearance.BorderSize = 2;
            backButton.Click += (s, e) => { this.Close(); };

            this.Controls.Add(backButton);

            Label titleLabel = new Label
            {
                Text = "Feedback",
                Font = new Font("Segoe UI", 26, FontStyle.Bold),
                Height = 70,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top
            };
            this.Controls.Add(titleLabel);

            whitePanel = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(whitePanel);

            contentPanel = new Panel
            {
                BackColor = Color.White,
                AutoScroll = true
            };
            whitePanel.Controls.Add(contentPanel);

            // --- Right Progress Panel ---
            rightProgressPanel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Width = 160,
                BackColor = Color.Transparent,
                AutoScroll = false,
                Padding = new Padding(0),
                Margin = new Padding(0),
                Anchor = AnchorStyles.Top,
                AutoSize = false
            };
            rightProgressPanel.ControlAdded += (s, e) =>
            {
                e.Control.Anchor = AnchorStyles.None;
            };
            this.Controls.Add(rightProgressPanel);

            progressCounter = new Label
            {
                Text = "0/3",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = true,
                Margin = new Padding(0, 10, 0, 5)
            };
            rightProgressPanel.Controls.Add(progressCounter);

            Label progressLabel = new Label
            {
                Text = "Progress",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 10)
            };
            rightProgressPanel.Controls.Add(progressLabel);

            progressDots = new Panel[3];
            for (int i = 0; i < 3; i++)
            {
                progressDots[i] = new Panel
                {
                    Size = new Size(36, 36),
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Margin = new Padding(5)
                };
                rightProgressPanel.Controls.Add(progressDots[i]);
            }
            // --- End Progress Panel ---

            prevButton = new Button
            {
                Text = "Previous",
                Size = new Size(120, 44),
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12),
                Visible = false
            };
            prevButton.FlatAppearance.BorderSize = 2;
            prevButton.Click += PrevButton_Click;
            this.Controls.Add(prevButton);

            nextButton = new Button
            {
                Text = "Next",
                Size = new Size(120, 44),
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12)
            };
            nextButton.FlatAppearance.BorderSize = 2;
            nextButton.Click += NextButton_Click;
            this.Controls.Add(nextButton);

            submitButton = new Button
            {
                Text = "Submit",
                Size = new Size(160, 55),
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Visible = false,
                Enabled = false
            };
            submitButton.FlatAppearance.BorderSize = 2;
            submitButton.Click += SubmitButton_Click;
            this.Controls.Add(submitButton);

            this.Resize += Feedback_Form_Resize;
            ApplyDynamicLayout();
        }

        private void Feedback_Form_Resize(object sender, EventArgs e)
        {
            ApplyDynamicLayout();
        }

        private void ApplyDynamicLayout()
        {
            int margin = 40;
            int cardWidth = (int)(this.ClientSize.Width * 0.65);
            int left = (this.ClientSize.Width - cardWidth - rightProgressPanel.Width - margin) / 2;
            if (left < margin) left = margin;

            int top = 110;
            int cardHeight = (int)(this.ClientSize.Height * 0.65);

            whitePanel.SetBounds(left, top, cardWidth, cardHeight);
            contentPanel.Dock = DockStyle.Fill;

            rightProgressPanel.Left = whitePanel.Right + 30;
            rightProgressPanel.Top = whitePanel.Top;
            rightProgressPanel.Height = whitePanel.Height;

            int navY = whitePanel.Bottom + 20;
            submitButton.Left = whitePanel.Left + (whitePanel.Width - submitButton.Width) / 2;
            submitButton.Top = navY + 10;

            nextButton.Left = submitButton.Right + 20;
            nextButton.Top = navY + 10;

            prevButton.Left = submitButton.Left - prevButton.Width - 20;
            prevButton.Top = navY + 10;

            progressCounter.Text = $"{GetCompletedCount()}/3";
        }

        private void LoadQuestion()
        {
            contentPanel.Controls.Clear();
            currentExtraPrompt = null;
            currentExtraBox = null;

            Panel inner = new Panel { Dock = DockStyle.Top, AutoSize = true, BackColor = Color.White };
            contentPanel.Controls.Add(inner);

            Label qLabel = new Label
            {
                Text = questions[currentQuestion],
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true,
                MaximumSize = new Size(whitePanel.Width - 80, 0),
                Location = new Point(20, 10)
            };
            inner.Controls.Add(qLabel);

            Panel radiosContainer = new Panel
            {
                Location = new Point(20, qLabel.Bottom + 12),
                AutoSize = true
            };

            RadioButton yesRb = new RadioButton
            {
                Text = "Yes",
                Font = new Font("Segoe UI", 12),
                AutoSize = true,
                Location = new Point(0, 6)
            };

            RadioButton noRb = new RadioButton
            {
                Text = "No",
                Font = new Font("Segoe UI", 12),
                AutoSize = true,
                Location = new Point(100, 6)
            };

            if (answers[currentQuestion] == "Yes") yesRb.Checked = true;
            if (answers[currentQuestion] == "No") noRb.Checked = true;

            yesRb.CheckedChanged += (s, e) =>
            {
                if (yesRb.Checked)
                {
                    answers[currentQuestion] = "Yes";
                    extraAnswers[currentQuestion] = null;

                    if (currentExtraPrompt != null) currentExtraPrompt.Visible = false;
                    if (currentExtraBox != null) currentExtraBox.Visible = false;
                }
                UpdateNavigationState();
                UpdateProgressDots();
            };

            noRb.CheckedChanged += (s, e) =>
            {
                if (noRb.Checked)
                {
                    answers[currentQuestion] = "No";

                    if (currentExtraPrompt != null) currentExtraPrompt.Visible = true;
                    if (currentExtraBox != null) currentExtraBox.Visible = true;
                }
                UpdateNavigationState();
                UpdateProgressDots();
            };

            radiosContainer.Controls.Add(yesRb);
            radiosContainer.Controls.Add(noRb);
            inner.Controls.Add(radiosContainer);

            if (currentQuestion == 0 || currentQuestion == 1)
            {
                currentExtraPrompt = new Label
                {
                    Text = currentQuestion == 0
                        ? "Why do you feel the application is not fast/responsive? (200 words max):"
                        : "Why do you feel the application did not upload quickly? (200 words max):",
                    Font = new Font("Segoe UI", 12),
                    AutoSize = true,
                    Location = new Point(20, radiosContainer.Bottom + 16),
                    Visible = answers[currentQuestion] == "No"
                };
                inner.Controls.Add(currentExtraPrompt);

                currentExtraBox = new TextBox
                {
                    Multiline = true,
                    ScrollBars = ScrollBars.Vertical,
                    Font = new Font("Segoe UI", 11),
                    Width = Math.Max(500, whitePanel.Width - 100),
                    Height = 180,
                    Location = new Point(20, currentExtraPrompt.Bottom + 6),
                    Visible = answers[currentQuestion] == "No"
                };

                if (!string.IsNullOrWhiteSpace(extraAnswers[currentQuestion]))
                    currentExtraBox.Text = extraAnswers[currentQuestion];

                currentExtraBox.TextChanged += (s, e) =>
                {
                    LimitWordCount(currentExtraBox, 200);
                    extraAnswers[currentQuestion] = currentExtraBox.Text;
                    UpdateNavigationState();
                };

                inner.Controls.Add(currentExtraBox);
            }

            UpdateNavigationState();
            UpdateProgressDots();
            contentPanel.AutoScrollPosition = new Point(0, 0);
        }

        private void PrevButton_Click(object sender, EventArgs e)
        {
            if (currentQuestion > 0)
            {
                currentQuestion--;
                LoadQuestion();
            }
        }

        private void NextButton_Click(object sender, EventArgs e)
        {
            if (!ValidateCurrentEntry(true)) return;

            if (currentQuestion < questions.Length - 1)
            {
                currentQuestion++;
                LoadQuestion();
            }
            UpdateNavigationState();
        }

        private void SubmitButton_Click(object sender, EventArgs e)
        {
            if (!ValidateCurrentEntry(true)) return;

            string summary =
                $"1. {answers[0]}{(string.IsNullOrWhiteSpace(extraAnswers[0]) ? "" : "\n   Details: " + extraAnswers[0])}\n\n" +
                $"2. {answers[1]}{(string.IsNullOrWhiteSpace(extraAnswers[1]) ? "" : "\n   Details: " + extraAnswers[1])}\n\n" +
                $"3. {answers[2]}";

            var feedback = new Models.Feedback
            {
                Answers = (string[])answers.Clone(),
                ExtraAnswers = (string[])extraAnswers.Clone()
            };

            DataStructures.StoreFeedback.AddFeedback(feedback);

            MessageBox.Show("Thank you — feedback submitted.\n\n" + summary, "Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void UpdateNavigationState()
        {
            prevButton.Visible = currentQuestion > 0;
            bool atLast = currentQuestion == questions.Length - 1;
            nextButton.Visible = !atLast;
            submitButton.Visible = atLast;

            bool valid = ValidateCurrentEntry(false);
            nextButton.Enabled = valid && !atLast;
            submitButton.Enabled = valid && atLast;

            progressCounter.Text = $"{GetCompletedCount()}/3";
        }

        private bool ValidateCurrentEntry(bool showMessage)
        {
            if (string.IsNullOrWhiteSpace(answers[currentQuestion]))
            {
                if (showMessage) MessageBox.Show("Please select Yes or No for this question.", "Input required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if ((currentQuestion == 0 || currentQuestion == 1) && answers[currentQuestion] == "No")
            {
                string extraText = currentExtraBox?.Text ?? extraAnswers[currentQuestion];
                if (string.IsNullOrWhiteSpace(extraText))
                {
                    if (showMessage) MessageBox.Show("Please provide details for your 'No' response before proceeding.", "Input required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }

            return true;
        }

        private void UpdateProgressDots()
        {
            for (int i = 0; i < progressDots.Length; i++)
            {
                progressDots[i].BackColor = i <= GetCompletedIndex() ? Color.Black : Color.White;
            }

            progressCounter.Text = $"{GetCompletedCount()}/3";
        }

        private int GetCompletedIndex()
        {
            int idx = -1;
            for (int i = 0; i < answers.Length; i++)
                if (!string.IsNullOrWhiteSpace(answers[i])) idx = i;
            return idx;
        }

        private int GetCompletedCount()
        {
            return answers.Count(a => !string.IsNullOrWhiteSpace(a));
        }

        private void LimitWordCount(TextBox box, int limit)
        {
            var words = box.Text.Split(new[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length > limit)
            {
                box.Text = string.Join(" ", words.Take(limit));
                box.SelectionStart = box.Text.Length;
            }
        }
    }
}
