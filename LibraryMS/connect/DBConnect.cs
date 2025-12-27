using System;
using System.Data;
using System.Data.SqlClient;

namespace LibraryMS.connect {
    public class DBConnect {
        private readonly string serverName = @"DUONGKHA\SQLEXPRESS";
        private readonly string databaseName = "library_ms";
        private readonly string connectionString;

        public DBConnect() {
            connectionString = $"Server={serverName};Database={databaseName};Integrated Security=True;";
        }

        public SqlConnection GetConnection() {
            try {
                var connection = new SqlConnection(connectionString);
                connection.Open();
                Console.WriteLine("::Connected to SQL Server::");
                return connection;
            } catch (Exception ex) {
                Console.WriteLine("Kết nối thất bại: " + ex.Message);
                throw; // ném exception để caller xử lý
            }
        }

        public void CloseConnection(SqlConnection connection) {
            if (connection != null && connection.State == System.Data.ConnectionState.Open) {
                connection.Close();
                Console.WriteLine("::Connection closed::");
            }
        }
    }

}
