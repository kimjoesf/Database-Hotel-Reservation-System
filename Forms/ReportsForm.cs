using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace HotelReservationSystem.Forms
{
    /// <summary>
    /// Form for viewing various reports and statistics
    /// </summary>
    public partial class ReportsForm : Form
    {
        private readonly Database.DatabaseConnection _db;
        private DataGridView dgvReport;
        private ComboBox cmbReportType, cmbMonth, cmbYear;
        private Button btnGenerate, btnBack;
        private Label lblReportTitle;
        private Panel statsPanel;

        public ReportsForm()
        {
            _db = new Database.DatabaseConnection();
            InitializeComponent();
            LoadDefaultReport();
        }

        private void InitializeComponent()
        {
            this.Text = "Reports & Analytics";
            this.Size = new Size(1200, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1000, 650);
            this.BackColor = Color.FromArgb(240, 240, 245);

            // Header
            var headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(41, 128, 185)
            };

            var lblTitle = new Label
            {
                Text = "Reports & Analytics",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 15)
            };

            headerPanel.Controls.Add(lblTitle);

            // Filter Panel
            var filterPanel = new Panel
            {
                Location = new Point(20, 70),
                Size = new Size(1140, 50)
            };

            var lblReportType = new Label { Text = "Report Type:", Location = new Point(0, 15), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbReportType = new ComboBox { Location = new Point(90, 12), Size = new Size(200, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbReportType.Items.AddRange(new object[] { 
                "Revenue Summary", 
                "Room Occupancy", 
                "Top Customers", 
                "Popular Services", 
                "Employee Performance",
                "Monthly Reservations",
                "Room Type Revenue"
            });
            cmbReportType.SelectedIndex = 0;

            var lblMonth = new Label { Text = "Month:", Location = new Point(320, 15), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbMonth = new ComboBox { Location = new Point(375, 12), Size = new Size(100, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbMonth.Items.AddRange(new object[] { "All", "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" });
            cmbMonth.SelectedIndex = 0;

            var lblYear = new Label { Text = "Year:", Location = new Point(500, 15), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbYear = new ComboBox { Location = new Point(545, 12), Size = new Size(80, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            for (int y = DateTime.Now.Year; y >= 2020; y--) cmbYear.Items.Add(y);
            cmbYear.SelectedIndex = 0;

            btnGenerate = new Button { Text = "Generate Report", Location = new Point(980, 10), Size = new Size(140, 35), BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10), Cursor = Cursors.Hand };
            btnGenerate.Click += BtnGenerate_Click;

            filterPanel.Controls.AddRange(new Control[] { lblReportType, cmbReportType, lblMonth, cmbMonth, lblYear, cmbYear, btnGenerate });

            // Stats Panel
            statsPanel = new Panel
            {
                Location = new Point(20, 130),
                Size = new Size(1140, 100),
                BackColor = Color.Transparent
            };

            // Report Title
            lblReportTitle = new Label
            {
                Text = "Revenue Summary",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(20, 240),
                AutoSize = true
            };

            // Data Grid
            dgvReport = new DataGridView
            {
                Location = new Point(20, 270),
                Size = new Size(1140, 400),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            StyleDataGridView(dgvReport);

            // Back Button
            btnBack = new Button
            {
                Text = "Back to Dashboard",
                Location = new Point(1000, 70),
                Size = new Size(160, 35),
                BackColor = Color.FromArgb(52, 73, 94),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Click += (s, e) => { this.Close(); };

            this.Controls.AddRange(new Control[] { headerPanel, filterPanel, statsPanel, lblReportTitle, dgvReport, btnBack });
        }

        private void StyleDataGridView(DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgv.RowTemplate.Height = 30;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 250);
        }

        private void LoadDefaultReport()
        {
            GenerateRevenueSummary();
        }

        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            string reportType = cmbReportType.SelectedItem?.ToString() ?? "Revenue Summary";
            lblReportTitle.Text = reportType;

            switch (reportType)
            {
                case "Revenue Summary":
                    GenerateRevenueSummary();
                    break;
                case "Room Occupancy":
                    GenerateRoomOccupancy();
                    break;
                case "Top Customers":
                    GenerateTopCustomers();
                    break;
                case "Popular Services":
                    GeneratePopularServices();
                    break;
                case "Employee Performance":
                    GenerateEmployeePerformance();
                    break;
                case "Monthly Reservations":
                    GenerateMonthlyReservations();
                    break;
                case "Room Type Revenue":
                    GenerateRoomTypeRevenue();
                    break;
            }
        }

        private void GenerateRevenueSummary()
        {
            statsPanel.Controls.Clear();
            
            try
            {
                // Get summary stats
                var totalRevenue = _db.ExecuteScalar("SELECT ISNULL(SUM(total_price), 0) FROM reservation WHERE status != 'Cancelled'");
                var totalReservations = _db.ExecuteScalar("SELECT COUNT(*) FROM reservation WHERE status != 'Cancelled'");
                var avgReservation = _db.ExecuteScalar("SELECT ISNULL(AVG(total_price), 0) FROM reservation WHERE status != 'Cancelled'");

                AddStatCard("Total Revenue", "$" + Convert.ToDecimal(totalRevenue).ToString("N0"), Color.FromArgb(46, 204, 113), 0);
                AddStatCard("Total Reservations", totalReservations.ToString(), Color.FromArgb(52, 152, 219), 280);
                AddStatCard("Average Value", "$" + Convert.ToDecimal(avgReservation).ToString("N0"), Color.FromArgb(155, 89, 182), 560);

                // Monthly revenue data
                var dt = _db.ExecuteQuery("SELECT TOP 12 * FROM v_revenue_report");
                dgvReport.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating report: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerateRoomOccupancy()
        {
            statsPanel.Controls.Clear();

            try
            {
                var totalRooms = _db.ExecuteScalar("SELECT COUNT(*) FROM room");
                var available = _db.ExecuteScalar("SELECT COUNT(*) FROM room WHERE status = 'Available'");
                var occupied = _db.ExecuteScalar("SELECT COUNT(*) FROM room WHERE status = 'Occupied'");

                AddStatCard("Total Rooms", totalRooms.ToString(), Color.FromArgb(52, 73, 94), 0);
                AddStatCard("Available", available.ToString(), Color.FromArgb(46, 204, 113), 280);
                AddStatCard("Occupied", occupied.ToString(), Color.FromArgb(231, 76, 60), 560);

                var dt = _db.ExecuteQuery("SELECT * FROM v_room_occupancy");
                dgvReport.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating report: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerateTopCustomers()
        {
            statsPanel.Controls.Clear();

            try
            {
                var dt = _db.ExecuteQuery("SELECT TOP 20 * FROM v_customer_history ORDER BY total_spent DESC");
                dgvReport.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating report: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GeneratePopularServices()
        {
            statsPanel.Controls.Clear();

            try
            {
                var totalServices = _db.ExecuteScalar("SELECT ISNULL(SUM(rs.quantity), 0) FROM reservation_service rs");
                var serviceRevenue = _db.ExecuteScalar("SELECT ISNULL(SUM(s.price * rs.quantity), 0) FROM reservation_service rs JOIN service s ON rs.service_id = s.service_id");

                AddStatCard("Services Ordered", totalServices.ToString(), Color.FromArgb(241, 196, 15), 0);
                AddStatCard("Service Revenue", "$" + Convert.ToDecimal(serviceRevenue).ToString("N0"), Color.FromArgb(46, 204, 113), 280);

                var dt = _db.ExecuteQuery(@"
                    SELECT s.service_name AS 'Service', s.price AS 'Price', 
                           COUNT(rs.reservation_service_id) AS 'Times Ordered',
                           SUM(rs.quantity) AS 'Total Quantity',
                           SUM(s.price * rs.quantity) AS 'Total Revenue'
                    FROM service s
                    LEFT JOIN reservation_service rs ON s.service_id = rs.service_id
                    GROUP BY s.service_id, s.service_name, s.price
                    ORDER BY [Times Ordered] DESC");
                dgvReport.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating report: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerateEmployeePerformance()
        {
            statsPanel.Controls.Clear();

            try
            {
                var dt = _db.ExecuteQuery(@"
                    SELECT CONCAT(e.first_name, ' ', e.last_name) AS 'Employee',
                           e.position AS 'Position',
                           COUNT(res.reservation_id) AS 'Reservations Handled',
                           SUM(res.total_price) AS 'Revenue Generated',
                           ROUND(AVG(res.total_price), 2) AS 'Avg Reservation Value'
                    FROM employee e
                    LEFT JOIN reservation res ON e.employee_id = res.employee_id
                    WHERE e.status = 'Active'
                    GROUP BY e.employee_id, e.first_name, e.last_name, e.position
                    ORDER BY [Reservations Handled] DESC");
                dgvReport.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating report: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerateMonthlyReservations()
        {
            statsPanel.Controls.Clear();

            try
            {
                int year = cmbYear.SelectedItem != null ? Convert.ToInt32(cmbYear.SelectedItem) : DateTime.Now.Year;
                int month = cmbMonth.SelectedIndex;

                if (month == 0) // All months
                {
                    var dt = _db.ExecuteQuery(@"
                        SELECT MONTH(check_in_date) AS 'Month',
                               YEAR(check_in_date) AS 'Year',
                               COUNT(*) AS 'Total Reservations',
                               SUM(CASE WHEN status = 'Confirmed' THEN 1 ELSE 0 END) AS 'Confirmed',
                               SUM(CASE WHEN status = 'Cancelled' THEN 1 ELSE 0 END) AS 'Cancelled',
                               SUM(CASE WHEN status = 'Checked Out' THEN 1 ELSE 0 END) AS 'Completed',
                               SUM(total_price) AS 'Revenue'
                        FROM reservation
                        WHERE YEAR(check_in_date) = @year
                        GROUP BY YEAR(check_in_date), MONTH(check_in_date)
                        ORDER BY [Month]",
                        new SqlParameter("@year", year));
                    dgvReport.DataSource = dt;
                }
                else
                {
                    var dt = _db.ExecuteQuery(@"
                        SELECT res.reservation_id AS 'ID',
                               CONCAT(c.first_name, ' ', c.last_name) AS 'Guest',
                               r.room_number AS 'Room',
                               res.check_in_date AS 'Check In',
                               res.check_out_date AS 'Check Out',
                               res.total_price AS 'Total',
                               res.status AS 'Status'
                        FROM reservation res
                        JOIN customer c ON res.customer_id = c.customer_id
                        JOIN reservation_room rr ON res.reservation_id = rr.reservation_id
                        JOIN room r ON rr.room_id = r.room_id
                        WHERE YEAR(res.check_in_date) = @year AND MONTH(res.check_in_date) = @month
                        ORDER BY res.check_in_date",
                        new SqlParameter("@year", year),
                        new SqlParameter("@month", month));
                    dgvReport.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating report: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerateRoomTypeRevenue()
        {
            statsPanel.Controls.Clear();

            try
            {
                var dt = _db.ExecuteQuery(@"
                    SELECT rt.type_name AS 'Room Type',
                           rt.base_price AS 'Base Price',
                           COUNT(DISTINCT res.reservation_id) AS 'Total Bookings',
                           SUM(DATEDIFF(day, res.check_in_date, res.check_out_date)) AS 'Total Nights',
                           SUM(res.total_price) AS 'Total Revenue',
                           ROUND(AVG(res.total_price), 2) AS 'Avg Booking Value'
                    FROM room_type rt
                    LEFT JOIN room r ON rt.type_id = r.type_id
                    LEFT JOIN reservation_room rr ON r.room_id = rr.room_id
                    LEFT JOIN reservation res ON rr.reservation_id = res.reservation_id AND res.status != 'Cancelled'
                    GROUP BY rt.type_id, rt.type_name, rt.base_price
                    ORDER BY [Total Revenue] DESC");
                dgvReport.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating report: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddStatCard(string title, string value, Color color, int xPos)
        {
            var card = new Panel
            {
                Location = new Point(xPos, 0),
                Size = new Size(260, 90),
                BackColor = color
            };

            var lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(255, 255, 255, 200),
                Location = new Point(15, 10),
                AutoSize = true
            };

            var lblValue = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(15, 40),
                AutoSize = true
            };

            card.Controls.AddRange(new Control[] { lblTitle, lblValue });
            statsPanel.Controls.Add(card);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _db.Dispose();
            base.OnFormClosed(e);
        }
    }
}
