using LibraryMS.connect;
using LibraryMS.dao;
using LibraryMS.model;
using LibraryMS.util;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace LibraryMS.controlles {
    public class BookInformationControllers : BookInformationDao {
        private Utils util = new Utils();
        private readonly DBConnect dbConnect = new DBConnect();

        public bool SaveBookInformation(BookInformation book) {
            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = @"INSERT INTO BookInformation
                (BookName, BookCode, AuthorId, PublisherId, EditionId, UnitPrice, Qty, TotalPrice, RackNo, IssnNo, CategoryId, PurchaseDate)
                VALUES
                (@BookName, @BookCode, @AuthorId, @PublisherId, @EditionId, @UnitPrice, @Qty, @TotalPrice, @RackNo, @IssnNo, @CategoryId, @PurchaseDate)";
                    using (var cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.Add("@BookName", SqlDbType.NVarChar, 200).Value = book.BookName;
                        cmd.Parameters.Add("@BookCode", SqlDbType.NVarChar, 50).Value = book.BookCode;
                        cmd.Parameters.Add("@AuthorId", SqlDbType.Int).Value = book.AuthorId > 0 ? (object)book.AuthorId : DBNull.Value;
                        cmd.Parameters.Add("@PublisherId", SqlDbType.Int).Value = book.PublisherId;
                        cmd.Parameters.Add("@EditionId", SqlDbType.Int).Value = book.EditionId;
                        cmd.Parameters.Add("@UnitPrice", SqlDbType.Decimal).Value = book.UnitPrice;
                        cmd.Parameters.Add("@Qty", SqlDbType.Int).Value = book.Qty;
                        cmd.Parameters.Add("@TotalPrice", SqlDbType.Decimal).Value = book.UnitPrice * book.Qty;
                        cmd.Parameters.Add("@RackNo", SqlDbType.Int).Value = book.RackNo;
                        cmd.Parameters.Add("@IssnNo", SqlDbType.NVarChar, 50).Value = book.IssnNo;
                        cmd.Parameters.Add("@CategoryId", SqlDbType.Int).Value = book.CategoryId;
                        cmd.Parameters.Add("@PurchaseDate", SqlDbType.DateTime).Value = book.PurchaseDate;

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            } catch (SqlException ex) {
                MessageBox.Show("Error: " + ex.Message);
                return false;
            }
        }

        public bool UpdateBookInformation(BookInformation book) {
            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = @"UPDATE BookInformation SET 
                                BookName=@BookName,
                                BookCode=@BookCode,
                                AuthorId=@AuthorId,
                                PublisherId=@PublisherId,
                                EditionId=@EditionId,
                                UnitPrice=@UnitPrice,
                                Qty=@Qty,
                                TotalPrice=@TotalPrice,
                                RackNo=@RackNo,
                                IssnNo=@IssnNo,
                                CategoryId=@CategoryId,
                                PurchaseDate=@PurchaseDate
                            WHERE Id=@Id";
                    using (var cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.Add("@BookName", SqlDbType.NVarChar, 200).Value = book.BookName;
                        cmd.Parameters.Add("@BookCode", SqlDbType.NVarChar, 50).Value = book.BookCode;
                        cmd.Parameters.Add("@AuthorId", SqlDbType.Int).Value = book.AuthorId > 0 ? (object)book.AuthorId : DBNull.Value;
                        cmd.Parameters.Add("@PublisherId", SqlDbType.Int).Value = book.PublisherId;
                        cmd.Parameters.Add("@EditionId", SqlDbType.Int).Value = book.EditionId;
                        cmd.Parameters.Add("@UnitPrice", SqlDbType.Decimal).Value = book.UnitPrice;
                        cmd.Parameters.Add("@Qty", SqlDbType.Int).Value = book.Qty;
                        cmd.Parameters.Add("@TotalPrice", SqlDbType.Decimal).Value = book.UnitPrice * book.Qty;
                        cmd.Parameters.Add("@RackNo", SqlDbType.Int).Value = book.RackNo;
                        cmd.Parameters.Add("@IssnNo", SqlDbType.NVarChar, 50).Value = book.IssnNo;
                        cmd.Parameters.Add("@CategoryId", SqlDbType.Int).Value = book.CategoryId;
                        cmd.Parameters.Add("@PurchaseDate", SqlDbType.DateTime).Value = book.PurchaseDate;
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = book.ID;

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            } catch (SqlException ex) {
                MessageBox.Show("Error: " + ex.Message);
                return false;
            }
        }

        public bool DeleteBookInformation(int id) {
            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = "DELETE FROM BookInformation WHERE Id=@id";
                    using (var cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.Add("id", SqlDbType.Int).Value = id;
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            } catch (SqlException ex) {
                MessageBox.Show("Error: " + ex.Message);
                return false;
            }
        }

        public int GetTotalBooks() {
            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = "SELECT COUNT(*) FROM BookInformation";
                    using (var cmd = new SqlCommand(query, conn)) {
                        return (int)cmd.ExecuteScalar();
                    }
                }
            } catch (SqlException ex) {
                MessageBox.Show("Error: " + ex.Message);
                return 0;
            }
        }

        public DataTable GetBookInforDataTableByID(int id) {
            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = "SELECT * FROM BookInformation WHERE Id=@Id";
                    using (var cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd)) {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            return dt;
                        }
                    }
                }
            } catch (SqlException ex) {
                MessageBox.Show("Error: " + ex.Message);
                return null;
            }
        }

        public DataTable GetBookInforDataTableByCode(string bookCode) {
            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = "SELECT * FROM BookInformation WHERE BookCode=@BookCode";
                    using (var cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.Add("@BookCode", SqlDbType.NVarChar, 50).Value = bookCode;
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd)) {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            return dt;
                        }
                    }
                }
            } catch (SqlException ex) {
                MessageBox.Show("Error: " + ex.Message);
                return null;
            }
        }

        public DataTable GetBooksDataTable() {
            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = @"SELECT b.Id, b.BookName, b.BookCode, a.AuthorName, p.PublisherName,
                                    e.EditionName, c.CategoryName, b.UnitPrice, b.Qty, b.TotalPrice,
                                    b.RackNo, b.IssnNo, b.PurchaseDate
                                    FROM BookInformation b
                                    LEFT JOIN Author a ON b.AuthorId = a.Id
                                    LEFT JOIN Publisher p ON b.PublisherId = p.Id
                                    LEFT JOIN Edition e ON b.EditionId = e.Id
                                    LEFT JOIN Category c ON b.CategoryId = c.Id";
                    using (var cmd = new SqlCommand(query, conn)) {
                        var da = new SqlDataAdapter(cmd);
                        var dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            } catch (SqlException ex) {
                MessageBox.Show("Error: " + ex.Message);
                return null;
            }
        }

        public DataTable SearchBooks(string keyword,
                                    DateTime? purchaseDate,
                                    GroupBox groupBoxFilters,
                                    int categoryId = 0) {
            string query = @"SELECT b.Id, b.BookName, b.BookCode, a.AuthorName, p.PublisherName,
                                    e.EditionName, c.CategoryName, b.UnitPrice, b.Qty, b.TotalPrice,
                                    b.RackNo, b.IssnNo, b.PurchaseDate
                                    FROM BookInformation b
                                    LEFT JOIN Author a ON b.AuthorId = a.Id
                                    LEFT JOIN Publisher p ON b.PublisherId = p.Id
                                    LEFT JOIN Edition e ON b.EditionId = e.Id
                                    LEFT JOIN Category c ON b.CategoryId = c.Id
                                    WHERE 1=1";

            // Lấy checkbox được chọn
            foreach (Control control in groupBoxFilters.Controls) {
                if (control is CheckBox cb && cb.Checked) {
                    switch (cb.Name) {
                        case "chkbBookName":
                            query += " AND b.BookName LIKE @keyword";
                            break;

                        case "chkbRackNO":
                            query += " AND b.RackNo LIKE @keyword";
                            break;

                        case "chkbCategory":
                            query += " AND b.CategoryId=@id";
                            break;

                        case "chkbBookCode":
                            query += " AND b.BookCode LIKE @keyword";
                            break;

                        case "chkbISSN":
                            query += " AND b.IssnNo LIKE @keyword";
                            break;

                        case "chkbPurchaseDate":
                            query += " AND b.PurchaseDate=@purchaseDate";
                            break;
                    }
                }
            }

            using (var conn = dbConnect.GetConnection()) {
                using (SqlCommand cmd = new SqlCommand(query, conn)) {
                    if (query.Contains("@keyword"))
                        cmd.Parameters.Add("@keyword", SqlDbType.NVarChar).Value = "%" + keyword + "%";

                    if (query.Contains("@purchaseDate") && purchaseDate.HasValue)
                        cmd.Parameters.Add("@purchaseDate", SqlDbType.Date).Value = purchaseDate.Value.Date;

                    if (query.Contains("@id") && categoryId > 0)
                        cmd.Parameters.Add("@id", SqlDbType.NVarChar).Value = categoryId;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd)) {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }
    }
}
