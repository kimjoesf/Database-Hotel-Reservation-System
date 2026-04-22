using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace HotelReservationSystem.Forms
{
    /// <summary>
    /// Form for managing hotel services - CRUD operations
    /// </summary>
    public partial class ServicesForm : Form
    {
        private readonly Database.DatabaseConnection _db;
        private DataGridView dgvServices;
        private TextBox txtServiceName, txtPrice, txtDescription, txtSearch;
        private Button btnAdd, btnUpdate, btnDelete, btnClear, btnBack;
        private int selectedServiceId = 0;

        public ServicesForm()
        {
            _db = new Database.DatabaseConnection();
            InitializeComponent();
            LoadServices();
        }

        private void InitializeComponent()
        {
            this.Text = "Service Management";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(800, 500);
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
                Text = "Service Management",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 15)
            };

            headerPanel.Controls.Add(lblTitle);

            // Search Panel
            var searchPanel = new Panel
            {
                Location = new Point(20, 70),
                Size = new Size(840, 40)
            };

            var lblSearch = new Label { Text = "Search:", Location = new Point(0, 10), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtSearch = new TextBox { Location = new Point(55, 8), Size = new Size(250, 25), Font = new Font("Segoe UI", 10) };
            txtSearch.TextChanged += TxtSearch_TextChanged;

            searchPanel.Controls.AddRange(new Control[] { lblSearch, txtSearch });

            // Data Grid
            dgvServices = new DataGridView
            {
                Location = new Point(20, 120),
                Size = new Size(500, 420),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvServices.SelectionChanged += DgvServices_SelectionChanged;
            StyleDataGridView(dgvServices);

            // Input Panel
            var inputPanel = new Panel
            {
                Location = new Point(540, 120),
                Size = new Size(320, 300),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblInputTitle = new Label
            {
                Text = "Service Details",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(20, 15),
                AutoSize = true
            };

            int yPos = 50;
            txtServiceName = CreateInputField("Service Name:", inputPanel, ref yPos);
            txtPrice = CreateInputField("Price ($):", inputPanel, ref yPos);
            txtDescription = CreateInputField("Description:", inputPanel, ref yPos, true);

            inputPanel.Controls.Add(lblInputTitle);

            // Buttons Panel
            var buttonsPanel = new Panel
            {
                Location = new Point(540, 430),
                Size = new Size(320, 110)
            };

            btnAdd = new Button { Text = "Add New", Location = new Point(10, 10), Size = new Size(75, 35), BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9), Cursor = Cursors.Hand };
            btnAdd.Click += BtnAdd_Click;

            btnUpdate = new Button { Text = "Update", Location = new Point(95, 10), Size = new Size(75, 35), BackColor = Color.FromArgb(52, 152, 219), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9), Cursor = Cursors.Hand };
            btnUpdate.Click += BtnUpdate_Click;

            btnDelete = new Button { Text = "Delete", Location = new Point(180, 10), Size = new Size(75, 35), BackColor = Color.FromArgb(231, 76, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9), Cursor = Cursors.Hand };
            btnDelete.Click += BtnDelete_Click;

            btnClear = new Button { Text = "Clear", Location = new Point(10, 55), Size = new Size(75, 35), BackColor = Color.FromArgb(149, 165, 166), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9), Cursor = Cursors.Hand };
            btnClear.Click += BtnClear_Click;

            buttonsPanel.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });

            // Back Button
            btnBack = new Button
            {
                Text = "Back to Dashboard",
                Location = new Point(680, 70),
                Size = new Size(180, 35),
                BackColor = Color.FromArgb(52, 73, 94),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Click += (s, e) => { this.Close(); };

            this.Controls.AddRange(new Control[] { headerPanel, searchPanel, dgvServices, inputPanel, buttonsPanel, btnBack });
        }

        private TextBox CreateInputField(string label, Panel parent, ref int yPos, bool multiline = false)
        {
            var lbl = new Label { Text = label, Location = new Point(20, yPos), AutoSize = true, Font = new Font("Segoe UI", 9) };
            yPos += 20;
            var txt = new TextBox { Location = new Point(20, yPos), Size = new Size(280, multiline ? 80 : 25), Font = new Font("Segoe UI", 10), Multiline = multiline };
            yPos += multiline ? 90 : 35;
            parent.Controls.AddRange(new Control[] { lbl, txt });
            return txt;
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

        private void LoadServices(string search = "")
        {
            try
            {
                string query = @"SELECT service_id, service_name AS 'Service Name', 
                                price AS 'Price', description AS 'Description'
                                FROM service";

                if (!string.IsNullOrEmpty(search))
                {
                    query += " WHERE service_name LIKE @search OR description LIKE @search";
                    var dt = _db.ExecuteQuery(query, new SqlParameter("@search", $"%{search}%"));
                    dgvServices.DataSource = dt;
                }
                else
                {
                    var dt = _db.ExecuteQuery(query);
                    dgvServices.DataSource = dt;
                }

                if (dgvServices.Columns["service_id"] != null)
                    dgvServices.Columns["service_id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading services: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadServices(txtSearch.Text);
        }

        private void DgvServices_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvServices.SelectedRows.Count > 0)
            {
                var row = dgvServices.SelectedRows[0];
                selectedServiceId = Convert.ToInt32(row.Cells["service_id"].Value);
                txtServiceName.Text = row.Cells["Service Name"].Value?.ToString() ?? "";
                txtPrice.Text = row.Cells["Price"].Value?.ToString() ?? "";
                txtDescription.Text = row.Cells["Description"].Value?.ToString() ?? "";
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                string query = @"INSERT INTO service (service_name, price, description)
                                VALUES (@name, @price, @desc)";

                int result = _db.ExecuteNonQuery(query,
                    new SqlParameter("@name", txtServiceName.Text),
                    new SqlParameter("@price", Convert.ToDecimal(txtPrice.Text)),
                    new SqlParameter("@desc", txtDescription.Text));

                if (result > 0)
                {
                    MessageBox.Show("Service added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadServices();
                    ClearInputs();
                }
            }
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("A service with this name already exists.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding service: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedServiceId == 0)
            {
                MessageBox.Show("Please select a service to update.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput()) return;

            try
            {
                string query = @"UPDATE service SET service_name = @name, price = @price, 
                                description = @desc WHERE service_id = @id";

                int result = _db.ExecuteNonQuery(query,
                    new SqlParameter("@name", txtServiceName.Text),
                    new SqlParameter("@price", Convert.ToDecimal(txtPrice.Text)),
                    new SqlParameter("@desc", txtDescription.Text),
                    new SqlParameter("@id", selectedServiceId));

                if (result > 0)
                {
                    MessageBox.Show("Service updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadServices();
                }
            }
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("A service with this name already exists.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating service: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedServiceId == 0)
            {
                MessageBox.Show("Please select a service to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Are you sure you want to delete this service?", 
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    int result = _db.ExecuteNonQuery("DELETE FROM service WHERE service_id = @id",
                        new SqlParameter("@id", selectedServiceId));

                    if (result > 0)
                    {
                        MessageBox.Show("Service deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadServices();
                        ClearInputs();
                    }
                }
                catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 547)
                {
                    MessageBox.Show("Cannot delete this service because it's linked to existing reservations.", 
                        "Delete Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting service: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void ClearInputs()
        {
            selectedServiceId = 0;
            txtServiceName.Clear();
            txtPrice.Clear();
            txtDescription.Clear();
            dgvServices.ClearSelection();
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtServiceName.Text))
            {
                MessageBox.Show("Service name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtServiceName.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtPrice.Text) || !decimal.TryParse(txtPrice.Text, out _) || Convert.ToDecimal(txtPrice.Text) <= 0)
            {
                MessageBox.Show("Valid price greater than 0 is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrice.Focus();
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
