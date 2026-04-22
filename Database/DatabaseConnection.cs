using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace HotelReservationSystem.Database
{
    /// <summary>
    /// Handles database connection and operations for the Hotel Reservation System
    /// </summary>
    public class DatabaseConnection : IDisposable
    {
        private readonly string _connectionString;
        private SqlConnection? _connection;

        // Default connection settings - modify these to match your SQL Server setup
        // For Windows Authentication, set UseWindowsAuth = true
        private const string DefaultServer = "localhost";
        private const string DefaultDatabase = "Hotel Reservation System";
        private const bool UseWindowsAuth = true; 
        private const string DefaultUsername = "pc";
        private const string DefaultPassword = "";

        public DatabaseConnection()
        {
            if (UseWindowsAuth)
            {
                _connectionString = $"Server={DefaultServer};Database={DefaultDatabase};" +
                                   "Trusted_Connection=True;TrustServerCertificate=True;";
            }
            else
            {
                _connectionString = $"Server={DefaultServer};Database={DefaultDatabase};" +
                                   $"User ID={DefaultUsername};Password={DefaultPassword};" +
                                   "TrustServerCertificate=True;";
            }
        }

        public DatabaseConnection(string server, string database, string username, string password)
        {
            _connectionString = $"Server={server};Database={database};" +
                               $"User ID={username};Password={password};" +
                               "TrustServerCertificate=True;";
        }

        // Constructor for Windows Authentication
        public DatabaseConnection(string server, string database, bool useWindowsAuth = true)
        {
            if (useWindowsAuth)
            {
                _connectionString = $"Server={server};Database={database};" +
                                   "Trusted_Connection=True;TrustServerCertificate=True;";
            }
            else
            {
                throw new ArgumentException("Username and password required for SQL Server authentication");
            }
        }

        /// <summary>
        /// Opens a connection to the database
        /// </summary>
        public SqlConnection GetConnection()
        {
            if (_connection == null || _connection.State != ConnectionState.Open)
            {
                _connection = new SqlConnection(_connectionString);
                _connection.Open();
            }
            return _connection;
        }

        /// <summary>
        /// Tests the database connection
        /// </summary>
        public bool TestConnection()
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Executes a SELECT query and returns a DataTable
        /// </summary>
        public DataTable ExecuteQuery(string query, params SqlParameter[] parameters)
        {
            var dataTable = new DataTable();
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);
            
            if (parameters.Length > 0)
            {
                command.Parameters.AddRange(parameters);
            }

            using var adapter = new SqlDataAdapter(command);
            adapter.Fill(dataTable);
            return dataTable;
        }

        /// <summary>
        /// Executes an INSERT, UPDATE, or DELETE query and returns the number of rows affected
        /// </summary>
        public int ExecuteNonQuery(string query, params SqlParameter[] parameters)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);
            
            if (parameters.Length > 0)
            {
                command.Parameters.AddRange(parameters);
            }

            connection.Open();
            return command.ExecuteNonQuery();
        }

        /// <summary>
        /// Executes a query and returns a single value (first column of first row)
        /// </summary>
        public object? ExecuteScalar(string query, params SqlParameter[] parameters)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);
            
            if (parameters.Length > 0)
            {
                command.Parameters.AddRange(parameters);
            }

            connection.Open();
            return command.ExecuteScalar();
        }

        /// <summary>
        /// Executes a stored procedure and returns a DataTable
        /// </summary>
        public DataTable ExecuteStoredProcedure(string procedureName, params SqlParameter[] parameters)
        {
            var dataTable = new DataTable();
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(procedureName, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            if (parameters.Length > 0)
            {
                command.Parameters.AddRange(parameters);
            }

            using var adapter = new SqlDataAdapter(command);
            adapter.Fill(dataTable);
            return dataTable;
        }

        /// <summary>
        /// Executes a stored procedure that doesn't return data
        /// </summary>
        public int ExecuteStoredProcedureNonQuery(string procedureName, params SqlParameter[] parameters)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(procedureName, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            if (parameters.Length > 0)
            {
                command.Parameters.AddRange(parameters);
            }

            connection.Open();
            return command.ExecuteNonQuery();
        }

        public void Dispose()
        {
            _connection?.Close();
            _connection?.Dispose();
        }
    }
}
