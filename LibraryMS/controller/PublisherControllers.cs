using LibraryMS.connect;
using LibraryMS.dao;
using LibraryMS.model;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace LibraryMS.controller {
    public class PublisherControllers : PublisherDao {
        private readonly DBConnect dbConnect = new DBConnect();

        // Save publisher
        public bool SavePublisher(Publishers publisher) {
            if (publisher == null || string.IsNullOrEmpty(publisher.PublisherName))
                return false;

            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = "INSERT INTO Publisher (PublisherName) VALUES (@PublisherName)";
                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.Add("@PublisherName", SqlDbType.NVarChar, 100).Value = publisher.PublisherName;
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            } catch (SqlException ex) {
                MessageBox.Show("Error: " + ex.Message);
                return false;
            }
        }

        // Update publisher
        public bool UpdatePublisher(Publishers publisher) {
            if (publisher == null || publisher.ID <= 0 || string.IsNullOrEmpty(publisher.PublisherName))
                return false;

            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = "UPDATE Publisher SET PublisherName = @PublisherName WHERE Id = @id";
                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.Add("@PublisherName", SqlDbType.NVarChar, 100).Value = publisher.PublisherName;
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = publisher.ID;
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            } catch (SqlException ex) {
                MessageBox.Show("Error: " + ex.Message);
                return false;
            }
        }

        // Delete publisher
        public bool DeletePublisher(int id) {
            if (id <= 0) return false;

            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = "DELETE FROM Publisher WHERE Id = @id";
                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            } catch (SqlException ex) {
                MessageBox.Show("Error: " + ex.Message);
                return false;
            }
        }

        // Get all publishers as DataTable
        public DataTable GetPublishersDataTable() {
            try {
                DataTable dt = new DataTable();
                using (var conn = dbConnect.GetConnection()) {
                    string query = "SELECT Id, PublisherName FROM Publisher";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd)) {
                        da.Fill(dt);
                    }
                }
                return dt;
            } catch (SqlException ex) {
                MessageBox.Show("Error: " + ex.Message);
                return null;
            }
        }

        // Get publisher by ID
        public Publishers GetPublisherByID(int id) {
            if (id <= 0) return null;

            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = "SELECT * FROM Publisher WHERE Id = @id";
                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        using (SqlDataReader reader = cmd.ExecuteReader()) {
                            if (reader.Read()) {
                                return new Publishers {
                                    ID = reader.GetInt32(0),
                                    PublisherName = reader.GetString(1)
                                };
                            }
                        }
                    }
                }
                return null;
            } catch (SqlException ex) {
                MessageBox.Show("Error: " + ex.Message);
                return null;
            }
        }
    }
}
