using System;
using System.Drawing;
using System.Windows.Forms;

namespace PROG7312_POE
{
    public partial class HomePage : Form
    {
        public HomePage()
        {
            InitializeComponent();

            // Clear existing controls
            this.Controls.Clear();

            // TableLayoutPanel
            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 3;
            layout.RowCount = 8; // increased to 8 to accommodate new button

            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));

            // Rows: label + 4 buttons + spacer + feedback + exit
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 15F)); // label
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 12F)); // report issue
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 12F)); // local events
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 12F)); // service status
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 12F)); // view submissions
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 7F));  // spacer
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 10F)); // feedback
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 10F)); // exit

            // Label
            Label welcomeLabel = new Label();
            welcomeLabel.Text = "Welcome to the Community Application";
            welcomeLabel.Dock = DockStyle.Fill;
            welcomeLabel.TextAlign = ContentAlignment.MiddleCenter;
            welcomeLabel.Font = new Font("Segoe UI", 24, FontStyle.Bold);

            // Button Report Issue
            Button reportIssueButton = new Button();
            reportIssueButton.Text = "Report an Issue";
            reportIssueButton.Dock = DockStyle.Fill;
            reportIssueButton.BackColor = Color.White;
            reportIssueButton.Click += ReportIssueButton_Click;

            // Button Local Events
            Button localEventsButton = new Button();
            localEventsButton.Text = "Local Events and Announcements";
            localEventsButton.Dock = DockStyle.Fill;
            localEventsButton.BackColor = Color.White;
            localEventsButton.Click += LocalEventsButton_Click;

            // Button Service Status
            Button serviceStatusButton = new Button();
            serviceStatusButton.Text = "Service Request Status";
            serviceStatusButton.Dock = DockStyle.Fill;
            serviceStatusButton.BackColor = Color.White;
            serviceStatusButton.Click += ServiceStatusButton_Click;

            // Button View Submissions
            Button viewSubmissionsButton = new Button();
            viewSubmissionsButton.Text = "View Submissions";
            viewSubmissionsButton.Dock = DockStyle.Fill;
            viewSubmissionsButton.BackColor = Color.White;
            viewSubmissionsButton.Click += ViewSubmissionsButton_Click;

            // Feedback button
            Button feedbackButton = new Button();
            feedbackButton.Text = "Feedback";
            feedbackButton.Dock = DockStyle.Fill;
            feedbackButton.BackColor = Color.White;
            feedbackButton.Click += FeedbackButton_Click;

            // Exit button
            Button exitButton = new Button();
            exitButton.Text = "Exit";
            exitButton.Dock = DockStyle.Fill;
            exitButton.BackColor = Color.White;
            exitButton.FlatStyle = FlatStyle.Flat;
            exitButton.FlatAppearance.BorderSize = 0;
            exitButton.Font = new Font("Segoe UI", 12, FontStyle.Regular);
            exitButton.Click += (s, e) => Application.Exit();

            // Add controls to middle column
            layout.Controls.Add(welcomeLabel, 1, 0);
            layout.Controls.Add(reportIssueButton, 1, 1);
            layout.Controls.Add(localEventsButton, 1, 2);
            layout.Controls.Add(serviceStatusButton, 1, 3);
            layout.Controls.Add(viewSubmissionsButton, 1, 4);
            layout.Controls.Add(feedbackButton, 1, 6);
            layout.Controls.Add(exitButton, 1, 7);

            // Add TableLayoutPanel to form
            this.Controls.Add(layout);

            // Form properties
            this.Text = "Home Page";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.LightPink;
        }

        // Methods to show page for local events and announcements
        private void LocalEventsButton_Click(object sender, EventArgs e)
        {
            Local_Events_Announcements localEventsForm = new Local_Events_Announcements();
            this.Hide();
            localEventsForm.ShowDialog();
            this.Show();
        }

        private void ServiceStatusButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Service Request Status coming soon!");
        }

        // Navigate to Report Issue form
        private void ReportIssueButton_Click(object sender, EventArgs e)
        {
            Report_Issue_Form reportForm = new Report_Issue_Form();
            this.Hide();
            reportForm.ShowDialog();
            this.Show();
        }

        // Navigate to Feedback form
        private void FeedbackButton_Click(object sender, EventArgs e)
        {
            Feedback_Form feedbackForm = new Feedback_Form();
            this.Hide();
            feedbackForm.ShowDialog();
            this.Show();
        }

        // Navigate to View Submissions form
        private void ViewSubmissionsButton_Click(object sender, EventArgs e)
        {
            using (ViewSubmissions_Form submissionsForm = new ViewSubmissions_Form())
            {
                this.Hide();
                submissionsForm.ShowDialog();
                if (!this.IsDisposed)
                {
                    this.Show();
                }
            }
        }

    }
}
