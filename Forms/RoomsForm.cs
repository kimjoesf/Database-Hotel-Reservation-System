using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace HotelReservationSystem.Forms
{
    /// <summary>
    /// Form for managing rooms - CRUD operations with filtering
    /// </summary>
    public partial class RoomsForm : Form
    {
        private readonly Database.DatabaseConnection _db;
        private DataGridView dgvRooms;
        private ComboBox cmbRoomType, cmbStatus;
        private TextBox txtRoomNumber, txtFloorNumber, txtSearch;
        private Button btnAdd, btnUpdate, btnDelete, btnClear, btnBack;
        private int selectedRoomId = 0;

        public RoomsForm()
        {
            _db = new Database.DatabaseConnection();
            InitializeComponent();
            LoadRoomTypes();
            LoadRooms();
        }

        private void InitializeComponent()
        {
            this.Text = "Room Management";
            this.Size = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(900, 600);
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
                Text = "Room Management",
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
                Size = new Size(1040, 40)
            };

            var lblSearch = new Label { Text = "Search:", Location = new Point(0, 10), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtSearch = new TextBox { Location = new Point(55, 8), Size = new Size(150, 25), Font = new Font("Segoe UI", 10) };
            txtSearch.TextChanged += TxtSearch_TextChanged;

            var lblFilterType = new Label { Text = "Type:", Location = new Point(230, 10), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbRoomType = new ComboBox { Location = new Point(270, 8), Size = new Size(150, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRoomType.SelectedIndexChanged += CmbFilter_SelectedIndexChanged;

            var lblFilterStatus = new Label { Text = "Status:", Location = new Point(440, 10), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbStatus = new ComboBox { Location = new Point(490, 8), Size = new Size(120, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatus.Items.AddRange(new object[] { "All", "Available", "Occupied", "Maintenance", "Reserved" });
            cmbStatus.SelectedIndex = 0;
            cmbStatus.SelectedIndexChanged += CmbFilter_SelectedIndexChanged;

            filterPanel.Controls.AddRange(new Control[] { lblSearch, txtSearch, lblFilterType, cmbRoomType, lblFilterStatus, cmbStatus });

            // Data Grid
            dgvRooms = new DataGridView
            {
                Location = new Point(20, 120),
                Size = new Size(700, 520),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvRooms.SelectionChanged += DgvRooms_SelectionChanged;
            StyleDataGridView(dgvRooms);

            // Input Panel
            var inputPanel = new Panel
            {
                Location = new Point(740, 120),
                Size = new Size(320, 350),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblInputTitle = new Label
            {
                Text = "Room Details",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(20, 15),
                AutoSize = true
            };

            int yPos = 50;
            txtRoomNumber = CreateInputField("Room Number:", inputPanel, ref yPos);
            txtFloorNumber = CreateInputField("Floor Number:", inputPanel, ref yPos);

            var lblType = new Label { Text = "Room Type:", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Segoe UI", 9) };
            yPos += 20;
            var cmbTypeInput = new ComboBox { Location = new Point(20, yPos), Size = new Size(280, 25), DropDownStyle = ComboBoxStyle.DropDownList, Name = "cmbTypeInput" };
            yPos += 35;

            var lblStatusInput = new Label { Text = "Status:", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Segoe UI", 9) };
            yPos += 20;
            var cmbStatusInput = new ComboBox 
            { 
                Location = new Point(20, yPos), 
                Size = new Size(280, 25), 
                DropDownStyle = ComboBoxStyle.DropDownList, 
                Name = "cmbStatusInput",
                Items = { "Available", "Occupied", "Maintenance", "Reserved" }
            };
            cmbStatusInput.SelectedIndex = 0;
            yPos += 35;

            inputPanel.Controls.AddRange(new Control[] { lblInputTitle, lblType, cmbTypeInput, lblStatusInput, cmbStatusInput });

            // Buttons Panel
            var buttonsPanel = new Panel
            {
                Location = new Point(740, 480),
                Size = new Size(320, 110)
            };

            btnAdd = CreateButton("Add New", Color.FromArgb(46, 204, 113), 0);
            btnAdd.Click += BtnAdd_Click;

            btnUpdate = CreateButton("Update", Color.FromArgb(52, 152, 219), 80);
            btnUpdate.Click += BtnUpdate_Click;

            btnDelete = CreateButton("Delete", Color.FromArgb(231, 76, 60), 160);
            btnDelete.Click += BtnDelete_Click;

            btnClear = CreateButton("Clear", Color.FromArgb(149, 165, 166), 240);
            btnClear.Click += BtnClear_Click;

            buttonsPanel.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });

            // Back Button
            btnBack = new Button
            {
                Text = "Back to Dashboard",
                Location = new Point(880, 70),
                Size = new Size(180, 35),
                BackColor = Color.FromArgb(52, 73, 94),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Click += (s, e) => { this.Close(); };

            this.Controls.AddRange(new Control[] { headerPanel, filterPanel, dgvRooms, inputPanel, buttonsPanel, btnBack });
        }

        private TextBox CreateInputField(string label, Panel parent, ref int yPos)
        {
            var lbl = new Label { Text = label, Location = new Point(20, yPos), AutoSize = true, Font = new Font("Segoe UI", 9) };
            yPos += 20;
            var txt = new TextBox { Location = new Point(20, yPos), Size = new Size(280, 25), Font = new Font("Segoe UI", 10) };
            yPos += 35;
            parent.Controls.AddRange(new Control[] { lbl, txt });
            return txt;
        }

        private Button CreateButton(string text, Color backColor, int xPos)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(xPos, 10),
                Size = new Size(75, 35),
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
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

        private void LoadRoomTypes()
        {
            try
            {
                var dt = _db.ExecuteQuery("SELECT type_id, type_name FROM room_type ORDER BY type_name");
                
                var filterCombo = (ComboBox?)this.Controls.Find("cmbRoomType", true).FirstOrDefault();
                var inputCombo = (ComboBox?)this.Controls.Find("cmbTypeInput", true).FirstOrDefault();

                if (filterCombo != null)
                {
                    filterCombo.Items.Clear();
                    filterCombo.Items.Add("All Types");
                    foreach (DataRow row in dt.Rows)
                    {
                        filterCombo.Items.Add(row["type_name"].ToString());
                    }
                    filterCombo.SelectedIndex = 0;
                }

                if (inputCombo != null)
                {
                    inputCombo.DisplayMember = "type_name";
                    inputCombo.ValueMember = "type_id";
                    inputCombo.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading room types: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadRooms(string search = "", int typeId = 0, string status = "All")
        {
            try
            {
                string query = @"SELECT r.room_id, r.room_number AS 'Room', r.floor_number AS 'Floor', 
                                rt.type_name AS 'Type', rt.base_price AS 'Price', rt.max_occupancy AS 'Max Guests',
                                r.status AS 'Status'
                                FROM room r
                                JOIN room_type rt ON r.type_id = rt.type_id
                                WHERE 1=1";

                var parameters = new System.Collections.Generic.List<SqlParameter>();

                if (!string.IsNullOrEmpty(search))
                {
                    query += " AND (r.room_number LIKE @search OR rt.type_name LIKE @search)";
                    parameters.Add(new SqlParameter("@search", $"%{search}%"));
                }

                if (typeId > 0)
                {
                    query += " AND r.type_id = @typeId";
                    parameters.Add(new SqlParameter("@typeId", typeId));
                }

                if (status != "All")
                {
                    query += " AND r.status = @status";
                    parameters.Add(new SqlParameter("@status", status));
                }

                query += " ORDER BY r.floor_number, r.room_number";

                var dt = _db.ExecuteQuery(query, parameters.ToArray());
                dgvRooms.DataSource = dt;

                if (dgvRooms.Columns["room_id"] != null)
                    dgvRooms.Columns["room_id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading rooms: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void CmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            var filterCombo = (ComboBox?)this.Controls.Find("cmbRoomType", true).FirstOrDefault();
            int typeId = 0;
            if (filterCombo != null && filterCombo.SelectedIndex > 0)
            {
                var dt = _db.ExecuteQuery("SELECT type_id FROM room_type WHERE type_name = @name",
                    new SqlParameter("@name", filterCombo.SelectedItem.ToString()));
                if (dt.Rows.Count > 0)
                    typeId = Convert.ToInt32(dt.Rows[0]["type_id"]);
            }

            LoadRooms(txtSearch.Text, typeId, cmbStatus.SelectedItem?.ToString() ?? "All");
        }

        private void DgvRooms_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvRooms.SelectedRows.Count > 0)
            {
                var row = dgvRooms.SelectedRows[0];
                selectedRoomId = Convert.ToInt32(row.Cells["room_id"].Value);
                txtRoomNumber.Text = row.Cells["Room"].Value?.ToString() ?? "";
                txtFloorNumber.Text = row.Cells["Floor"].Value?.ToString() ?? "";

                var inputCombo = (ComboBox?)this.Controls.Find("cmbTypeInput", true).FirstOrDefault();
                if (inputCombo != null)
                {
                    string typeName = row.Cells["Type"].Value?.ToString() ?? "";
                    for (int i = 0; i < inputCombo.Items.Count; i++)
                    {
                        var drv = (DataRowView)inputCombo.Items[i];
                        if (drv["type_name"].ToString() == typeName)
                        {
                            inputCombo.SelectedIndex = i;
                            break;
                        }
                    }
                }

                var statusCombo = (ComboBox?)this.Controls.Find("cmbStatusInput", true).FirstOrDefault();
                if (statusCombo != null)
                {
                    string status = row.Cells["Status"].Value?.ToString() ?? "Available";
                    statusCombo.SelectedItem = status;
                }
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                var inputCombo = (ComboBox?)this.Controls.Find("cmbTypeInput", true).FirstOrDefault();
                var statusCombo = (ComboBox?)this.Controls.Find("cmbStatusInput", true).FirstOrDefault();

                string query = @"INSERT INTO room (room_number, floor_number, status, type_id)
                                VALUES (@room, @floor, @status, @typeId)";

                int result = _db.ExecuteNonQuery(query,
                    new SqlParameter("@room", txtRoomNumber.Text),
                    new SqlParameter("@floor", txtFloorNumber.Text),
                    new SqlParameter("@status", statusCombo?.SelectedItem?.ToString() ?? "Available"),
                    new SqlParameter("@typeId", ((DataRowView?)inputCombo?.SelectedItem)?["type_id"]));

                if (result > 0)
                {
                    MessageBox.Show("Room added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadRooms();
                    ClearInputs();
                }
            }
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("A room with this room number already exists.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding room: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedRoomId == 0)
            {
                MessageBox.Show("Please select a room to update.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput()) return;

            try
            {
                var inputCombo = (ComboBox?)this.Controls.Find("cmbTypeInput", true).FirstOrDefault();
                var statusCombo = (ComboBox?)this.Controls.Find("cmbStatusInput", true).FirstOrDefault();

                string query = @"UPDATE room SET room_number = @room, floor_number = @floor, 
                                status = @status, type_id = @typeId WHERE room_id = @id";

                int result = _db.ExecuteNonQuery(query,
                    new SqlParameter("@room", txtRoomNumber.Text),
                    new SqlParameter("@floor", txtFloorNumber.Text),
                    new SqlParameter("@status", statusCombo?.SelectedItem?.ToString() ?? "Available"),
                    new SqlParameter("@typeId", ((DataRowView?)inputCombo?.SelectedItem)?["type_id"]),
                    new SqlParameter("@id", selectedRoomId));

                if (result > 0)
                {
                    MessageBox.Show("Room updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadRooms();
                }
            }
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("A room with this room number already exists.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating room: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedRoomId == 0)
            {
                MessageBox.Show("Please select a room to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Are you sure you want to delete this room?", 
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    int result = _db.ExecuteNonQuery("DELETE FROM room WHERE room_id = @id",
                        new SqlParameter("@id", selectedRoomId));

                    if (result > 0)
                    {
                        MessageBox.Show("Room deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadRooms();
                        ClearInputs();
                    }
                }
                catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 547)
                {
                    MessageBox.Show("Cannot delete this room because it has existing reservations.", 
                        "Delete Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting room: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void ClearInputs()
        {
            selectedRoomId = 0;
            txtRoomNumber.Clear();
            txtFloorNumber.Clear();
            var inputCombo = (ComboBox?)this.Controls.Find("cmbTypeInput", true).FirstOrDefault();
            if (inputCombo != null && inputCombo.Items.Count > 0) inputCombo.SelectedIndex = 0;
            var statusCombo = (ComboBox?)this.Controls.Find("cmbStatusInput", true).FirstOrDefault();
            if (statusCombo != null) statusCombo.SelectedIndex = 0;
            dgvRooms.ClearSelection();
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtRoomNumber.Text))
            {
                MessageBox.Show("Room number is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRoomNumber.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtFloorNumber.Text) || !int.TryParse(txtFloorNumber.Text, out _))
            {
                MessageBox.Show("Valid floor number is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFloorNumber.Focus();
                return false;
            }
            return true;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _db.Dispose();
            base.OnFormClosed(e);
        }
    }
}
