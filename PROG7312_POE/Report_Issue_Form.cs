using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PROG7312_POE
{
    public partial class Report_Issue_Form : Form
    {
        private TextBox locationBox;
        private ComboBox categoryBox;
        private RichTextBox descriptionBox;
        private Button attachButton;
        private Button submitButton;
        private Label progressLabel;
        private Label progressCounter;
        private Panel[] progressDots = new Panel[3];
        private Panel whitePanel;
        private Button backButton;
        private Label attachedFilesLabel;
        private Panel dotsPanel;

        public Report_Issue_Form()
        {
            InitializeComponent();
            SetupLayout();
        }

        private void SetupLayout()
        {
            this.BackColor = Color.LightPink;
            this.WindowState = FormWindowState.Maximized;

            // Back button
            backButton = new Button
            {
                Text = "← Back",
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12),
                Size = new Size(120, 40)
            };
            backButton.FlatAppearance.BorderSize = 2;
            backButton.FlatAppearance.BorderColor = Color.Black;
            backButton.Click += BackButton_Click;
            backButton.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            backButton.Location = new Point(20, 20);
            this.Controls.Add(backButton);

            // Title
            Label titleLabel = new Label
            {
                Text = "Report Issues",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 60
            };
            this.Controls.Add(titleLabel);

            // White panel
            whitePanel = new Panel
            {
                BackColor = Color.White,
                Height = 500,
                BorderStyle = BorderStyle.FixedSingle // black border
            };
            whitePanel.Anchor = AnchorStyles.Top;
            this.Controls.Add(whitePanel);

            // Location
            Label locationLabel = new Label { Text = "Location", Font = new Font("Segoe UI", 14), AutoSize = true };
            whitePanel.Controls.Add(locationLabel);

            locationBox = new TextBox { Font = new Font("Segoe UI", 14) };
            locationBox.TextChanged += (s, e) => UpdateProgress();
            whitePanel.Controls.Add(locationBox);

            // Category
            Label categoryLabel = new Label { Text = "Category", Font = new Font("Segoe UI", 14), AutoSize = true };
            whitePanel.Controls.Add(categoryLabel);

            categoryBox = new ComboBox { Font = new Font("Segoe UI", 14), DropDownStyle = ComboBoxStyle.DropDownList };
            categoryBox.Items.AddRange(new string[] { "Roads & Infrastructure", "Water & Sanitation", "Electricity", "Waste Management", "Public Safety", "Other" });
            categoryBox.SelectedIndexChanged += (s, e) => UpdateProgress();
            whitePanel.Controls.Add(categoryBox);

            // Description
            Label descriptionLabel = new Label { Text = "Description", Font = new Font("Segoe UI", 14), AutoSize = true };
            whitePanel.Controls.Add(descriptionLabel);

            descriptionBox = new RichTextBox { Font = new Font("Segoe UI", 12), Height = 120, Text = "Enter details here", ForeColor = Color.Gray };
            descriptionBox.Enter += (s, e) => { if (descriptionBox.Text == "Enter details here") { descriptionBox.Text = ""; descriptionBox.ForeColor = Color.Black; } };
            descriptionBox.Leave += (s, e) => { if (string.IsNullOrWhiteSpace(descriptionBox.Text)) { descriptionBox.Text = "Enter details here"; descriptionBox.ForeColor = Color.Gray; } };
            descriptionBox.TextChanged += (s, e) => UpdateProgress();
            whitePanel.Controls.Add(descriptionBox);

            // Attach button
            attachButton = new Button
            {
                Text = "Attach Files",
                Font = new Font("Segoe UI", 12),
                Size = new Size(150, 40),
                BackColor = Color.LightPink,
                FlatStyle = FlatStyle.Flat
            };
            attachButton.FlatAppearance.BorderSize = 2;
            attachButton.FlatAppearance.BorderColor = Color.Black;
            attachButton.Click += AttachButton_Click;
            whitePanel.Controls.Add(attachButton);

            // Attached files label
            attachedFilesLabel = new Label
            {
                Font = new Font("Segoe UI", 10, FontStyle.Italic),
                ForeColor = Color.Gray,
                AutoSize = true
            };
            whitePanel.Controls.Add(attachedFilesLabel);

            // Submit button (✅ ADDED TO FORM)
            submitButton = new Button
            {
                Text = "Submit",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Size = new Size(200, 50),
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Enabled = false // start disabled
            };
            submitButton.FlatAppearance.BorderSize = 2;
            submitButton.FlatAppearance.BorderColor = Color.Black;
            submitButton.Click += (s, e) =>
            {
                var issue = new Models.ReportIssue
                {
                    Location = locationBox.Text,
                    Category = categoryBox.SelectedItem?.ToString(),
                    Description = descriptionBox.Text,
                    AttachedFiles = attachedFilesLabel.Text.StartsWith("Files:")
                        ? attachedFilesLabel.Text.Replace("Files:", "").Split(',').Select(f => f.Trim()).ToList()
                        : new List<string>()
                };

                DataStructures.ReportIssuesFeedback.AddIssue(issue);

                MessageBox.Show("Report submitted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            };
            this.Controls.Add(submitButton);

            // Progress panel
            dotsPanel = new Panel { Width = 150 };
            this.Controls.Add(dotsPanel);

            progressLabel = new Label
            {
                Text = "Progress",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 40
            };
            dotsPanel.Controls.Add(progressLabel);

            progressCounter = new Label
            {
                Text = "0/3",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.Black,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 50
            };
            dotsPanel.Controls.Add(progressCounter);

            for (int i = 0; i < 3; i++)
            {
                progressDots[i] = new Panel
                {
                    Size = new Size(35, 35),
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle
                };
                dotsPanel.Controls.Add(progressDots[i]);
            }

            this.Resize += Report_Issue_Form_Resize;
            ApplyDynamicLayout();
            UpdateProgress();
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            this.Close(); // closes this form and shows the hidden HomePage again
        }

        private void AttachButton_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Multiselect = true, Filter = "Images|*.jpg;*.png;*.gif;*.bmp|Documents|*.pdf;*.docx;*.txt|All Files|*.*" };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                attachedFilesLabel.Text = "Files: " + string.Join(", ", ofd.FileNames.Select(f => System.IO.Path.GetFileName(f)));
            }
        }

        private void Report_Issue_Form_Resize(object sender, EventArgs e)
        {
            ApplyDynamicLayout();
        }

        private void ApplyDynamicLayout()
        {
            int panelWidth = (int)(this.ClientSize.Width * 0.65);
            whitePanel.Width = panelWidth;
            whitePanel.Left = (this.ClientSize.Width - panelWidth) / 2;
            whitePanel.Top = 100;

            int padding = 20;
            int yOffset = 20;

            // Controls inside whitePanel
            foreach (Control ctrl in whitePanel.Controls)
            {
                ctrl.Left = padding;
                ctrl.Width = whitePanel.Width - 2 * padding;
                ctrl.Top = yOffset;

                if (ctrl is Label && ctrl != attachedFilesLabel) yOffset += 30;
                else if (ctrl == descriptionBox) yOffset += 140;
                else if (ctrl == attachButton) yOffset += 60;
                else if (ctrl == attachedFilesLabel) yOffset += 30;
                else yOffset += 50;
            }

            // Submit button (positioned under whitePanel)
            submitButton.Left = whitePanel.Left + (whitePanel.Width - submitButton.Width) / 2;
            submitButton.Top = whitePanel.Bottom + 20;

            // Progress panel
            dotsPanel.Left = whitePanel.Right + 50;
            dotsPanel.Top = whitePanel.Top;
            dotsPanel.Height = whitePanel.Height;

            // Position dots under counter
            for (int i = 0; i < 3; i++)
            {
                progressDots[i].Top = 120 + i * 70;
                progressDots[i].Left = (dotsPanel.Width - progressDots[i].Width) / 2;
            }

            backButton.Top = 20;
            backButton.Left = 20;
        }

        private void UpdateProgress()
        {
            int completed = 0;
            if (!string.IsNullOrWhiteSpace(locationBox.Text)) { progressDots[0].BackColor = Color.Black; completed++; } else progressDots[0].BackColor = Color.White;
            if (categoryBox.SelectedIndex != -1) { progressDots[1].BackColor = Color.Black; completed++; } else progressDots[1].BackColor = Color.White;
            if (!string.IsNullOrWhiteSpace(descriptionBox.Text) && descriptionBox.Text != "Enter details here") { progressDots[2].BackColor = Color.Black; completed++; } else progressDots[2].BackColor = Color.White;

            progressCounter.Text = $"{completed}/3";

            // Enable submit only when all fields are completed
            submitButton.Enabled = (completed == 3);
        }
    }
}
