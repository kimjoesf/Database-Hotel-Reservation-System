using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace HotelReservationSystem.Forms
{
    /// <summary>
    /// Form for managing reservations - create, view, check-in, check-out, cancel
    /// </summary>
    public partial class ReservationsForm : Form
    {
        private readonly Database.DatabaseConnection _db;
        private DataGridView dgvReservations;
        private ComboBox cmbCustomer, cmbRoom, cmbEmployee, cmbStatusFilter;
        private DateTimePicker dtpCheckIn, dtpCheckOut;
        private TextBox txtSpecialRequests, txtSearch;
        private Button btnCreate, btnCheckIn, btnCheckOut, btnCancel, btnClear, btnBack, btnAddService;
        private int selectedReservationId = 0;

        public ReservationsForm()
        {
            _db = new Database.DatabaseConnection();
            InitializeComponent();
            LoadCustomers();
            LoadRooms();
            LoadEmployees();
            LoadReservations();
        }

        private void InitializeComponent()
        {
            this.Text = "Reservation Management";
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
                Text = "Reservation Management",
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
                Size = new Size(1140, 40)
            };

            var lblSearch = new Label { Text = "Search:", Location = new Point(0, 10), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtSearch = new TextBox { Location = new Point(55, 8), Size = new Size(150, 25), Font = new Font("Segoe UI", 10) };
            txtSearch.TextChanged += TxtSearch_TextChanged;

            var lblStatusFilter = new Label { Text = "Status:", Location = new Point(230, 10), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbStatusFilter = new ComboBox { Location = new Point(280, 8), Size = new Size(130, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatusFilter.Items.AddRange(new object[] { "All", "Pending", "Confirmed", "Checked In", "Checked Out", "Cancelled" });
            cmbStatusFilter.SelectedIndex = 0;
            cmbStatusFilter.SelectedIndexChanged += CmbStatusFilter_SelectedIndexChanged;

            filterPanel.Controls.AddRange(new Control[] { lblSearch, txtSearch, lblStatusFilter, cmbStatusFilter });

            // Data Grid
            dgvReservations = new DataGridView
            {
                Location = new Point(20, 120),
                Size = new Size(780, 580),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvReservations.SelectionChanged += DgvReservations_SelectionChanged;
            StyleDataGridView(dgvReservations);

            // Input Panel
            var inputPanel = new Panel
            {
                Location = new Point(820, 120),
                Size = new Size(340, 420),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblInputTitle = new Label
            {
                Text = "New Reservation",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(20, 15),
                AutoSize = true
            };

            int yPos = 50;

            var lblCustomer = new Label { Text = "Customer:", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Segoe UI", 9) };
            yPos += 20;
            cmbCustomer = new ComboBox { Location = new Point(20, yPos), Size = new Size(300, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            yPos += 35;

            var lblRoom = new Label { Text = "Room:", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Segoe UI", 9) };
            yPos += 20;
            cmbRoom = new ComboBox { Location = new Point(20, yPos), Size = new Size(300, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            yPos += 35;

            var lblEmployee = new Label { Text = "Handled By:", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Segoe UI", 9) };
            yPos += 20;
            cmbEmployee = new ComboBox { Location = new Point(20, yPos), Size = new Size(300, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            yPos += 35;

            var lblCheckIn = new Label { Text = "Check-In Date:", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Segoe UI", 9) };
            yPos += 20;
            dtpCheckIn = new DateTimePicker { Location = new Point(20, yPos), Size = new Size(140, 25), Format = DateTimePickerFormat.Short, MinDate = DateTime.Today };
            var lblCheckOut = new Label { Text = "Check-Out:", Location = new Point(180, yPos - 20), AutoSize = true, Font = new Font("Segoe UI", 9) };
            dtpCheckOut = new DateTimePicker { Location = new Point(180, yPos), Size = new Size(140, 25), Format = DateTimePickerFormat.Short, MinDate = DateTime.Today.AddDays(1) };
            yPos += 35;

            var lblRequests = new Label { Text = "Special Requests:", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Segoe UI", 9) };
            yPos += 20;
            txtSpecialRequests = new TextBox { Location = new Point(20, yPos), Size = new Size(300, 60), Multiline = true, Font = new Font("Segoe UI", 10) };
            yPos += 70;

            inputPanel.Controls.AddRange(new Control[] { 
                lblInputTitle, lblCustomer, cmbCustomer, lblRoom, cmbRoom, 
                lblEmployee, cmbEmployee, lblCheckIn, dtpCheckIn, lblCheckOut, dtpCheckOut,
                lblRequests, txtSpecialRequests
            });

            // Buttons Panel
            var buttonsPanel = new Panel
            {
                Location = new Point(820, 550),
                Size = new Size(340, 150)
            };

            btnCreate = new Button { Text = "Create", Location = new Point(10, 10), Size = new Size(100, 35), BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10), Cursor = Cursors.Hand };
            btnCreate.Click += BtnCreate_Click;

            btnCheckIn = new Button { Text = "Check In", Location = new Point(120, 10), Size = new Size(100, 35), BackColor = Color.FromArgb(52, 152, 219), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10), Cursor = Cursors.Hand };
            btnCheckIn.Click += BtnCheckIn_Click;

            btnCheckOut = new Button { Text = "Check Out", Location = new Point(230, 10), Size = new Size(100, 35), BackColor = Color.FromArgb(155, 89, 182), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10), Cursor = Cursors.Hand };
            btnCheckOut.Click += BtnCheckOut_Click;

            btnCancel = new Button { Text = "Cancel Reservation", Location = new Point(10, 55), Size = new Size(160, 35), BackColor = Color.FromArgb(231, 76, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10), Cursor = Cursors.Hand };
            btnCancel.Click += BtnCancel_Click;

            btnAddService = new Button { Text = "Add Service", Location = new Point(180, 55), Size = new Size(150, 35), BackColor = Color.FromArgb(241, 196, 15), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10), Cursor = Cursors.Hand };
            btnAddService.Click += BtnAddService_Click;

            btnClear = new Button { Text = "Clear Form", Location = new Point(10, 100), Size = new Size(100, 35), BackColor = Color.FromArgb(149, 165, 166), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10), Cursor = Cursors.Hand };
            btnClear.Click += BtnClear_Click;

            buttonsPanel.Controls.AddRange(new Control[] { btnCreate, btnCheckIn, btnCheckOut, btnCancel, btnAddService, btnClear });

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

            this.Controls.AddRange(new Control[] { headerPanel, filterPanel, dgvReservations, inputPanel, buttonsPanel, btnBack });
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

        private void LoadCustomers()
        {
            try
            {
                var dt = _db.ExecuteQuery("SELECT customer_id, CONCAT(first_name, ' ', last_name) AS name FROM customer ORDER BY last_name");
                cmbCustomer.DisplayMember = "name";
                cmbCustomer.ValueMember = "customer_id";
                cmbCustomer.DataSource = dt;
            }
            catch { }
        }

        private void LoadRooms()
        {
            try
            {
                var dt = _db.ExecuteQuery(@"SELECT r.room_id, CONCAT(r.room_number, ' - ', rt.type_name, ' ($', rt.base_price, ')') AS room_info
                                            FROM room r JOIN room_type rt ON r.type_id = rt.type_id
                                            WHERE r.status = 'Available' ORDER BY r.room_number");
                cmbRoom.DisplayMember = "room_info";
                cmbRoom.ValueMember = "room_id";
                cmbRoom.DataSource = dt;
            }
            catch { }
        }

        private void LoadEmployees()
        {
            try
            {
                var dt = _db.ExecuteQuery("SELECT employee_id, CONCAT(first_name, ' ', last_name) AS name FROM employee WHERE status = 'Active' ORDER BY last_name");
                cmbEmployee.DisplayMember = "name";
                cmbEmployee.ValueMember = "employee_id";
                cmbEmployee.DataSource = dt;
            }
            catch { }
        }

        private void LoadReservations(string search = "", string status = "All")
        {
            try
            {
                string query = @"SELECT res.reservation_id, 
                                CONCAT(c.first_name, ' ', c.last_name) AS 'Guest',
                                c.phone AS 'Phone',
                                r.room_number AS 'Room',
                                rt.type_name AS 'Room Type',
                                res.check_in_date AS 'Check In',
                                res.check_out_date AS 'Check Out',
                                DATEDIFF(day, res.check_in_date, res.check_out_date) AS 'Nights',
                                res.total_price AS 'Total',
                                res.status AS 'Status',
                                CONCAT(e.first_name, ' ', e.last_name) AS 'Handled By'
                                FROM reservation res
                                JOIN customer c ON res.customer_id = c.customer_id
                                JOIN reservation_room rr ON res.reservation_id = rr.reservation_id
                                JOIN room r ON rr.room_id = r.room_id
                                JOIN room_type rt ON r.type_id = rt.type_id
                                LEFT JOIN employee e ON res.employee_id = e.employee_id
                                WHERE 1=1";

                var parameters = new System.Collections.Generic.List<SqlParameter>();

                if (!string.IsNullOrEmpty(search))
                {
                    query += " AND (c.first_name LIKE @search OR c.last_name LIKE @search OR r.room_number LIKE @search)";
                    parameters.Add(new SqlParameter("@search", $"%{search}%"));
                }

                if (status != "All")
                {
                    query += " AND res.status = @status";
                    parameters.Add(new SqlParameter("@status", status));
                }

                query += " ORDER BY res.check_in_date DESC";

                var dt = _db.ExecuteQuery(query, parameters.ToArray());
                dgvReservations.DataSource = dt;

                if (dgvReservations.Columns["reservation_id"] != null)
                    dgvReservations.Columns["reservation_id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading reservations: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadReservations(txtSearch.Text, cmbStatusFilter.SelectedItem?.ToString() ?? "All");
        }

        private void CmbStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadReservations(txtSearch.Text, cmbStatusFilter.SelectedItem?.ToString() ?? "All");
        }

        private void DgvReservations_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvReservations.SelectedRows.Count > 0)
            {
                var row = dgvReservations.SelectedRows[0];
                selectedReservationId = Convert.ToInt32(row.Cells["reservation_id"].Value);
            }
        }

        private void BtnCreate_Click(object sender, EventArgs e)
        {
            if (cmbCustomer.SelectedValue == null || cmbRoom.SelectedValue == null)
            {
                MessageBox.Show("Please select a customer and room.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtpCheckOut.Value <= dtpCheckIn.Value)
            {
                MessageBox.Show("Check-out date must be after check-in date.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Check room availability
                var availableRooms = _db.ExecuteStoredProcedure("sp_check_room_availability",
                    new SqlParameter("@p_check_in", dtpCheckIn.Value),
                    new SqlParameter("@p_check_out", dtpCheckOut.Value));

                bool roomAvailable = false;
                int roomId = Convert.ToInt32(cmbRoom.SelectedValue);
                foreach (DataRow row in availableRooms.Rows)
                {
                    if (Convert.ToInt32(row["room_id"]) == roomId)
                    {
                        roomAvailable = true;
                        break;
                    }
                }

                if (!roomAvailable)
                {
                    MessageBox.Show("This room is not available for the selected dates.", "Room Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Create reservation using stored procedure
                var pReservationId = new SqlParameter("@p_reservation_id", SqlDbType.Int);
                pReservationId.Direction = ParameterDirection.Output;

                _db.ExecuteStoredProcedureNonQuery("sp_create_reservation",
                    new SqlParameter("@p_customer_id", cmbCustomer.SelectedValue),
                    new SqlParameter("@p_employee_id", cmbEmployee.SelectedValue ?? DBNull.Value),
                    new SqlParameter("@p_room_id", roomId),
                    new SqlParameter("@p_check_in", dtpCheckIn.Value),
                    new SqlParameter("@p_check_out", dtpCheckOut.Value),
                    new SqlParameter("@p_special_requests", txtSpecialRequests.Text),
                    pReservationId);

                MessageBox.Show($"Reservation created successfully!\nReservation ID: {pReservationId.Value}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadReservations();
                LoadRooms(); // Refresh available rooms
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating reservation: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCheckIn_Click(object sender, EventArgs e)
        {
            if (selectedReservationId == 0)
            {
                MessageBox.Show("Please select a reservation.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _db.ExecuteStoredProcedureNonQuery("sp_check_in",
                    new SqlParameter("@p_reservation_id", selectedReservationId));

                MessageBox.Show("Check-in successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadReservations();
                LoadRooms();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during check-in: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCheckOut_Click(object sender, EventArgs e)
        {
            if (selectedReservationId == 0)
            {
                MessageBox.Show("Please select a reservation.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _db.ExecuteStoredProcedureNonQuery("sp_check_out",
                    new SqlParameter("@p_reservation_id", selectedReservationId));

                MessageBox.Show("Check-out successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadReservations();
                LoadRooms();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during check-out: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            if (selectedReservationId == 0)
            {
                MessageBox.Show("Please select a reservation to cancel.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Are you sure you want to cancel this reservation?", 
                "Confirm Cancellation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    _db.ExecuteStoredProcedureNonQuery("sp_cancel_reservation",
                        new SqlParameter("@p_reservation_id", selectedReservationId));

                    MessageBox.Show("Reservation cancelled successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadReservations();
                    LoadRooms();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error cancelling reservation: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnAddService_Click(object sender, EventArgs e)
        {
            if (selectedReservationId == 0)
            {
                MessageBox.Show("Please select a reservation first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var serviceForm = new AddServiceForm(_db, selectedReservationId))
            {
                if (serviceForm.ShowDialog() == DialogResult.OK)
                {
                    LoadReservations();
                }
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void ClearInputs()
        {
            selectedReservationId = 0;
            if (cmbCustomer.Items.Count > 0) cmbCustomer.SelectedIndex = 0;
            if (cmbRoom.Items.Count > 0) cmbRoom.SelectedIndex = 0;
            if (cmbEmployee.Items.Count > 0) cmbEmployee.SelectedIndex = 0;
            dtpCheckIn.Value = DateTime.Today;
            dtpCheckOut.Value = DateTime.Today.AddDays(1);
            txtSpecialRequests.Clear();
            dgvReservations.ClearSelection();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _db.Dispose();
            base.OnFormClosed(e);
        }
    }

    /// <summary>
    /// Dialog form for adding services to a reservation
    /// </summary>
    public class AddServiceForm : Form
    {
        private readonly Database.DatabaseConnection _db;
        private readonly int _reservationId;
        private ComboBox cmbService;
        private NumericUpDown numQuantity;

        public AddServiceForm(Database.DatabaseConnection db, int reservationId)
        {
            _db = db;
            _reservationId = reservationId;

            this.Text = "Add Service";
            this.Size = new Size(350, 200);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            var lblService = new Label { Text = "Service:", Location = new Point(20, 20), AutoSize = true };
            cmbService = new ComboBox { Location = new Point(20, 45), Size = new Size(300, 25), DropDownStyle = ComboBoxStyle.DropDownList };

            var lblQty = new Label { Text = "Quantity:", Location = new Point(20, 80), AutoSize = true };
            numQuantity = new NumericUpDown { Location = new Point(20, 105), Size = new Size(80, 25), Minimum = 1, Maximum = 10, Value = 1 };

            var btnAdd = new Button { Text = "Add", Location = new Point(140, 105), Size = new Size(80, 30), BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, DialogResult = DialogResult.OK };
            btnAdd.Click += BtnAdd_Click;

            var btnCancel = new Button { Text = "Cancel", Location = new Point(230, 105), Size = new Size(80, 30), BackColor = Color.FromArgb(149, 165, 166), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, DialogResult = DialogResult.Cancel };

            this.Controls.AddRange(new Control[] { lblService, cmbService, lblQty, numQuantity, btnAdd, btnCancel });

            LoadServices();
        }

        private void LoadServices()
        {
            try
            {
                var dt = _db.ExecuteQuery("SELECT service_id, CONCAT(service_name, ' - $', price) AS service_info FROM service ORDER BY service_name");
                cmbService.DisplayMember = "service_info";
                cmbService.ValueMember = "service_id";
                cmbService.DataSource = dt;
            }
            catch { }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                _db.ExecuteStoredProcedureNonQuery("sp_add_service",
                    new SqlParameter("@p_reservation_id", _reservationId),
                    new SqlParameter("@p_service_id", cmbService.SelectedValue),
                    new SqlParameter("@p_quantity", numQuantity.Value));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding service: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
