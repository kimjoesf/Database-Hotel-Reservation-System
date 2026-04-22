using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace HotelReservationSystem.Forms
{
    /// <summary>
    /// Form for managing customers - CRUD operations
    /// </summary>
    public partial class CustomersForm : Form
    {
        private readonly Database.DatabaseConnection _db;
        private DataGridView dgvCustomers;
        private TextBox txtFirstName, txtLastName, txtEmail, txtPhone, txtAddress;
        private DateTimePicker dtpDOB;
        private Button btnAdd, btnUpdate, btnDelete, btnClear, btnBack;
        private TextBox txtSearch;
        private int selectedCustomerId = 0;

        public CustomersForm()
        {
            _db = new Database.DatabaseConnection();
            InitializeComponent();
            LoadCustomers();
        }

        private void InitializeComponent()
        {
            this.Text = "Customer Management";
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
                Text = "Customer Management",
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
                Size = new Size(1040, 40)
            };

            var lblSearch = new Label
            {
                Text = "Search:",
                Location = new Point(0, 10),
                Size = new Size(50, 20),
                Font = new Font("Segoe UI", 10)
            };

            txtSearch = new TextBox
            {
                Location = new Point(55, 8),
                Size = new Size(300, 25),
                Font = new Font("Segoe UI", 10)
            };
            txtSearch.TextChanged += TxtSearch_TextChanged;

            searchPanel.Controls.AddRange(new Control[] { lblSearch, txtSearch });

            // Data Grid
            dgvCustomers = new DataGridView
            {
                Location = new Point(20, 120),
                Size = new Size(700, 520),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvCustomers.SelectionChanged += DgvCustomers_SelectionChanged;
            StyleDataGridView(dgvCustomers);

            // Input Panel
            var inputPanel = new Panel
            {
                Location = new Point(740, 120),
                Size = new Size(320, 400),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblInputTitle = new Label
            {
                Text = "Customer Details",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(20, 15),
                AutoSize = true
            };

            int yPos = 50;
            txtFirstName = CreateInputField("First Name:", inputPanel, ref yPos);
            txtLastName = CreateInputField("Last Name:", inputPanel, ref yPos);
            txtEmail = CreateInputField("Email:", inputPanel, ref yPos);
            txtPhone = CreateInputField("Phone:", inputPanel, ref yPos);
            txtAddress = CreateInputField("Address:", inputPanel, ref yPos, true);

            var lblDOB = new Label
            {
                Text = "Date of Birth:",
                Location = new Point(20, yPos),
                AutoSize = true,
                Font = new Font("Segoe UI", 9)
            };
            yPos += 20;

            dtpDOB = new DateTimePicker
            {
                Location = new Point(20, yPos),
                Size = new Size(280, 25),
                Font = new Font("Segoe UI", 10),
                Format = DateTimePickerFormat.Short,
                MaxDate = DateTime.Now.AddYears(-18),
                Value = DateTime.Now.AddYears(-25)
            };
            yPos += 35;

            inputPanel.Controls.AddRange(new Control[] { lblInputTitle, lblDOB, dtpDOB });

            // Buttons Panel
            var buttonsPanel = new Panel
            {
                Location = new Point(740, 530),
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

            this.Controls.AddRange(new Control[] { headerPanel, searchPanel, dgvCustomers, inputPanel, buttonsPanel, btnBack });
        }

        private TextBox CreateInputField(string label, Panel parent, ref int yPos, bool multiline = false)
        {
            var lbl = new Label
            {
                Text = label,
                Location = new Point(20, yPos),
                AutoSize = true,
                Font = new Font("Segoe UI", 9)
            };
            yPos += 20;

            var txt = new TextBox
            {
                Location = new Point(20, yPos),
                Size = new Size(280, multiline ? 60 : 25),
                Font = new Font("Segoe UI", 10),
                Multiline = multiline
            };
            yPos += multiline ? 70 : 35;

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

        private void LoadCustomers(string search = "")
        {
            try
            {
                string query = @"SELECT customer_id, first_name AS 'First Name', last_name AS 'Last Name', 
                                email AS 'Email', phone AS 'Phone', address AS 'Address', 
                                date_of_birth AS 'Date of Birth'
                                FROM customer";
                
                if (!string.IsNullOrEmpty(search))
                {
                    query += " WHERE first_name LIKE @search OR last_name LIKE @search OR email LIKE @search OR phone LIKE @search";
                    var dt = _db.ExecuteQuery(query, new SqlParameter("@search", $"%{search}%"));
                    dgvCustomers.DataSource = dt;
                }
                else
                {
                    var dt = _db.ExecuteQuery(query);
                    dgvCustomers.DataSource = dt;
                }

                if (dgvCustomers.Columns["customer_id"] != null)
                    dgvCustomers.Columns["customer_id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading customers: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadCustomers(txtSearch.Text);
        }

        private void DgvCustomers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCustomers.SelectedRows.Count > 0)
            {
                var row = dgvCustomers.SelectedRows[0];
                selectedCustomerId = Convert.ToInt32(row.Cells["customer_id"].Value);
                txtFirstName.Text = row.Cells["First Name"].Value?.ToString() ?? "";
                txtLastName.Text = row.Cells["Last Name"].Value?.ToString() ?? "";
                txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
                txtPhone.Text = row.Cells["Phone"].Value?.ToString() ?? "";
                txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? "";
                
                if (row.Cells["Date of Birth"].Value != DBNull.Value && row.Cells["Date of Birth"].Value != null)
                {
                    dtpDOB.Value = Convert.ToDateTime(row.Cells["Date of Birth"].Value);
                }
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                string query = @"INSERT INTO customer (first_name, last_name, email, phone, address, date_of_birth)
                                VALUES (@first, @last, @email, @phone, @address, @dob)";

                int result = _db.ExecuteNonQuery(query,
                    new SqlParameter("@first", txtFirstName.Text),
                    new SqlParameter("@last", txtLastName.Text),
                    new SqlParameter("@email", txtEmail.Text),
                    new SqlParameter("@phone", txtPhone.Text),
                    new SqlParameter("@address", txtAddress.Text),
                    new SqlParameter("@dob", dtpDOB.Value));

                if (result > 0)
                {
                    MessageBox.Show("Customer added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadCustomers();
                    ClearInputs();
                }
            }
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("A customer with this email already exists.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding customer: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedCustomerId == 0)
            {
                MessageBox.Show("Please select a customer to update.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput()) return;

            try
            {
                string query = @"UPDATE customer SET first_name = @first, last_name = @last, 
                                email = @email, phone = @phone, address = @address, date_of_birth = @dob
                                WHERE customer_id = @id";

                int result = _db.ExecuteNonQuery(query,
                    new SqlParameter("@first", txtFirstName.Text),
                    new SqlParameter("@last", txtLastName.Text),
                    new SqlParameter("@email", txtEmail.Text),
                    new SqlParameter("@phone", txtPhone.Text),
                    new SqlParameter("@address", txtAddress.Text),
                    new SqlParameter("@dob", dtpDOB.Value),
                    new SqlParameter("@id", selectedCustomerId));

                if (result > 0)
                {
                    MessageBox.Show("Customer updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadCustomers();
                }
            }
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("A customer with this email already exists.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating customer: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedCustomerId == 0)
            {
                MessageBox.Show("Please select a customer to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Are you sure you want to delete this customer?\nThis action cannot be undone.", 
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    int result = _db.ExecuteNonQuery("DELETE FROM customer WHERE customer_id = @id",
                        new SqlParameter("@id", selectedCustomerId));

                    if (result > 0)
                    {
                        MessageBox.Show("Customer deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadCustomers();
                        ClearInputs();
                    }
                }
                catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 547)
                {
                    MessageBox.Show("Cannot delete this customer because they have existing reservations.", 
                        "Delete Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting customer: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void ClearInputs()
        {
            selectedCustomerId = 0;
            txtFirstName.Clear();
            txtLastName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            txtAddress.Clear();
            dtpDOB.Value = DateTime.Now.AddYears(-25);
            dgvCustomers.ClearSelection();
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("First name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFirstName.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Last name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLastName.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtEmail.Text) || !txtEmail.Text.Contains("@"))
            {
                MessageBox.Show("Valid email is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Phone number is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus();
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
