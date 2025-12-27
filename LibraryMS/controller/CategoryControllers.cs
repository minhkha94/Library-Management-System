using LibraryMS.connect;
using LibraryMS.dao;
using LibraryMS.model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace LibraryMS.controller {
    public class CategoryControllers : CategoryDao {
        private readonly DBConnect dbConnect = new DBConnect();

        public bool SaveCategory(Category category) {
            if (category == null || string.IsNullOrWhiteSpace(category.CategoryName))
                return false;
            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = "INSERT INTO Category(CategoryName) VALUES (@categoryName)";
                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.Add("@categoryName", SqlDbType.NVarChar, 100).Value = category.CategoryName.Trim();
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            } catch (SqlException ex) {
                MessageBox.Show("Error: " + ex.Message);
                return false;
            }
        }

        public bool UpdateCategory(Category category) {
            if (category == null || category.ID <= 0 || string.IsNullOrWhiteSpace(category.CategoryName))
                return false;
            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = "UPDATE Category SET CategoryName = @categoryName WHERE Id = @id";
                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.Add("@categoryName", SqlDbType.NVarChar, 100).Value = category.CategoryName.Trim();
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = category.ID;
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            } catch (SqlException ex) {
                MessageBox.Show("Error: " + ex.Message);
                return false;
            }
        }

        public bool DeleteCategory(int id) {
            if (id <= 0) return false;

            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = "DELETE FROM Category WHERE Id = @id";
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

        public int GetTotalCategories() {
            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = "SELECT COUNT(*) FROM Category";
                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        return (int)cmd.ExecuteScalar();
                    }
                }
            } catch (SqlException ex) {
                MessageBox.Show("Error: " + ex.Message);
                return 0;
            }
        }

        public DataTable GetCategoriesDataTable() {
            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = "SELECT * FROM Category";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd)) {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            } catch (SqlException ex) {
                MessageBox.Show("Error: " + ex.Message);
                return null;
            }
        }

        public Category GetCategoryByID(int id) {
            if (id <= 0) return null;

            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = "SELECT * FROM Category WHERE Id = @id";
                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        using (SqlDataReader reader = cmd.ExecuteReader()) {
                            if (reader.Read()) {
                                return new Category {
                                    ID = reader.GetInt32(0),
                                    CategoryName = reader.GetString(1)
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
