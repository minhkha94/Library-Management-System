using LibraryMS.connect;
using LibraryMS.dao;
using LibraryMS.model;
using LibraryMS.util;
using LibraryMS.view;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace LibraryMS.controller {
    public class AuthorControllers : AuthorDao{
        private readonly DBConnect dbConnect = new DBConnect();
        private readonly Utils util = new Utils();

        public bool SaveAuthorInformation(Authors author) {
            if (author == null || string.IsNullOrWhiteSpace(author.AuthorName))
                throw new ArgumentException("Tên tác giả không được trống!");
            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = @"INSERT INTO Author (AuthorName, DateOfBirth, DateOfDead, About)
                             VALUES (@authorName, @dob, @dod, @about)";

                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.Add("@authorName", SqlDbType.NVarChar, 100).Value = author.AuthorName;
                        cmd.Parameters.Add("@dob", SqlDbType.DateTime).Value = util.GetDbValue(author.DOB);
                        cmd.Parameters.Add("@dod", SqlDbType.DateTime).Value = util.GetDbValue(author.DOD);
                        cmd.Parameters.Add("@about", SqlDbType.NVarChar, 500).Value = author.About ?? "";

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            } catch (SqlException ex) {
                MessageBox.Show("Error: " + ex.Message);
                return false;
            }
        }

        public bool DeleteAuthorInformation(int id) {
            if (id <= 0) throw new ArgumentException("ID không hợp lệ!");

            
            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = "DELETE FROM Author WHERE Id = @id";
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

        public bool UpdateAuthorInformation(Authors author) {
            if (author == null || author.ID <= 0 || string.IsNullOrWhiteSpace(author.AuthorName))
                throw new ArgumentException("Tên tác giả hoặc ID không hợp lệ!");

            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = @"UPDATE Author 
                    SET AuthorName = @authorName,
                        DateOfBirth = @dob,
                        DateOfDead = @dod,
                        About = @about
                    WHERE Id = @id";

                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = author.ID;
                        cmd.Parameters.Add("@authorName", SqlDbType.NVarChar, 100).Value = author.AuthorName;
                        cmd.Parameters.Add("@dob", SqlDbType.DateTime).Value = util.GetDbValue(author.DOB);
                        cmd.Parameters.Add("@dod", SqlDbType.DateTime).Value = util.GetDbValue(author.DOD);
                        cmd.Parameters.Add("@about", SqlDbType.NVarChar, 500).Value = author.About ?? "";

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            } catch (SqlException ex) {
                MessageBox.Show("Error: " + ex.Message);
                return false;
            }
        }

        public DataTable GetAuthorByID(int authorID) {
            try {
                DataTable dt = new DataTable();
                using (var conn = dbConnect.GetConnection()) {
                    string query = "SELECT * FROM Author WHERE Id = @Id";

                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = authorID;
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd)) {
                            da.Fill(dt);
                        }
                    }
                }
                return dt;
            } catch (SqlException ex) {
                MessageBox.Show("Error: " + ex.Message);
                return null;
            }
        }

        public DataTable GetAuthors() {
            try {
                DataTable dt = new DataTable();
                using (var conn = dbConnect.GetConnection()) {
                    string query = "SELECT * FROM Author";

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
    }
}
