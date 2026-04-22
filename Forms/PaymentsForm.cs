using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace HotelReservationSystem.Forms
{
    /// <summary>
    /// Form for managing payments - view and process payments
    /// </summary>
    public partial class PaymentsForm : Form
    {
        private readonly Database.DatabaseConnection _db;
        private DataGridView dgvPayments;
        private ComboBox cmbPaymentMethod, cmbStatusFilter;
        private TextBox txtAmount, txtTransactionId, txtNotes, txtSearch;
        private Button btnProcess, btnRefund, btnClear, btnBack;
        private int selectedPaymentId = 0, selectedReservationId = 0;

        public PaymentsForm()
        {
            _db = new Database.DatabaseConnection();
            InitializeComponent();
            LoadPayments();
        }

        private void InitializeComponent()
        {
            this.Text = "Payment Management";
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
                Text = "Payment Management",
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

            var lblStatus = new Label { Text = "Status:", Location = new Point(230, 10), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbStatusFilter = new ComboBox { Location = new Point(280, 8), Size = new Size(120, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatusFilter.Items.AddRange(new object[] { "All", "Pending", "Completed", "Failed", "Refunded" });
            cmbStatusFilter.SelectedIndex = 0;
            cmbStatusFilter.SelectedIndexChanged += CmbStatusFilter_SelectedIndexChanged;

            filterPanel.Controls.AddRange(new Control[] { lblSearch, txtSearch, lblStatus, cmbStatusFilter });

            // Data Grid
            dgvPayments = new DataGridView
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
            dgvPayments.SelectionChanged += DgvPayments_SelectionChanged;
            StyleDataGridView(dgvPayments);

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
                Text = "Process Payment",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(20, 15),
                AutoSize = true
            };

            int yPos = 50;
            txtAmount = CreateInputField("Amount ($):", inputPanel, ref yPos);
            txtAmount.ReadOnly = true;
            txtAmount.BackColor = Color.FromArgb(245, 245, 245);

            var lblMethod = new Label { Text = "Payment Method:", Location = new Point(20, yPos), AutoSize = true, Font = new Font("Segoe UI", 9) };
            yPos += 20;
            cmbPaymentMethod = new ComboBox { Location = new Point(20, yPos), Size = new Size(280, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbPaymentMethod.Items.AddRange(new object[] { "Credit Card", "Debit Card", "Cash", "Bank Transfer", "Online Payment" });
            cmbPaymentMethod.SelectedIndex = 0;
            yPos += 35;

            txtTransactionId = CreateInputField("Transaction ID:", inputPanel, ref yPos);
            txtNotes = CreateInputField("Notes:", inputPanel, ref yPos, true);

            inputPanel.Controls.AddRange(new Control[] { lblInputTitle, lblMethod, cmbPaymentMethod });

            // Buttons Panel
            var buttonsPanel = new Panel
            {
                Location = new Point(740, 480),
                Size = new Size(320, 110)
            };

            btnProcess = new Button { Text = "Process Payment", Location = new Point(10, 10), Size = new Size(145, 35), BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10), Cursor = Cursors.Hand };
            btnProcess.Click += BtnProcess_Click;

            btnRefund = new Button { Text = "Refund", Location = new Point(165, 10), Size = new Size(145, 35), BackColor = Color.FromArgb(231, 76, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10), Cursor = Cursors.Hand };
            btnRefund.Click += BtnRefund_Click;

            btnClear = new Button { Text = "Clear", Location = new Point(10, 55), Size = new Size(100, 35), BackColor = Color.FromArgb(149, 165, 166), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10), Cursor = Cursors.Hand };
            btnClear.Click += BtnClear_Click;

            buttonsPanel.Controls.AddRange(new Control[] { btnProcess, btnRefund, btnClear });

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

            this.Controls.AddRange(new Control[] { headerPanel, filterPanel, dgvPayments, inputPanel, buttonsPanel, btnBack });
        }

        private TextBox CreateInputField(string label, Panel parent, ref int yPos, bool multiline = false)
        {
            var lbl = new Label { Text = label, Location = new Point(20, yPos), AutoSize = true, Font = new Font("Segoe UI", 9) };
            yPos += 20;
            var txt = new TextBox { Location = new Point(20, yPos), Size = new Size(280, multiline ? 60 : 25), Font = new Font("Segoe UI", 10), Multiline = multiline };
            yPos += multiline ? 70 : 35;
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

        private void LoadPayments(string search = "", string status = "All")
        {
            try
            {
                string query = @"SELECT p.payment_id, p.reservation_id, 
                                CONCAT(c.first_name, ' ', c.last_name) AS 'Guest',
                                r.room_number AS 'Room',
                                p.amount AS 'Amount',
                                p.payment_date AS 'Date',
                                p.payment_method AS 'Method',
                                p.status AS 'Status',
                                p.transaction_id AS 'Transaction ID'
                                FROM payment p
                                JOIN reservation res ON p.reservation_id = res.reservation_id
                                JOIN customer c ON res.customer_id = c.customer_id
                                LEFT JOIN reservation_room rr ON res.reservation_id = rr.reservation_id
                                LEFT JOIN room r ON rr.room_id = r.room_id
                                WHERE 1=1";

                var parameters = new System.Collections.Generic.List<SqlParameter>();

                if (!string.IsNullOrEmpty(search))
                {
                    query += " AND (c.first_name LIKE @search OR c.last_name LIKE @search OR r.room_number LIKE @search OR p.transaction_id LIKE @search)";
                    parameters.Add(new SqlParameter("@search", $"%{search}%"));
                }

                if (status != "All")
                {
                    query += " AND p.status = @status";
                    parameters.Add(new SqlParameter("@status", status));
                }

                query += " ORDER BY p.payment_date DESC";

                var dt = _db.ExecuteQuery(query, parameters.ToArray());
                dgvPayments.DataSource = dt;

                if (dgvPayments.Columns["payment_id"] != null)
                    dgvPayments.Columns["payment_id"].Visible = false;
                if (dgvPayments.Columns["reservation_id"] != null)
                    dgvPayments.Columns["reservation_id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading payments: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadPayments(txtSearch.Text, cmbStatusFilter.SelectedItem?.ToString() ?? "All");
        }

        private void CmbStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadPayments(txtSearch.Text, cmbStatusFilter.SelectedItem?.ToString() ?? "All");
        }

        private void DgvPayments_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPayments.SelectedRows.Count > 0)
            {
                var row = dgvPayments.SelectedRows[0];
                selectedPaymentId = Convert.ToInt32(row.Cells["payment_id"].Value);
                selectedReservationId = Convert.ToInt32(row.Cells["reservation_id"].Value);
                txtAmount.Text = row.Cells["Amount"].Value?.ToString() ?? "";
                txtTransactionId.Text = row.Cells["Transaction ID"].Value?.ToString() ?? "";
            }
        }

        private void BtnProcess_Click(object sender, EventArgs e)
        {
            if (selectedReservationId == 0)
            {
                MessageBox.Show("Please select a reservation to process payment.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTransactionId.Text))
            {
                MessageBox.Show("Please enter a transaction ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                decimal amount = Convert.ToDecimal(txtAmount.Text);

                var pPaymentId = new SqlParameter("@p_payment_id", SqlDbType.Int);
                pPaymentId.Direction = ParameterDirection.Output;

                _db.ExecuteStoredProcedureNonQuery("sp_process_payment",
                    new SqlParameter("@p_reservation_id", selectedReservationId),
                    new SqlParameter("@p_amount", amount),
                    new SqlParameter("@p_payment_method", cmbPaymentMethod.SelectedItem?.ToString() ?? "Credit Card"),
                    new SqlParameter("@p_transaction_id", txtTransactionId.Text),
                    pPaymentId);

                MessageBox.Show($"Payment processed successfully!\nPayment ID: {pPaymentId.Value}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPayments();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error processing payment: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefund_Click(object sender, EventArgs e)
        {
            if (selectedPaymentId == 0)
            {
                MessageBox.Show("Please select a payment to refund.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Are you sure you want to refund this payment?", 
                "Confirm Refund", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    _db.ExecuteNonQuery("UPDATE payment SET status = 'Refunded' WHERE payment_id = @id",
                        new SqlParameter("@id", selectedPaymentId));

                    MessageBox.Show("Payment refunded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPayments();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error refunding payment: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void ClearInputs()
        {
            selectedPaymentId = 0;
            selectedReservationId = 0;
            txtAmount.Clear();
            txtTransactionId.Clear();
            txtNotes.Clear();
            cmbPaymentMethod.SelectedIndex = 0;
            dgvPayments.ClearSelection();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _db.Dispose();
            base.OnFormClosed(e);
        }
    }
}
