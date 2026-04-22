using System;
using System.Drawing;
using System.Windows.Forms;

namespace HotelReservationSystem.Forms
{
    /// <summary>
    /// Main Dashboard form with navigation to all modules
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly Database.DatabaseConnection _db;

        public MainForm()
        {
            _db = new Database.DatabaseConnection();
            InitializeComponent();
            CheckDatabaseConnection();
        }

        private void InitializeComponent()
        {
            this.Text = "Hotel Reservation System";
            this.Size = new Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1000, 600);
            this.BackColor = Color.FromArgb(240, 240, 245);

            // Header Panel
            var headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(41, 128, 185)
            };

            var lblTitle = new Label
            {
                Text = "Hotel Reservation System",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(30, 20)
            };

            var lblSubtitle = new Label
            {
                Text = "Dashboard",
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.FromArgb(200, 220, 255),
                AutoSize = true,
                Location = new Point(35, 52)
            };

            headerPanel.Controls.AddRange(new Control[] { lblTitle, lblSubtitle });

            // Navigation Panel (Left Side)
            var navPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 250,
                BackColor = Color.FromArgb(52, 73, 94)
            };

            // Navigation Buttons
            var buttons = new (string Text, string Icon, Action Click)[]
            {
                ("Dashboard", "H", () => ShowDashboard()),
                ("Customers", "C", () => OpenForm(new CustomersForm())),
                ("Rooms", "R", () => OpenForm(new RoomsForm())),
                ("Reservations", "R", () => OpenForm(new ReservationsForm())),
                ("Payments", "P", () => OpenForm(new PaymentsForm())),
                ("Services", "S", () => OpenForm(new ServicesForm())),
                ("Employees", "E", () => OpenForm(new EmployeesForm())),
                ("Reports", "R", () => OpenForm(new ReportsForm()))
            };

            int yPos = 20;
            foreach (var (text, icon, click) in buttons)
            {
                var btn = CreateNavButton(text, icon, yPos);
                btn.Click += (s, e) => click();
                navPanel.Controls.Add(btn);
                yPos += 55;
            }

            // Content Panel (Center)
            var contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(240, 240, 245),
                Padding = new Padding(20)
            };

            // Dashboard Content
            var dashboardPanel = CreateDashboardContent();
            contentPanel.Controls.Add(dashboardPanel);

            // Status Bar
            var statusStrip = new StatusStrip
            {
                BackColor = Color.FromArgb(52, 73, 94)
            };
            var statusLabel = new ToolStripStatusLabel
            {
                Text = "Ready",
                ForeColor = Color.White
            };
            statusStrip.Items.Add(statusLabel);

            this.Controls.AddRange(new Control[] { contentPanel, navPanel, headerPanel, statusStrip });
        }

        private Button CreateNavButton(string text, string icon, int yPos)
        {
            var btn = new Button
            {
                Text = $"    {text}",
                Width = 250,
                Height = 45,
                Location = new Point(0, yPos),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11),
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(41, 128, 185);
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(52, 152, 219);

            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(41, 128, 185);
            btn.MouseLeave += (s, e) => btn.BackColor = Color.Transparent;

            return btn;
        }

        private Panel CreateDashboardContent()
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(240, 240, 245)
            };

            // Statistics Cards
            var statsPanel = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(900, 150)
            };

            var stats = new (string Title, string Query, Color Color)[]
            {
                ("Total Customers", "SELECT COUNT(*) FROM customer", Color.FromArgb(46, 204, 113)),
                ("Available Rooms", "SELECT COUNT(*) FROM room WHERE status = 'Available'", Color.FromArgb(52, 152, 219)),
                ("Active Reservations", "SELECT COUNT(*) FROM reservation WHERE status IN ('Confirmed', 'Checked In')", Color.FromArgb(155, 89, 182)),
                ("Today's Revenue", "SELECT ISNULL(SUM(amount), 0) FROM payment WHERE CAST(payment_date AS DATE) = CAST(GETDATE() AS DATE) AND status = 'Completed'", Color.FromArgb(241, 196, 15))
            };

            int xPos = 0;
            foreach (var (title, query, color) in stats)
            {
                var card = CreateStatCard(title, query, color, xPos);
                statsPanel.Controls.Add(card);
                xPos += 220;
            }

            // Recent Reservations
            var recentPanel = new Panel
            {
                Location = new Point(0, 170),
                Size = new Size(900, 350),
                BackColor = Color.White
            };

            var lblRecent = new Label
            {
                Text = "Recent Reservations",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(20, 15),
                AutoSize = true
            };

            var dgvRecent = new DataGridView
            {
                Location = new Point(20, 50),
                Size = new Size(860, 280),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            try
            {
                var dt = _db.ExecuteQuery(
                    "SELECT TOP 10 r.reservation_id, CONCAT(c.first_name, ' ', c.last_name) AS Guest, " +
                    "rm.room_number AS Room, r.check_in_date AS 'Check In', r.check_out_date AS 'Check Out', " +
                    "r.total_price AS Total, r.status AS Status " +
                    "FROM reservation r " +
                    "JOIN customer c ON r.customer_id = c.customer_id " +
                    "JOIN reservation_room rr ON r.reservation_id = rr.reservation_id " +
                    "JOIN room rm ON rr.room_id = rm.room_id " +
                    "ORDER BY r.booking_date DESC");
                dgvRecent.DataSource = dt;
                StyleDataGridView(dgvRecent);
            }
            catch { }

            recentPanel.Controls.AddRange(new Control[] { lblRecent, dgvRecent });

            panel.Controls.AddRange(new Control[] { statsPanel, recentPanel });
            return panel;
        }

        private Panel CreateStatCard(string title, string query, Color color, int xPos)
        {
            var card = new Panel
            {
                Location = new Point(xPos, 0),
                Size = new Size(200, 130),
                BackColor = color
            };

            var lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(255, 255, 255, 200),
                Location = new Point(15, 15),
                AutoSize = true
            };

            var lblValue = new Label
            {
                Text = "...",
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(15, 50),
                AutoSize = true
            };

            try
            {
                var result = _db.ExecuteScalar(query);
                if (result != null)
                {
                    if (title.Contains("Revenue"))
                        lblValue.Text = "$" + Convert.ToDecimal(result).ToString("N0");
                    else
                        lblValue.Text = result.ToString();
                }
            }
            catch
            {
                lblValue.Text = "0";
            }

            card.Controls.AddRange(new Control[] { lblTitle, lblValue });
            return card;
        }

        private void StyleDataGridView(DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgv.DefaultCellStyle.Padding = new Padding(5);
            dgv.RowTemplate.Height = 35;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 250);
        }

        private void CheckDatabaseConnection()
        {
            if (!_db.TestConnection())
            {
                MessageBox.Show(
                    "Could not connect to the database. Please ensure SQL Server is running and the database exists.\n\n" +
                    "Run the hotel_reservation_sqlserver.sql script first to create the database.",
                    "Database Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void ShowDashboard()
        {
            // Refresh the current form (dashboard)
            var newForm = new MainForm();
            newForm.Show();
            this.Close();
        }

        private void OpenForm(Form form)
        {
            form.MdiParent = null;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.FormClosed += (s, e) => this.Show();
            this.Hide();
            form.Show();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _db.Dispose();
            base.OnFormClosed(e);
        }
    }
}
