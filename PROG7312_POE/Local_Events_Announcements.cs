using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace PROG7312_POE
{
    public partial class Local_Events_Announcements : Form
    {
        // --- UI Elements ---
        private Button backButton;
        private ComboBox categoryCombo;
        private DateTimePicker fromDatePicker;
        private DateTimePicker toDatePicker;
        private Button searchButton;
        private Button viewAllButton;
        private DataGridView eventsGrid;
        private FlowLayoutPanel recommendationsFlow;
        private Label engagementLabel;

        // --- Data Structures ---
        private readonly SortedDictionary<DateTime, List<EventItem>> eventsByDate = new SortedDictionary<DateTime, List<EventItem>>();
        private readonly HashSet<string> categoriesSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private readonly Queue<string> recentSearches = new Queue<string>();
        private const int RecentSearchLimit = 10;
        private readonly BindingList<EventItem> displayedEvents = new BindingList<EventItem>();

        public Local_Events_Announcements()
        {
            InitializeComponent();
            SetupUI();
            LoadSampleEvents();
            PopulateCategoryFilter();
            ShowAllEvents();
            UpdateRecommendations();

            this.Resize += Local_Events_Announcements_Resize;
        }
private void SetupUI()
{
    this.Text = "Local Events Announcements";
    this.BackColor = Color.LightPink;
    this.FormBorderStyle = FormBorderStyle.Sizable;
    this.WindowState = FormWindowState.Maximized;

    // Back button
    backButton = new Button
    {
        Text = "← Back",
        Font = new Font("Segoe UI", 10, FontStyle.Bold),
        BackColor = Color.White,
        FlatStyle = FlatStyle.Flat,
        Location = new Point(20, 15),
        Size = new Size(100, 40)
    };
    backButton.FlatAppearance.BorderColor = Color.Black;
    backButton.Click += BackButton_Click;
    Controls.Add(backButton);

    // Header label
    Label headerLabel = new Label
    {
        Text = "Local Events  Announcements",
        Font = new Font("Segoe UI", 16, FontStyle.Bold),
        AutoSize = false,
        TextAlign = ContentAlignment.MiddleCenter,
        Dock = DockStyle.Top,
        Height = 60,
        BackColor = Color.LightPink
    };
    Controls.Add(headerLabel);

    // Create split container
    SplitContainer splitContainer = new SplitContainer
    {
        Dock = DockStyle.Fill,
        Orientation = Orientation.Vertical,
        SplitterDistance = this.ClientSize.Width - 400,
        SplitterWidth = 5
    };
    Controls.Add(splitContainer);

    // Left Panel (Main content)
    Panel leftPanel = splitContainer.Panel1;
    leftPanel.Padding = new Padding(20);

    // Right Panel (Recommendations)
    Panel rightPanel = splitContainer.Panel2;
    rightPanel.Padding = new Padding(10);
    rightPanel.BackColor = Color.LightPink;

    // Search controls
    Label browseLabel = new Label
    {
        Text = "Browse upcoming events or search by date and category.",
        Font = new Font("Segoe UI", 9),
        AutoSize = true,
        Location = new Point(10, 10)
    };
    leftPanel.Controls.Add(browseLabel);

    engagementLabel = browseLabel;

    // Category label and combo box
    Label categoryLabel = new Label
    {
        Text = "Category:",
        Location = new Point(10, 40),
        AutoSize = true
    };
    leftPanel.Controls.Add(categoryLabel);

    categoryCombo = new ComboBox
    {
        DropDownStyle = ComboBoxStyle.DropDownList,
        Location = new Point(80, 38),
        Width = 150
    };
    leftPanel.Controls.Add(categoryCombo);

    // From/To labels and pickers
    Label fromLabel = new Label { Text = "From:", Location = new Point(240, 40), AutoSize = true };
    fromDatePicker = new DateTimePicker { Location = new Point(290, 38), Width = 120 };
    Label toLabel = new Label { Text = "To:", Location = new Point(420, 40), AutoSize = true };
    toDatePicker = new DateTimePicker { Location = new Point(450, 38), Width = 120 };

    leftPanel.Controls.Add(fromLabel);
    leftPanel.Controls.Add(fromDatePicker);
    leftPanel.Controls.Add(toLabel);
    leftPanel.Controls.Add(toDatePicker);

    // Search button
    searchButton = new Button
    {
        Text = "Search",
        BackColor = Color.LightPink,
        Location = new Point(580, 38),
        Size = new Size(80, 25)
    };
    searchButton.Click += SearchButton_Click;
    leftPanel.Controls.Add(searchButton);

    // View all button
    viewAllButton = new Button
    {
        Text = "View All",
        Location = new Point(670, 38),
        Size = new Size(80, 25)
    };
    viewAllButton.Click += ViewAllButton_Click;
    leftPanel.Controls.Add(viewAllButton);

    // DataGridView setup
    eventsGrid = new DataGridView
    {
        Location = new Point(10, 75),
        Dock = DockStyle.Bottom,
        Height = leftPanel.Height - 100,
        Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
        ReadOnly = true,
        AllowUserToAddRows = false,
        RowHeadersVisible = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
        BackgroundColor = Color.White,
        BorderStyle = BorderStyle.FixedSingle
    };

    eventsGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
    eventsGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
    leftPanel.Controls.Add(eventsGrid);

    // Recommendation section
    Label recommendLabel = new Label
    {
        Text = "Recommended For You",
        Font = new Font("Segoe UI", 11, FontStyle.Bold),
        Dock = DockStyle.Top,
        Height = 40,
        BackColor = Color.MistyRose,
        TextAlign = ContentAlignment.MiddleLeft,
        Padding = new Padding(10, 10, 0, 0)
    };
    rightPanel.Controls.Add(recommendLabel);

    recommendationsFlow = new FlowLayoutPanel
    {
        Dock = DockStyle.Fill,
        AutoScroll = true,
        BackColor = Color.White,
        Padding = new Padding(10)
    };
    rightPanel.Controls.Add(recommendationsFlow);
}


        // --- Data Setup ---
        private void LoadSampleEvents()
        {
            eventsByDate.Clear();
            categoriesSet.Clear();

            var samples = new[]
            {
                new EventItem("Community Clean-Up", "Environment", DateTime.Today.AddDays(3), "Town Hall", "Join neighbours to clean the park and riverbank."),
                new EventItem("Market Day", "Markets", DateTime.Today.AddDays(7), "Main Street", "Fresh produce, crafts, and local baked goods."),
                new EventItem("Youth Coding Workshop", "Education", DateTime.Today.AddDays(14), "Community Centre", "Free coding lessons for ages 12-18."),
                new EventItem("Road Safety Seminar", "Public Safety", DateTime.Today.AddDays(10), "Library Hall", "Learn about road safety and speed limits."),
                new EventItem("Art in the Park", "Culture", DateTime.Today.AddDays(5), "Riverside Park", "Art exhibits, live music, and food trucks.")
            };

            foreach (var ev in samples) AddEvent(ev);
        }

        private void AddEvent(EventItem ev)
        {
            if (!eventsByDate.ContainsKey(ev.Date.Date))
                eventsByDate[ev.Date.Date] = new List<EventItem>();
            eventsByDate[ev.Date.Date].Add(ev);
            categoriesSet.Add(ev.Category);
        }

        private void PopulateCategoryFilter()
        {
            foreach (var c in categoriesSet.OrderBy(c => c))
                categoryCombo.Items.Add(c);
        }

        private IEnumerable<EventItem> GetEventsInRange(DateTime from, DateTime to, string category)
        {
            var results = new List<EventItem>();
            foreach (var kvp in eventsByDate)
            {
                if (kvp.Key < from || kvp.Key > to) continue;
                foreach (var ev in kvp.Value)
                {
                    if (category == "Any category" || ev.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
                        results.Add(ev);
                }
            }
            return results;
        }

        // --- Search, Display, and Recommendation ---
        private void SearchButton_Click(object sender, EventArgs e)
        {
            var cat = categoryCombo.SelectedItem?.ToString() ?? "Any category";
            var from = fromDatePicker.Value.Date;
            var to = toDatePicker.Value.Date;

            if (from > to)
            {
                MessageBox.Show("Invalid date range.");
                return;
            }

            var results = GetEventsInRange(from, to, cat).ToList();
            DisplayEvents(results);
            TrackSearch(cat);
            UpdateRecommendations();

            engagementLabel.Text = results.Count == 0
                ? "No events found for your criteria."
                : $"Found {results.Count} event(s). Double-click to view details.";
        }

        private void ViewAllButton_Click(object sender, EventArgs e)
        {
            ShowAllEvents();
            engagementLabel.Text = "Showing all upcoming events.";
        }

        private void ShowAllEvents()
        {
            var all = eventsByDate.Values.SelectMany(x => x).OrderBy(x => x.Date).ToList();
            DisplayEvents(all);
        }

        private void DisplayEvents(IEnumerable<EventItem> events)
        {
            eventsGrid.Columns.Clear();
            eventsGrid.Rows.Clear();

            eventsGrid.Columns.Add("Title", "Title");
            eventsGrid.Columns.Add("Category", "Category");
            eventsGrid.Columns.Add("Date", "Date");
            eventsGrid.Columns.Add("Location", "Location");
            eventsGrid.Columns.Add("Description", "Description");

            foreach (var e in events)
            {
                eventsGrid.Rows.Add(e.Title, e.Category, e.Date.ToString("yyyy-MM-dd"), e.Location, WrapText(e.Description));
            }

            eventsGrid.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

        }

        private void TrackSearch(string category)
        {
            if (string.IsNullOrWhiteSpace(category)) return;
            recentSearches.Enqueue(category);
            if (recentSearches.Count > RecentSearchLimit)
                recentSearches.Dequeue();
        }

        private void UpdateRecommendations()
        {
            var freq = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var c in recentSearches)
            {
                if (freq.ContainsKey(c)) freq[c]++;
                else freq[c] = 1;
            }

            List<EventItem> recommendations;
            if (freq.Count == 0)
            {
                recommendations = eventsByDate.Values.SelectMany(x => x).OrderBy(e => e.Date).Take(5).ToList();
            }
            else
            {
                var topCat = freq.OrderByDescending(kv => kv.Value).First().Key;
                recommendations = eventsByDate.Values.SelectMany(x => x)
                    .Where(e => e.Category.Equals(topCat, StringComparison.OrdinalIgnoreCase))
                    .OrderBy(e => e.Date)
                    .Take(10)
                    .ToList();
            }

            recommendationsFlow.Controls.Clear();

            foreach (var r in recommendations)
            {
                var lbl = new Label
                {
                    AutoSize = true,
                    MaximumSize = new Size(recommendationsFlow.Width - 20, 0),
                    Text = $"{r.Title}\n{r.Category} — {r.Date:yyyy-MM-dd}\n{WrapText(r.Description)}",
                    Font = new Font("Segoe UI", 10),
                    Padding = new Padding(5),
                    BackColor = Color.White,
                    Margin = new Padding(4)
                };
                recommendationsFlow.Controls.Add(lbl);
            }
        }

        private static string WrapText(string text, int wordsPerLine = 7)
        {
            if (string.IsNullOrWhiteSpace(text)) return text;
            var words = Regex.Split(text, @"\s+");
            var lines = new List<string>();
            for (int i = 0; i < words.Length; i += wordsPerLine)
                lines.Add(string.Join(" ", words.Skip(i).Take(wordsPerLine)));
            return string.Join(Environment.NewLine, lines);
        }

        private void Local_Events_Announcements_Resize(object sender, EventArgs e)
        {
            foreach (Control c in recommendationsFlow.Controls)
            {
                if (c is Label lbl)
                    lbl.MaximumSize = new Size(recommendationsFlow.Width - 20, 0);
            }
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private class EventItem
        {
            public string Title { get; }
            public string Category { get; }
            public DateTime Date { get; }
            public string Location { get; }
            public string Description { get; }

            public EventItem(string title, string category, DateTime date, string location, string description)
            {
                Title = title;
                Category = category;
                Date = date;
                Location = location;
                Description = description;
            }
        }
    }
}
