using System;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using PROG7312_POE.DataStructures;

namespace PROG7312_POE
{
    public partial class ViewSubmissions_Form : Form
    {
        private TabControl tabControl;
        private DataGridView issuesGrid;
        private DataGridView feedbackGrid;
        private Button backButton;

        public ViewSubmissions_Form()
        {
            InitializeComponent();
            SetupUI();
            LoadData();
        }

        private void SetupUI()
        {
            this.Text = "Your Submissions";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.LightPink;

            // Main layout
            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 3,
                BackColor = Color.LightPink
            };

            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));

            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F)); // Back button row
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 90F));  // TabControl row
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));  // Spacer row

            this.Controls.Add(layout);

            // Back button
            backButton = new Button
            {
                Text = "Back",
                Dock = DockStyle.Left,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Width = 120
            };
            backButton.Click += BackButton_Click;
            layout.Controls.Add(backButton, 0, 0);

            // TabControl
            tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 12),
                BackColor = Color.White
            };
            layout.Controls.Add(tabControl, 1, 1);

            // Issues Tab
            var issuesTab = new TabPage("Reported Issues") { BackColor = Color.White };
            issuesGrid = CreateGrid();
            issuesTab.Controls.Add(issuesGrid);

            // Feedback Tab
            var feedbackTab = new TabPage("Feedback") { BackColor = Color.White };
            feedbackGrid = CreateGrid();
            feedbackTab.Controls.Add(feedbackGrid);

            tabControl.TabPages.Add(issuesTab);
            tabControl.TabPages.Add(feedbackTab);
        }

        private DataGridView CreateGrid()
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoGenerateColumns = true,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Segoe UI", 10),
                    WrapMode = DataGridViewTriState.True,
                    BackColor = Color.White
                },
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Segoe UI", 11, FontStyle.Bold),
                    WrapMode = DataGridViewTriState.True,
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                },
                BackgroundColor = Color.White,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false
            };

            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grid.RowTemplate.Height = 50; // default row height to accommodate wrapped text
            return grid;
        }

        private void LoadData()
        {
            // Load reported issues
            var issues = ReportIssuesFeedback.Issues
                .Select(i => new
                {
                    Location = WrapText(i.Location),
                    Category = WrapText(i.Category),
                    Description = WrapText(i.Description),
                    Files = WrapText(string.Join(", ", i.AttachedFiles)),
                    Date = i.DateReported.ToString("g")
                })
                .ToList();

            issuesGrid.DataSource = issues;
            issuesGrid.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            issuesGrid.AutoResizeRows(DataGridViewAutoSizeRowsMode.AllCells);

            // Load feedback
            var feedback = StoreFeedback.Feedbacks
                .Select(f => new
                {
                    Q1 = WrapText(f.Answers[0]),
                    Extra1 = WrapText(f.ExtraAnswers[0]),
                    Q2 = WrapText(f.Answers[1]),
                    Extra2 = WrapText(f.ExtraAnswers[1]),
                    Q3 = WrapText(f.Answers[2]),
                    Date = f.DateSubmitted.ToString("g")
                })
                .ToList();

            feedbackGrid.DataSource = feedback;
            feedbackGrid.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            feedbackGrid.AutoResizeRows(DataGridViewAutoSizeRowsMode.AllCells);
        }

        // Wrap text after 7 words
        private string WrapText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return text;

            var words = Regex.Split(text, @"(\s+)");
            int wordCount = 0;
            for (int i = 0; i < words.Length; i++)
            {
                if (!string.IsNullOrWhiteSpace(words[i]))
                {
                    wordCount++;
                    if (wordCount % 7 == 0)
                        words[i] += Environment.NewLine;
                }
            }
            return string.Concat(words);
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            var home = new HomePage();
            home.ShowDialog();
            this.Close();
        }
    }
}
