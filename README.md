# Hotel Reservation System
---

## Table of Contents

1. [Introduction to C# Windows Forms](#1-introduction-to-c-windows-forms)
2. [Project Architecture](#2-project-architecture)
3. [Database Layer](#3-database-layer)
4. [Application Entry Point](#4-application-entry-point)
5. [Forms Overview](#5-forms-overview)
6. [Main Dashboard (MainForm)](#6-main-dashboard-mainform)
7. [Customer Management (CustomersForm)](#7-customer-management-customersform)
8. [Room Management (RoomsForm)](#8-room-management-roomsform)
9. [Reservation Management (ReservationsForm)](#9-reservation-management-reservationsform)
10. [Payment Management (PaymentsForm)](#10-payment-management-paymentsform)
11. [Service Management (ServicesForm)](#11-service-management-servicesform)
12. [Employee Management (EmployeesForm)](#12-employee-management-employeesform)
13. [Reports & Analytics (ReportsForm)](#13-reports--analytics-reportsform)
14. [Database Connection Deep Dive](#14-database-connection-deep-dive)
15. [Stored Procedures Integration](#15-stored-procedures-integration)
16. [Error Handling & Validation](#16-error-handling--validation)
17. [How to Extend the Application](#17-how-to-extend-the-application)
18. [Troubleshooting Guide](#18-troubleshooting-guide)

---

## 1. Introduction to C# Windows Forms

### 1.1 What is Windows Forms?

Windows Forms (WinForms) is a graphical user interface (GUI) framework provided by Microsoft as part of the .NET platform. It provides a rich set of pre-built controls and components that allow developers to create desktop applications for Windows operating systems.

### 1.2 Key Concepts

#### Form
A **Form** is the primary unit of a WinForms application. It represents a window that contains various controls. Think of it as a container that holds all the visual elements of your application.

```csharp
public partial class MainForm : Form
{
    // This class represents a window in the application
}
```

#### Control
**Controls** are visual elements placed on a form. Common controls include:
- `Button` - Clickable button
- `Label` - Text display
- `TextBox` - User text input
- `ComboBox` - Dropdown selection
- `DataGridView` - Table display
- `Panel` - Container for other controls

#### Event
**Events** are actions that occur during program execution. WinForms uses an event-driven programming model where code executes in response to user actions.

```csharp
// When button is clicked, this method executes
btnAdd.Click += BtnAdd_Click;

private void BtnAdd_Click(object sender, EventArgs e)
{
    // Code to execute when button is clicked
}
```

#### Event Handler
An **Event Handler** is a method that responds to an event. It has a specific signature:

```csharp
private void EventHandlerName(object sender, EventArgs e)
```
- `sender` - The object that raised the event (e.g., the button that was clicked)
- `e` - Event data (contains additional information about the event)

### 1.3 Application Lifecycle

1. **Application Start** - `Application.Run()` starts the message loop
2. **Form Creation** - Constructor and `InitializeComponent()` execute
3. **Form Display** - Form becomes visible to user
4. **Event Loop** - Application waits for user interaction
5. **Event Handling** - User actions trigger event handlers
6. **Form Close** - Form is closed and resources released
7. **Application End** - Application exits

### 1.4 Why WinForms for This Project?

| Advantage | Description |
|-----------|-------------|
| **Rapid Development** | Drag-and-drop designer for quick UI creation |
| **Rich Controls** | Pre-built controls for data display and input |
| **Data Binding** | Easy connection between UI and database |
| **Event-Driven** | Natural fit for interactive database applications |
| **Windows Native** | Native Windows look and feel |

---

## 2. Project Architecture

### 2.1 Solution Structure

```
HotelReservationSystem/
|
+-- HotelReservationSystem.sln          # Visual Studio Solution file
|
+-- HotelReservationSystem.csproj       # Project configuration
|
+-- Program.cs                          # Application entry point
|
+-- Database/
|   +-- DatabaseConnection.cs           # Database operations handler
|
+-- Forms/
    +-- MainForm.cs                      # Dashboard
    +-- CustomersForm.cs                 # Customer CRUD
    +-- RoomsForm.cs                     # Room CRUD
    +-- ReservationsForm.cs              # Reservation management
    +-- PaymentsForm.cs                  # Payment processing
    +-- ServicesForm.cs                  # Service CRUD
    +-- EmployeesForm.cs                 # Employee CRUD
    +-- ReportsForm.cs                   # Reports and analytics
```

### 2.2 Layered Architecture

```
+---------------------------+
|      Presentation Layer   |  <-- Forms (UI)
+---------------------------+
             |
             v
+---------------------------+
|      Data Access Layer    |  <-- DatabaseConnection
+---------------------------+
             |
             v
+---------------------------+
|        Database           |  <-- MySQL
+---------------------------+
```

### 2.3 Design Patterns Used

#### Repository Pattern (Simplified)
The `DatabaseConnection` class acts as a repository, abstracting database operations:

```csharp
// Instead of writing SQL everywhere, we use methods:
DataTable customers = _db.ExecuteQuery("SELECT * FROM customer");
```

#### Single Responsibility Principle
Each form handles one specific entity or function:
- `CustomersForm` only handles customer operations
- `RoomsForm` only handles room operations
- etc.

---

## 3. Database Layer

### 3.1 DatabaseConnection.cs Overview

This file is the heart of data access in the application. It handles all communication with MySQL.

### 3.2 Class Declaration

```csharp
public class DatabaseConnection : IDisposable
```

- `public` - Accessible from anywhere in the application
- `: IDisposable` - Implements IDisposable interface for proper resource cleanup

### 3.3 Fields and Constructor

```csharp
private readonly string _connectionString;
private MySqlConnection? _connection;

// Default connection settings
private const string DefaultServer = "localhost";
private const string DefaultDatabase = "hotel_reservation_system";
private const string DefaultUsername = "root";
private const string DefaultPassword = "";

public DatabaseConnection()
{
    _connectionString = $"Server={DefaultServer};Database={DefaultDatabase};" +
                       $"User ID={DefaultUsername};Password={DefaultPassword};" +
                       "Charset=utf8mb4;Convert Zero Datetime=True;Allow Zero Datetime=True;";
}
```

**Purpose:**
- `_connectionString` - Stores connection parameters (server, database, credentials)
- `_connection` - Holds the active connection object
- Constructor builds the connection string from constants

**Connection String Parameters Explained:**

| Parameter | Purpose |
|-----------|---------|
| `Server` | MySQL server address (localhost = local machine) |
| `Database` | Name of the database to use |
| `User ID` | MySQL username |
| `Password` | MySQL password |
| `Charset` | Character encoding (utf8mb4 supports emojis and special characters) |
| `Convert Zero Datetime` | Handles 0000-00-00 dates from MySQL |
| `Allow Zero Datetime` | Allows zero dates without errors |

### 3.4 Core Methods

#### GetConnection()
```csharp
public MySqlConnection GetConnection()
{
    if (_connection == null || _connection.State != ConnectionState.Open)
    {
        _connection = new MySqlConnection(_connectionString);
        _connection.Open();
    }
    return _connection;
}
```
**Purpose:** Returns an open connection to the database. Creates new connection if none exists or existing one is closed.

#### TestConnection()
```csharp
public bool TestConnection()
{
    try
    {
        using var conn = new MySqlConnection(_connectionString);
        conn.Open();
        return true;
    }
    catch
    {
        return false;
    }
}
```
**Purpose:** Tests if database connection is possible. Used at application startup to verify connectivity.

#### ExecuteQuery()
```csharp
public DataTable ExecuteQuery(string query, params MySqlParameter[] parameters)
{
    var dataTable = new DataTable();
    using var connection = new MySqlConnection(_connectionString);
    using var command = new MySqlCommand(query, connection);
    
    if (parameters.Length > 0)
    {
        command.Parameters.AddRange(parameters);
    }

    using var adapter = new MySqlDataAdapter(command);
    adapter.Fill(dataTable);
    return dataTable;
}
```
**Purpose:** Executes SELECT queries and returns results as a DataTable.

**How it works:**
1. Creates new connection and command
2. Adds parameters (prevents SQL injection)
3. Uses DataAdapter to fill DataTable
4. Returns populated DataTable

**Usage Example:**
```csharp
var customers = _db.ExecuteQuery("SELECT * FROM customer WHERE first_name = @name",
    new MySqlParameter("@name", "John"));
```

#### ExecuteNonQuery()
```csharp
public int ExecuteNonQuery(string query, params MySqlParameter[] parameters)
{
    using var connection = new MySqlConnection(_connectionString);
    using var command = new MySqlCommand(query, connection);
    
    if (parameters.Length > 0)
    {
        command.Parameters.AddRange(parameters);
    }

    connection.Open();
    return command.ExecuteNonQuery();
}
```
**Purpose:** Executes INSERT, UPDATE, DELETE queries. Returns number of rows affected.

**Usage Example:**
```csharp
int rowsAffected = _db.ExecuteNonQuery(
    "DELETE FROM customer WHERE customer_id = @id",
    new MySqlParameter("@id", 5));
```

#### ExecuteScalar()
```csharp
public object? ExecuteScalar(string query, params MySqlParameter[] parameters)
{
    using var connection = new MySqlConnection(_connectionString);
    using var command = new MySqlCommand(query, connection);
    
    if (parameters.Length > 0)
    {
        command.Parameters.AddRange(parameters);
    }

    connection.Open();
    return command.ExecuteScalar();
}
```
**Purpose:** Returns a single value (first column of first row). Used for COUNT, SUM, etc.

**Usage Example:**
```csharp
var count = _db.ExecuteScalar("SELECT COUNT(*) FROM customer");
int totalCustomers = Convert.ToInt32(count);
```

#### ExecuteStoredProcedure()
```csharp
public DataTable ExecuteStoredProcedure(string procedureName, params MySqlParameter[] parameters)
{
    var dataTable = new DataTable();
    using var connection = new MySqlConnection(_connectionString);
    using var command = new MySqlCommand(procedureName, connection)
    {
        CommandType = CommandType.StoredProcedure
    };

    if (parameters.Length > 0)
    {
        command.Parameters.AddRange(parameters);
    }

    using var adapter = new MySqlDataAdapter(command);
    adapter.Fill(dataTable);
    return dataTable;
}
```
**Purpose:** Calls MySQL stored procedures that return data.

**Usage Example:**
```csharp
var availableRooms = _db.ExecuteStoredProcedure("sp_check_room_availability",
    new MySqlParameter("@p_check_in", DateTime.Today),
    new MySqlParameter("@p_check_out", DateTime.Today.AddDays(5)));
```

#### Dispose()
```csharp
public void Dispose()
{
    _connection?.Close();
    _connection?.Dispose();
}
```
**Purpose:** Properly releases database connection resources. Required by IDisposable interface.

---

## 4. Application Entry Point

### 4.1 Program.cs Explained

```csharp
using System;
using System.Windows.Forms;

namespace HotelReservationSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Forms.MainForm());
        }
    }
}
```

**Line by Line Explanation:**

| Line | Explanation |
|------|-------------|
| `using System;` | Imports basic system types |
| `using System.Windows.Forms;` | Imports WinForms classes |
| `namespace HotelReservationSystem` | Defines the application namespace |
| `internal static class Program` | Static class - cannot be instantiated, only contains static methods |
| `[STAThread]` | Single-Threaded Apartment attribute - required for COM components (Windows UI) |
| `static void Main()` | Entry point method - called by .NET runtime when application starts |
| `ApplicationConfiguration.Initialize();` | Initializes application settings (visual styles, text rendering) |
| `Application.Run(new Forms.MainForm());` | Creates main form and starts message loop |

### 4.2 Application Flow

```
Program.Main()
    |
    v
ApplicationConfiguration.Initialize()
    |
    v
new MainForm() created
    |
    v
Application.Run() starts message loop
    |
    v
MainForm displayed
    |
    v
User interacts with forms
    |
    v
Application exits when main form closes
```

---

## 5. Forms Overview

### 5.1 Common Form Structure

Every form in this application follows a similar pattern:

```csharp
public class SomeForm : Form
{
    // 1. Fields - Hold references to controls and data
    private readonly Database.DatabaseConnection _db;
    private DataGridView dgvData;
    private Button btnAdd, btnUpdate, btnDelete;
    private int selectedId = 0;

    // 2. Constructor - Initializes the form
    public SomeForm()
    {
        _db = new Database.DatabaseConnection();
        InitializeComponent();  // Creates all controls
        LoadData();              // Loads initial data
    }

    // 3. InitializeComponent - Creates and configures all controls
    private void InitializeComponent()
    {
        // Set form properties
        this.Text = "Form Title";
        this.Size = new Size(800, 600);
        
        // Create controls
        dgvData = new DataGridView();
        btnAdd = new Button();
        
        // Position controls
        dgvData.Location = new Point(20, 20);
        dgvData.Size = new Size(500, 400);
        
        // Add event handlers
        btnAdd.Click += BtnAdd_Click;
        
        // Add controls to form
        this.Controls.Add(dgvData);
        this.Controls.Add(btnAdd);
    }

    // 4. Event Handlers - Respond to user actions
    private void BtnAdd_Click(object sender, EventArgs e)
    {
        // Handle add button click
    }

    // 5. Helper Methods - Support functions
    private void LoadData() { }
    private void ClearInputs() { }
    private bool ValidateInput() { }

    // 6. Cleanup - Release resources
    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _db.Dispose();
        base.OnFormClosed(e);
    }
}
```

### 5.2 Control Positioning

Controls are positioned using `Location` and `Size` properties:

```csharp
// Location = X, Y coordinates from top-left of container
button.Location = new Point(100, 50);  // 100 pixels right, 50 pixels down

// Size = Width, Height in pixels
button.Size = new Size(150, 35);  // 150 wide, 35 tall
```

### 5.3 Control Hierarchy

```
Form
|-- Panel (header)
|   |-- Label (title)
|-- Panel (content)
|   |-- DataGridView
|   |-- Panel (input)
|       |-- TextBox
|       |-- ComboBox
|-- Button
```

---

## 6. Main Dashboard (MainForm)

### 6.1 Purpose

The main form serves as:
- Entry point for the application
- Dashboard showing key statistics
- Navigation hub to all other forms

### 6.2 Key Components

#### Header Panel
```csharp
var headerPanel = new Panel
{
    Dock = DockStyle.Top,      // Sticks to top of form
    Height = 80,
    BackColor = Color.FromArgb(41, 128, 185)  // Blue color
};
```

#### Navigation Panel
```csharp
var navPanel = new Panel
{
    Dock = DockStyle.Left,     // Sticks to left side
    Width = 250,
    BackColor = Color.FromArgb(52, 73, 94)  // Dark blue-gray
};
```

#### Navigation Buttons
```csharp
var buttons = new (string Text, string Icon, Action Click)[]
{
    ("Dashboard", "H", () => ShowDashboard()),
    ("Customers", "C", () => OpenForm(new CustomersForm())),
    ("Rooms", "R", () => OpenForm(new RoomsForm())),
    // ... more buttons
};

foreach (var (text, icon, click) in buttons)
{
    var btn = CreateNavButton(text, icon, yPos);
    btn.Click += (s, e) => click();
    navPanel.Controls.Add(btn);
}
```

### 6.3 Statistics Cards

```csharp
private Panel CreateStatCard(string title, string query, Color color, int xPos)
{
    var card = new Panel
    {
        Location = new Point(xPos, 0),
        Size = new Size(200, 130),
        BackColor = color
    };

    // Title label
    var lblTitle = new Label { /* ... */ };

    // Value label - gets data from database
    var lblValue = new Label { /* ... */ };
    
    var result = _db.ExecuteScalar(query);
    lblValue.Text = result.ToString();

    card.Controls.AddRange(new Control[] { lblTitle, lblValue });
    return card;
}
```

### 6.4 Navigation Logic

```csharp
private void OpenForm(Form form)
{
    form.MdiParent = null;                    // Not an MDI child
    form.StartPosition = FormStartPosition.CenterScreen;
    form.FormClosed += (s, e) => this.Show(); // Show main form when closed
    this.Hide();                              // Hide main form
    form.Show();                              // Show new form
}
```

### 6.5 Database Connection Check

```csharp
private void CheckDatabaseConnection()
{
    if (!_db.TestConnection())
    {
        MessageBox.Show(
            "Could not connect to the database...",
            "Database Connection Error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
    }
}
```

---

## 7. Customer Management (CustomersForm)

### 7.1 Purpose

Provides CRUD (Create, Read, Update, Delete) operations for customer records.

### 7.2 Form Layout

```
+--------------------------------------------------+
|  Customer Management (Header)                     |
+--------------------------------------------------+
|  Search: [___________]                           |
+--------------------------------------------------+
|                        |  Customer Details       |
|  DataGridView         |  First Name: [_______]  |
|  (Customer List)      |  Last Name:  [_______]  |
|                        |  Email:      [_______]  |
|                        |  Phone:      [_______]  |
|                        |  Address:    [_______]  |
|                        |  DOB:        [_______]  |
|                        +------------------------+
|                        | [Add][Update][Delete]  |
+--------------------------------------------------+
```

### 7.3 Key Methods

#### LoadCustomers()
```csharp
private void LoadCustomers(string search = "")
{
    string query = @"SELECT customer_id, first_name AS 'First Name', 
                    last_name AS 'Last Name', email AS 'Email', 
                    phone AS 'Phone', address AS 'Address', 
                    date_of_birth AS 'Date of Birth'
                    FROM customer";
    
    if (!string.IsNullOrEmpty(search))
    {
        query += " WHERE first_name LIKE @search OR last_name LIKE @search";
        var dt = _db.ExecuteQuery(query, new MySqlParameter("@search", $"%{search}%"));
        dgvCustomers.DataSource = dt;
    }
    else
    {
        var dt = _db.ExecuteQuery(query);
        dgvCustomers.DataSource = dt;
    }
}
```

**How it works:**
1. Builds SQL query with column aliases for display
2. If search term provided, adds WHERE clause with LIKE
3. Executes query and gets DataTable
4. Binds DataTable to DataGridView for display

#### DgvCustomers_SelectionChanged()
```csharp
private void DgvCustomers_SelectionChanged(object sender, EventArgs e)
{
    if (dgvCustomers.SelectedRows.Count > 0)
    {
        var row = dgvCustomers.SelectedRows[0];
        selectedCustomerId = Convert.ToInt32(row.Cells["customer_id"].Value);
        txtFirstName.Text = row.Cells["First Name"].Value?.ToString() ?? "";
        txtLastName.Text = row.Cells["Last Name"].Value?.ToString() ?? "";
        // ... populate other fields
    }
}
```

**How it works:**
1. Triggers when user clicks a row in DataGridView
2. Gets the selected row
3. Extracts customer_id (hidden column) and stores in `selectedCustomerId`
4. Populates input fields with row data for editing

#### BtnAdd_Click()
```csharp
private void BtnAdd_Click(object sender, EventArgs e)
{
    if (!ValidateInput()) return;  // Validate before proceeding

    try
    {
        string query = @"INSERT INTO customer (first_name, last_name, email, phone, address, date_of_birth)
                        VALUES (@first, @last, @email, @phone, @address, @dob)";

        int result = _db.ExecuteNonQuery(query,
            new MySqlParameter("@first", txtFirstName.Text),
            new MySqlParameter("@last", txtLastName.Text),
            new MySqlParameter("@email", txtEmail.Text),
            new MySqlParameter("@phone", txtPhone.Text),
            new MySqlParameter("@address", txtAddress.Text),
            new MySqlParameter("@dob", dtpDOB.Value));

        if (result > 0)
        {
            MessageBox.Show("Customer added successfully!");
            LoadCustomers();  // Refresh the grid
            ClearInputs();    // Clear the form
        }
    }
    catch (MySqlException ex) when (ex.Number == 1062)
    {
        MessageBox.Show("A customer with this email already exists.");
    }
}
```

**How it works:**
1. Validates inputs
2. Creates parameterized INSERT query
3. Executes query with user input values
4. Checks if insert succeeded (result > 0)
5. Handles duplicate email error (MySQL error 1062)

#### BtnUpdate_Click()
```csharp
private void BtnUpdate_Click(object sender, EventArgs e)
{
    if (selectedCustomerId == 0)
    {
        MessageBox.Show("Please select a customer to update.");
        return;
    }

    if (!ValidateInput()) return;

    string query = @"UPDATE customer SET first_name = @first, last_name = @last, 
                    email = @email, phone = @phone, address = @address, 
                    date_of_birth = @dob
                    WHERE customer_id = @id";

    int result = _db.ExecuteNonQuery(query,
        new MySqlParameter("@first", txtFirstName.Text),
        // ... other parameters
        new MySqlParameter("@id", selectedCustomerId));
}
```

#### BtnDelete_Click()
```csharp
private void BtnDelete_Click(object sender, EventArgs e)
{
    if (selectedCustomerId == 0)
    {
        MessageBox.Show("Please select a customer to delete.");
        return;
    }

    var confirm = MessageBox.Show(
        "Are you sure you want to delete this customer?", 
        "Confirm Delete", 
        MessageBoxButtons.YesNo, 
        MessageBoxIcon.Question);

    if (confirm == DialogResult.Yes)
    {
        try
        {
            int result = _db.ExecuteNonQuery(
                "DELETE FROM customer WHERE customer_id = @id",
                new MySqlParameter("@id", selectedCustomerId));

            if (result > 0)
            {
                MessageBox.Show("Customer deleted successfully!");
                LoadCustomers();
                ClearInputs();
            }
        }
        catch (MySqlException ex) when (ex.Number == 1451)
        {
            MessageBox.Show("Cannot delete - customer has existing reservations.");
        }
    }
}
```

**How it works:**
1. Checks if a customer is selected
2. Shows confirmation dialog
3. Only proceeds if user clicks Yes
4. Handles foreign key constraint error (1451)

#### ValidateInput()
```csharp
private bool ValidateInput()
{
    if (string.IsNullOrWhiteSpace(txtFirstName.Text))
    {
        MessageBox.Show("First name is required.");
        txtFirstName.Focus();
        return false;
    }
    if (string.IsNullOrWhiteSpace(txtEmail.Text) || !txtEmail.Text.Contains("@"))
    {
        MessageBox.Show("Valid email is required.");
        txtEmail.Focus();
        return false;
    }
    // ... more validations
    return true;
}
```

**How it works:**
1. Checks each required field
2. Shows specific error message for each validation failure
3. Sets focus to the problematic field
4. Returns false if any validation fails

---

## 8. Room Management (RoomsForm)

### 8.1 Purpose

Manages hotel rooms including their types, status, and availability.

### 8.2 Unique Features

#### Room Type Dropdown
```csharp
private void LoadRoomTypes()
{
    var dt = _db.ExecuteQuery("SELECT type_id, type_name FROM room_type ORDER BY type_name");
    
    // Filter dropdown
    cmbRoomType.Items.Clear();
    cmbRoomType.Items.Add("All Types");
    foreach (DataRow row in dt.Rows)
    {
        cmbRoomType.Items.Add(row["type_name"].ToString());
    }
    cmbRoomType.SelectedIndex = 0;

    // Input dropdown with value binding
    cmbTypeInput.DisplayMember = "type_name";  // What to display
    cmbTypeInput.ValueMember = "type_id";      // Actual value
    cmbTypeInput.DataSource = dt;               // Data source
}
```

#### Filtering Logic
```csharp
private void ApplyFilters()
{
    var filterCombo = (ComboBox?)this.Controls.Find("cmbRoomType", true).FirstOrDefault();
    int typeId = 0;
    
    if (filterCombo != null && filterCombo.SelectedIndex > 0)
    {
        var dt = _db.ExecuteQuery("SELECT type_id FROM room_type WHERE type_name = @name",
            new MySqlParameter("@name", filterCombo.SelectedItem.ToString()));
        if (dt.Rows.Count > 0)
            typeId = Convert.ToInt32(dt.Rows[0]["type_id"]);
    }

    LoadRooms(txtSearch.Text, typeId, cmbStatus.SelectedItem?.ToString() ?? "All");
}
```

### 8.3 Room Status Management

Rooms have four possible statuses:
- **Available** - Ready for booking
- **Occupied** - Currently in use
- **Maintenance** - Under repair
- **Reserved** - Booked but not yet checked in

---

## 9. Reservation Management (ReservationsForm)

### 9.1 Purpose

Handles the complete reservation lifecycle: booking, check-in, check-out, and cancellation.

### 9.2 Key Features

#### Room Availability Check
```csharp
private void BtnCreate_Click(object sender, EventArgs e)
{
    // Check room availability using stored procedure
    var availableRooms = _db.ExecuteStoredProcedure("sp_check_room_availability",
        new MySqlParameter("@p_check_in", dtpCheckIn.Value),
        new MySqlParameter("@p_check_out", dtpCheckOut.Value));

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
        MessageBox.Show("This room is not available for the selected dates.");
        return;
    }
    
    // Proceed with reservation...
}
```

#### Creating Reservation with Stored Procedure
```csharp
var pReservationId = new MySqlParameter("@p_reservation_id", MySqlDbType.Int32);
pReservationId.Direction = ParameterDirection.Output;

_db.ExecuteStoredProcedureNonQuery("sp_create_reservation",
    new MySqlParameter("@p_customer_id", cmbCustomer.SelectedValue),
    new MySqlParameter("@p_employee_id", cmbEmployee.SelectedValue ?? DBNull.Value),
    new MySqlParameter("@p_room_id", roomId),
    new MySqlParameter("@p_check_in", dtpCheckIn.Value),
    new MySqlParameter("@p_check_out", dtpCheckOut.Value),
    new MySqlParameter("@p_special_requests", txtSpecialRequests.Text),
    pReservationId);

MessageBox.Show($"Reservation created! ID: {pReservationId.Value}");
```

**How it works:**
1. Creates output parameter to receive new reservation ID
2. Calls stored procedure with all required inputs
3. Stored procedure creates reservation, assigns room, updates room status
4. Retrieves the generated reservation ID

#### Check-In Process
```csharp
private void BtnCheckIn_Click(object sender, EventArgs e)
{
    if (selectedReservationId == 0)
    {
        MessageBox.Show("Please select a reservation.");
        return;
    }

    _db.ExecuteStoredProcedureNonQuery("sp_check_in",
        new MySqlParameter("@p_reservation_id", selectedReservationId));

    MessageBox.Show("Check-in successful!");
    LoadReservations();
    LoadRooms();  // Refresh to show room as occupied
}
```

#### Add Service Dialog
```csharp
// AddServiceForm is a dialog form for adding services
using (var serviceForm = new AddServiceForm(_db, selectedReservationId))
{
    if (serviceForm.ShowDialog() == DialogResult.OK)
    {
        LoadReservations();
    }
}
```

### 9.3 Reservation Status Flow

```
Pending --> Confirmed --> Checked In --> Checked Out
    |           |              |
    v           v              v
Cancelled   Cancelled     (cannot cancel)
```

---

## 10. Payment Management (PaymentsForm)

### 10.1 Purpose

Process and track payments for reservations.

### 10.2 Payment Processing
```csharp
private void BtnProcess_Click(object sender, EventArgs e)
{
    decimal amount = Convert.ToDecimal(txtAmount.Text);

    var pPaymentId = new MySqlParameter("@p_payment_id", MySqlDbType.Int32);
    pPaymentId.Direction = ParameterDirection.Output;

    _db.ExecuteStoredProcedureNonQuery("sp_process_payment",
        new MySqlParameter("@p_reservation_id", selectedReservationId),
        new MySqlParameter("@p_amount", amount),
        new MySqlParameter("@p_payment_method", cmbPaymentMethod.SelectedItem.ToString()),
        new MySqlParameter("@p_transaction_id", txtTransactionId.Text),
        pPaymentId);

    MessageBox.Show($"Payment processed! ID: {pPaymentId.Value}");
}
```

### 10.3 Refund Logic
```csharp
private void BtnRefund_Click(object sender, EventArgs e)
{
    var confirm = MessageBox.Show("Are you sure you want to refund this payment?",
        "Confirm Refund", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

    if (confirm == DialogResult.Yes)
    {
        _db.ExecuteNonQuery("UPDATE payment SET status = 'Refunded' WHERE payment_id = @id",
            new MySqlParameter("@id", selectedPaymentId));
    }
}
```

---

## 11. Service Management (ServicesForm)

### 11.1 Purpose

Manage additional hotel services (spa, shuttle, room service, etc.).

### 11.2 Standard CRUD

This form follows the same pattern as CustomersForm with:
- LoadServices() - Load and search services
- BtnAdd_Click() - Add new service
- BtnUpdate_Click() - Update service
- BtnDelete_Click() - Delete service
- ValidateInput() - Validate price is positive number

---

## 12. Employee Management (EmployeesForm)

### 12.1 Purpose

Manage hotel staff records.

### 12.2 Unique Features

#### Position Dropdown
```csharp
cmbPosition.Items.AddRange(new object[] { 
    "Hotel Manager", "Front Desk Manager", "Receptionist", 
    "Head Housekeeper", "Housekeeper", "Chef", 
    "Restaurant Server", "Maintenance Supervisor", 
    "Reservations Agent", "Night Auditor", "Concierge" 
});
```

#### Status Management
```csharp
cmbStatus.Items.AddRange(new object[] { "Active", "Inactive", "On Leave" });
```

#### Salary Handling
```csharp
// Salary can be null, so we handle it specially
new MySqlParameter("@sal", string.IsNullOrEmpty(txtSalary.Text) 
    ? DBNull.Value 
    : Convert.ToDecimal(txtSalary.Text))
```

---

## 13. Reports & Analytics (ReportsForm)

### 13.1 Purpose

Generate various reports for business analysis.

### 13.2 Report Types

```csharp
cmbReportType.Items.AddRange(new object[] { 
    "Revenue Summary",       // Monthly revenue totals
    "Room Occupancy",        // Occupancy rates by room type
    "Top Customers",         // Highest spending customers
    "Popular Services",      // Most ordered services
    "Employee Performance",  // Reservations handled per employee
    "Monthly Reservations",  // Reservation counts by month
    "Room Type Revenue"      // Revenue by room category
});
```

### 13.3 Report Generation Pattern

```csharp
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
        // ... other cases
    }
}
```

### 13.4 Statistics Cards

```csharp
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
```

---

## 14. Database Connection Deep Dive

### 14.1 Parameterized Queries

**Why use parameters?**

Without parameters (vulnerable to SQL injection):
```csharp
// DANGEROUS - user could enter: "'; DROP TABLE customer; --"
string query = $"SELECT * FROM customer WHERE email = '{txtEmail.Text}'";
```

With parameters (safe):
```csharp
// SAFE - parameters are escaped automatically
string query = "SELECT * FROM customer WHERE email = @email";
var param = new MySqlParameter("@email", txtEmail.Text);
```

### 14.2 Using Statements

```csharp
using var connection = new MySqlConnection(_connectionString);
using var command = new MySqlCommand(query, connection);
```

**What `using` does:**
1. Creates the object
2. Uses it in the block
3. Automatically calls `Dispose()` when done
4. Ensures proper cleanup even if exceptions occur

### 14.3 Connection Pooling

MySQL Connector/NET automatically pools connections. When you close a connection, it returns to the pool for reuse. This improves performance.

---

## 15. Stored Procedures Integration

### 15.1 Why Stored Procedures?

| Advantage | Description |
|-----------|-------------|
| **Security** | SQL logic hidden in database |
| **Performance** | Pre-compiled execution plan |
| **Reduced Traffic** | Single call instead of multiple queries |
| **Maintainability** | Logic centralized in database |
| **Reusability** | Same procedure used by multiple applications |

### 15.2 Calling Stored Procedures

#### With Input Parameters
```csharp
_db.ExecuteStoredProcedureNonQuery("sp_check_in",
    new MySqlParameter("@p_reservation_id", selectedReservationId));
```

#### With Output Parameters
```csharp
var pResult = new MySqlParameter("@p_reservation_id", MySqlDbType.Int32);
pResult.Direction = ParameterDirection.Output;

_db.ExecuteStoredProcedureNonQuery("sp_create_reservation",
    new MySqlParameter("@p_customer_id", customerId),
    pResult);

int newId = Convert.ToInt32(pResult.Value);
```

### 15.3 Stored Procedures Used

| Procedure | Purpose | Parameters |
|-----------|---------|------------|
| `sp_check_room_availability` | Find available rooms | check_in, check_out dates |
| `sp_create_reservation` | Create booking | customer, room, dates, requests |
| `sp_cancel_reservation` | Cancel booking | reservation_id |
| `sp_check_in` | Process arrival | reservation_id |
| `sp_check_out` | Process departure | reservation_id |
| `sp_add_service` | Add service | reservation_id, service_id, quantity |
| `sp_process_payment` | Record payment | reservation_id, amount, method |

---

## 16. Error Handling & Validation

### 16.1 Try-Catch Pattern

```csharp
try
{
    // Attempt database operation
    int result = _db.ExecuteNonQuery(query, parameters);
    
    if (result > 0)
    {
        MessageBox.Show("Success!");
    }
}
catch (MySqlException ex) when (ex.Number == 1062)
{
    // Handle duplicate key error
    MessageBox.Show("Record already exists.");
}
catch (MySqlException ex) when (ex.Number == 1451)
{
    // Handle foreign key constraint
    MessageBox.Show("Cannot delete - record is in use.");
}
catch (Exception ex)
{
    // Handle any other error
    MessageBox.Show($"Error: {ex.Message}");
}
```

### 16.2 Common MySQL Error Codes

| Code | Meaning | Handling |
|------|---------|----------|
| 1062 | Duplicate entry | Tell user record exists |
| 1451 | Foreign key constraint | Cannot delete parent record |
| 1045 | Access denied | Check credentials |
| 1049 | Unknown database | Create database first |

### 16.3 Input Validation Patterns

```csharp
private bool ValidateInput()
{
    // Required field check
    if (string.IsNullOrWhiteSpace(txtName.Text))
    {
        MessageBox.Show("Name is required.");
        txtName.Focus();
        return false;
    }

    // Email format check
    if (!txtEmail.Text.Contains("@"))
    {
        MessageBox.Show("Invalid email format.");
        txtEmail.Focus();
        return false;
    }

    // Numeric check
    if (!decimal.TryParse(txtPrice.Text, out _) || Convert.ToDecimal(txtPrice.Text) <= 0)
    {
        MessageBox.Show("Price must be a positive number.");
        txtPrice.Focus();
        return false;
    }

    return true;
}
```

---

## 17. How to Extend the Application

### 17.1 Adding a New Entity

1. **Create database table** in SQL script
2. **Create new form** following the CRUD pattern
3. **Add navigation button** in MainForm
4. **Add to reports** if needed

### 17.2 Adding a New Report

1. **Add report type** to cmbReportType ComboBox
2. **Add case** in switch statement
3. **Create method** to generate report

```csharp
private void GenerateNewReport()
{
    statsPanel.Controls.Clear();
    
    var dt = _db.ExecuteQuery("YOUR QUERY HERE");
    dgvReport.DataSource = dt;
}
```

### 17.3 Adding a New Stored Procedure

1. **Create procedure** in MySQL
2. **Add method** in DatabaseConnection if needed
3. **Call from form** using ExecuteStoredProcedureNonQuery

---

## 18. Troubleshooting Guide

### 18.1 Database Connection Issues

**Problem:** "Could not connect to database"

**Solutions:**
1. Verify MySQL server is running
2. Check connection string credentials
3. Ensure database exists (run SQL script)
4. Check firewall settings

### 18.2 Data Not Displaying

**Problem:** DataGridView shows no data

**Solutions:**
1. Check query returns data in MySQL Workbench
2. Verify column names match
3. Check for exceptions in try-catch

### 18.3 Form Not Opening

**Problem:** Clicking navigation button does nothing

**Solutions:**
1. Check form constructor for errors
2. Verify InitializeComponent() runs
3. Look for null reference exceptions

### 18.4 Update/Delete Not Working

**Problem:** Operations succeed but data unchanged

**Solutions:**
1. Check WHERE clause has correct ID
2. Verify selectedId is being set
3. Refresh data after operation

---

## Appendix A: Control Reference

### Common Properties

| Control | Key Properties |
|---------|----------------|
| **Form** | Text, Size, StartPosition, BackColor |
| **Button** | Text, BackColor, ForeColor, FlatStyle, Enabled |
| **Label** | Text, Font, ForeColor, AutoSize |
| **TextBox** | Text, Multiline, ReadOnly, PasswordChar |
| **ComboBox** | Items, SelectedIndex, SelectedItem, DropDownStyle |
| **DataGridView** | DataSource, ReadOnly, SelectionMode, AllowUserToAddRows |
| **DateTimePicker** | Value, MinDate, MaxDate, Format |
| **NumericUpDown** | Value, Minimum, Maximum, DecimalPlaces |
| **Panel** | BackColor, BorderStyle, Dock |

### Common Events

| Event | Triggers When |
|-------|---------------|
| Click | User clicks control |
| TextChanged | Text property changes |
| SelectedIndexChanged | ComboBox selection changes |
| SelectionChanged | DataGridView row selection changes |
| FormClosing | Form is about to close |
| FormClosed | Form has closed |
| Load | Form is first shown |

---

## Appendix B: SQL Quick Reference

### Basic Operations

```sql
-- SELECT
SELECT * FROM table WHERE column = value;

-- INSERT
INSERT INTO table (col1, col2) VALUES (val1, val2);

-- UPDATE
UPDATE table SET col1 = val1 WHERE id = id;

-- DELETE
DELETE FROM table WHERE id = id;

-- JOIN
SELECT * FROM table1 JOIN table2 ON table1.id = table2.id;

-- GROUP BY
SELECT column, COUNT(*) FROM table GROUP BY column;
```

---

## Appendix C: C# Quick Reference

### Data Types

| C# Type | MySQL Type | Example |
|---------|------------|---------|
| int | INT | `int id = 5;` |
| string | VARCHAR | `string name = "John";` |
| decimal | DECIMAL | `decimal price = 99.99m;` |
| DateTime | DATE/DATETIME | `DateTime now = DateTime.Now;` |
| bool | BOOLEAN | `bool active = true;` |

### Common Methods

```csharp
// Convert to string
int number = 42;
string text = number.ToString();

// Convert from string
string input = "123";
int value = Convert.ToInt32(input);

// Check for null or empty
if (string.IsNullOrEmpty(text)) { }

// Format decimal
decimal price = 99.99m;
string formatted = price.ToString("N2");  // "99.99"
```

---
