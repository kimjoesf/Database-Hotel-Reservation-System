using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace HotelReservationSystem.Forms
{
    /// <summary>
    /// Form for managing employees - CRUD operations
    /// </summary>
    public partial class EmployeesForm : Form
    {
        private readonly Database.DatabaseConnection _db;
        private DataGridView dgvEmployees;
        private TextBox txtFirstName, txtLastName, txtEmail, txtPhone, txtSalary, txtSearch;
        private DateTimePicker dtpHireDate;
        private ComboBox cmbPosition, cmbStatus;
        private Button btnAdd, btnUpdate, btnDelete, btnClear, btnBack;
        private int selectedEmployeeId = 0;

        public EmployeesForm()
        {
            _db = new Database.DatabaseConnection();
            InitializeComponent();
            LoadEmployees();
        }

        private void InitializeComponent()
        {
            this.Text = "Employee Management";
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
                Text = "Employee Management",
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

            var lblSearch = new Label { Text = "Search:", Location = new Point(0, 10), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtSearch = new TextBox { Location = new Point(55, 8), Size = new Size(250, 25), Font = new Font("Segoe UI", 10) };
            txtSearch.TextChanged += TxtSearch_TextChanged;

            searchPanel.Controls.AddRange(new Control[] { lblSearch, txtSearch });

            // Data Grid
            dgvEmployees = new DataGridView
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
            dgvEmployees.SelectionChanged += DgvEmployees_SelectionChanged;
            StyleDataGridView(dgvEmployees);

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
                Text = "Employee Details",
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

            var lblHireDate = new Label { Text = "Hire Date:", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Segoe UI", 9) };
            yPos += 20;
            dtpHireDate = new DateTimePicker { Location = new Point(20, yPos), Size = new Size(280, 25), Format = DateTimePickerFormat.Short, MaxDate = DateTime.Now };
            yPos += 35;

            var lblPosition = new Label { Text = "Position:", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Segoe UI", 9) };
            yPos += 20;
            cmbPosition = new ComboBox { Location = new Point(20, yPos), Size = new Size(280, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbPosition.Items.AddRange(new object[] { "Hotel Manager", "Front Desk Manager", "Receptionist", "Head Housekeeper", "Housekeeper", "Chef", "Restaurant Server", "Maintenance Supervisor", "Reservations Agent", "Night Auditor", "Concierge" });
            cmbPosition.SelectedIndex = 0;
            yPos += 35;

            txtSalary = CreateInputField("Salary ($):", inputPanel, ref yPos);

            var lblStatus = new Label { Text = "Status:", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Segoe UI", 9) };
            yPos += 20;
            cmbStatus = new ComboBox { Location = new Point(20, yPos), Size = new Size(280, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatus.Items.AddRange(new object[] { "Active", "Inactive", "On Leave" });
            cmbStatus.SelectedIndex = 0;

            inputPanel.Controls.AddRange(new Control[] { lblInputTitle, lblHireDate, dtpHireDate, lblPosition, cmbPosition, lblStatus, cmbStatus });

            // Buttons Panel
            var buttonsPanel = new Panel
            {
                Location = new Point(740, 530),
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

            this.Controls.AddRange(new Control[] { headerPanel, searchPanel, dgvEmployees, inputPanel, buttonsPanel, btnBack });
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

        private void LoadEmployees(string search = "")
        {
            try
            {
                string query = @"SELECT employee_id, first_name AS 'First Name', last_name AS 'Last Name', 
                                email AS 'Email', phone AS 'Phone', hire_date AS 'Hire Date',
                                position AS 'Position', salary AS 'Salary', status AS 'Status'
                                FROM employee";

                if (!string.IsNullOrEmpty(search))
                {
                    query += " WHERE first_name LIKE @search OR last_name LIKE @search OR email LIKE @search OR position LIKE @search";
                    var dt = _db.ExecuteQuery(query, new SqlParameter("@search", $"%{search}%"));
                    dgvEmployees.DataSource = dt;
                }
                else
                {
                    var dt = _db.ExecuteQuery(query);
                    dgvEmployees.DataSource = dt;
                }

                if (dgvEmployees.Columns["employee_id"] != null)
                    dgvEmployees.Columns["employee_id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading employees: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadEmployees(txtSearch.Text);
        }

        private void DgvEmployees_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvEmployees.SelectedRows.Count > 0)
            {
                var row = dgvEmployees.SelectedRows[0];
                selectedEmployeeId = Convert.ToInt32(row.Cells["employee_id"].Value);
                txtFirstName.Text = row.Cells["First Name"].Value?.ToString() ?? "";
                txtLastName.Text = row.Cells["Last Name"].Value?.ToString() ?? "";
                txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
                txtPhone.Text = row.Cells["Phone"].Value?.ToString() ?? "";
                
                if (row.Cells["Hire Date"].Value != DBNull.Value)
                    dtpHireDate.Value = Convert.ToDateTime(row.Cells["Hire Date"].Value);
                
                cmbPosition.SelectedItem = row.Cells["Position"].Value?.ToString() ?? "";
                txtSalary.Text = row.Cells["Salary"].Value?.ToString() ?? "";
                cmbStatus.SelectedItem = row.Cells["Status"].Value?.ToString() ?? "Active";
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                string query = @"INSERT INTO employee (first_name, last_name, email, phone, hire_date, position, salary, status)
                                VALUES (@first, @last, @email, @phone, @hire, @pos, @sal, @status)";

                int result = _db.ExecuteNonQuery(query,
                    new SqlParameter("@first", txtFirstName.Text),
                    new SqlParameter("@last", txtLastName.Text),
                    new SqlParameter("@email", txtEmail.Text),
                    new SqlParameter("@phone", txtPhone.Text),
                    new SqlParameter("@hire", dtpHireDate.Value),
                    new SqlParameter("@pos", cmbPosition.SelectedItem?.ToString()),
                    new SqlParameter("@sal", string.IsNullOrEmpty(txtSalary.Text) ? DBNull.Value : Convert.ToDecimal(txtSalary.Text)),
                    new SqlParameter("@status", cmbStatus.SelectedItem?.ToString() ?? "Active"));

                if (result > 0)
                {
                    MessageBox.Show("Employee added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadEmployees();
                    ClearInputs();
                }
            }
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("An employee with this email already exists.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding employee: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedEmployeeId == 0)
            {
                MessageBox.Show("Please select an employee to update.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput()) return;

            try
            {
                string query = @"UPDATE employee SET first_name = @first, last_name = @last, 
                                email = @email, phone = @phone, hire_date = @hire,
                                position = @pos, salary = @sal, status = @status
                                WHERE employee_id = @id";

                int result = _db.ExecuteNonQuery(query,
                    new SqlParameter("@first", txtFirstName.Text),
                    new SqlParameter("@last", txtLastName.Text),
                    new SqlParameter("@email", txtEmail.Text),
                    new SqlParameter("@phone", txtPhone.Text),
                    new SqlParameter("@hire", dtpHireDate.Value),
                    new SqlParameter("@pos", cmbPosition.SelectedItem?.ToString()),
                    new SqlParameter("@sal", string.IsNullOrEmpty(txtSalary.Text) ? DBNull.Value : Convert.ToDecimal(txtSalary.Text)),
                    new SqlParameter("@status", cmbStatus.SelectedItem?.ToString() ?? "Active"),
                    new SqlParameter("@id", selectedEmployeeId));

                if (result > 0)
                {
                    MessageBox.Show("Employee updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadEmployees();
                }
            }
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("An employee with this email already exists.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating employee: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedEmployeeId == 0)
            {
                MessageBox.Show("Please select an employee to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Are you sure you want to delete this employee?", 
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    int result = _db.ExecuteNonQuery("DELETE FROM employee WHERE employee_id = @id",
                        new SqlParameter("@id", selectedEmployeeId));

                    if (result > 0)
                    {
                        MessageBox.Show("Employee deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadEmployees();
                        ClearInputs();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting employee: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void ClearInputs()
        {
            selectedEmployeeId = 0;
            txtFirstName.Clear();
            txtLastName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            txtSalary.Clear();
            dtpHireDate.Value = DateTime.Now;
            cmbPosition.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
            dgvEmployees.ClearSelection();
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
