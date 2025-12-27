using LibraryMS.connect;
using LibraryMS.dao;
using LibraryMS.model;
using LibraryMS.util;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Windows.Forms;

namespace LibraryMS.controller {
    public class BookIssueControllers : BookIssueDao {
        private Utils util = new Utils();
        private readonly DBConnect dbConnect = new DBConnect();

        public bool SaveIssueBook(BookIssue bookIssue) {
            if (bookIssue.LibraryMemberId <= 0 || bookIssue.BookId <= 0) return false;

            bookIssue.IssueDate = DateTime.Now;
            bookIssue.ExpireDate = bookIssue.IssueDate.AddDays(15);

            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = @"INSERT INTO BookIssue (BookId, LibraryMemberId, IssueDate, ExpireDate, ReturnDate, Qty, Status) 
                                VALUES (@bookId, @libMemberId, @issueDate, @expireDate, @returnDate, @qty, @status)";
                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.Add("@bookId", SqlDbType.Int).Value = bookIssue.BookId;
                        cmd.Parameters.Add("@libMemberId", SqlDbType.Int).Value = bookIssue.LibraryMemberId;
                        cmd.Parameters.Add("@issueDate", SqlDbType.DateTime).Value = bookIssue.IssueDate;
                        cmd.Parameters.Add("@expireDate", SqlDbType.DateTime).Value = bookIssue.ExpireDate;
                        cmd.Parameters.Add("@returnDate", SqlDbType.DateTime).Value = util.GetDbValue(bookIssue.ReturnDate);
                        cmd.Parameters.Add("@qty", SqlDbType.Int).Value = bookIssue.Qty;
                        cmd.Parameters.Add("@status", SqlDbType.NVarChar, 50).Value = bookIssue.Status;

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            } catch (SqlException ex) {
                MessageBox.Show("Error: " + ex.Message);
                return false;
            }
        }

        public bool DeleteIssueBook(int id) {
            if (id <= 0) return false;

            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = "DELETE FROM BookIssue WHERE Id = @id";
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

        public DataTable GetIssueBookDataTable() {
            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = "SELECT * FROM BookIssue";
                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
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

        public DataTable GetIBBorrow() {
            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = @"SELECT bi.Id, b.BookName, m.MemberName, bi.IssueDate, bi.ExpireDate, bi.ReturnDate, bi.Qty, bi.Status
                                    FROM BookIssue bi 
                                    INNER JOIN BookInformation b ON b.Id = bi.BookId
                                    INNER JOIN LibraryMember m ON m.Id = bi.LibraryMemberId
                                    WHERE Status=@status";
                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.Add("@status", SqlDbType.NVarChar, 30).Value = "Borrowing";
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

        public DataTable GetIssueBookDisplayDataTable() {
            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = @"SELECT bi.Id, b.BookName, m.MemberName, bi.IssueDate, bi.ExpireDate, bi.ReturnDate, bi.Qty, bi.Status
                                    FROM BookIssue bi 
                                    INNER JOIN BookInformation b ON b.Id = bi.BookId
                                    INNER JOIN LibraryMember m ON m.Id = bi.LibraryMemberId";
                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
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

        public DataTable GetIssueBookDataTableByLibMemberId(int id) {
            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = "SELECT * FROM BookIssue WHERE LibraryMemberId = @id";
                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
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

        public bool UpdateExpireDate(int memID, int bookID, DateTime newExpireDate) {
            if (memID <= 0 || bookID <= 0 || newExpireDate == null) return false;

            try {
                using (var conn = dbConnect.GetConnection()) {
                    DateTime expire = DateTime.Now;
                    string selectQuery = "SELECT ExpireDate FROM BookIssue WHERE BookId=@bookID AND LibraryMemberId=@libMemID";
                    using (SqlCommand selectCmd = new SqlCommand(selectQuery, conn)) {
                        selectCmd.Parameters.Add("@bookId", SqlDbType.Int).Value = bookID;
                        selectCmd.Parameters.Add("@libMemID", SqlDbType.Int).Value = memID;
                        object rs = selectCmd.ExecuteScalar();
                        if (rs != null) expire = Convert.ToDateTime(rs);
                        if (newExpireDate < expire) return false;
                    }

                    string updateQuery = @"UPDATE BookIssue SET ExpireDate=@expireDate WHERE BookId=@bookID AND LibraryMemberId=@libMemID";
                    using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn)) {
                        updateCmd.Parameters.Add("@bookId", SqlDbType.Int).Value = bookID;
                        updateCmd.Parameters.Add("@libMemID", SqlDbType.Int).Value = memID;
                        updateCmd.Parameters.Add("@expireDate", SqlDbType.DateTime).Value = newExpireDate;

                        return updateCmd.ExecuteNonQuery() > 0;
                    }
                }
            } catch (SqlException ex) {
                MessageBox.Show("Error: " + ex.Message);
                return false;
            }
        }

        public bool ReturnBook(string msv, string issn) {
            int bookID = 0;
            int memID = 0;
            try {
                using (var conn = dbConnect.GetConnection()) {
                    // Lấy MemberId
                    string selectMQuery = "SELECT Id FROM LibraryMember WHERE MemberCode=@memCode";
                    using (SqlCommand mCmd = new SqlCommand(selectMQuery, conn)) {
                        mCmd.Parameters.Add("@memCode", SqlDbType.NVarChar, 100).Value = msv;
                        var rs = mCmd.ExecuteScalar();
                        if (rs != null) memID = Convert.ToInt32(rs);
                    }

                    // Lấy BookId
                    string selectBQuery = "SELECT Id FROM BookInformation WHERE IssnNo=@issn";
                    using (SqlCommand bCmd = new SqlCommand(selectBQuery, conn)) {
                        bCmd.Parameters.Add("@issn", SqlDbType.NVarChar, 100).Value = issn;
                        var rs = bCmd.ExecuteScalar();
                        if (rs != null) bookID = Convert.ToInt32(rs);
                    }

                    if (memID <= 0 || bookID <= 0) return false;

                    // Update trạng thái trả sách
                    string query = @"UPDATE BookIssue 
                                    SET ReturnDate=@returnDate, Status=@status 
                                    WHERE BookId=@bookId AND LibraryMemberId=@libMemberId AND Status <> 'Return'";

                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.Add("@bookId", SqlDbType.Int).Value = bookID;
                        cmd.Parameters.Add("@libMemberId", SqlDbType.Int).Value = memID;
                        cmd.Parameters.Add("@returnDate", SqlDbType.DateTime).Value = DateTime.Now;
                        cmd.Parameters.Add("@status", SqlDbType.NVarChar, 50).Value = "Return";
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            } catch (SqlException ex) {
                MessageBox.Show("Error: " + ex.Message);
                return false;
            }
        }


        public bool UpdateQtyInBook(int bookId, int currentQty) {
            if (bookId < 0) return false;

            try {
                using (var conn = dbConnect.GetConnection()) {
                    int mainQty = 0;
                    string selectQuery = "SELECT qty FROM BookInformation WHERE Id=@id";
                    using (SqlCommand selectCmd = new SqlCommand(selectQuery, conn)) {
                        selectCmd.Parameters.Add("@id", SqlDbType.Int).Value = bookId;
                        object result = selectCmd.ExecuteScalar();
                        if (result != null) {
                            mainQty = Convert.ToInt32(result);
                        }
                    }

                    int tampQty = mainQty > currentQty ? mainQty - currentQty : 0;

                    if (tampQty > 0) {
                        string updateQuery = "UPDATE BookInformation SET qty=@qty WHERE Id=@id";
                        using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn)) {
                            updateCmd.Parameters.Add("@qty", SqlDbType.Int).Value = tampQty;
                            updateCmd.Parameters.Add("@id", SqlDbType.Int).Value = bookId;
                            return updateCmd.ExecuteNonQuery() > 0;
                        }
                    }

                    return false;
                }
            } catch (SqlException ex) {
                MessageBox.Show("Error: " + ex.Message);
                return false;
            }
        }

        public DataTable GetBookIssueByMemCodeCAndISSN(string msv, string issn) {
            if (string.IsNullOrEmpty(msv) || string.IsNullOrEmpty(issn)) return null;
            int bookID = 0;
            int memID = 0;

            try {
                using (var conn = dbConnect.GetConnection()) {
                    // Lấy BookId
                    string selectBQuery = "SELECT Id FROM BookInformation WHERE IssnNo=@issn";
                    using (SqlCommand selectCmd = new SqlCommand(selectBQuery, conn)) {
                        selectCmd.Parameters.Add("@issn", SqlDbType.NVarChar, 255).Value = issn;
                        object brs = selectCmd.ExecuteScalar();
                        if (brs != null) bookID = Convert.ToInt32(brs);
                    }

                    // Lấy MemberId
                    string selectMQuery = "SELECT Id FROM LibraryMember WHERE MemberCode=@msv";
                    using (SqlCommand selectCmd = new SqlCommand(selectMQuery, conn)) {
                        selectCmd.Parameters.Add("@msv", SqlDbType.NVarChar, 255).Value = msv;
                        object mrs = selectCmd.ExecuteScalar();
                        if (mrs != null) memID = Convert.ToInt32(mrs);
                    }

                    if (bookID <= 0 || memID <= 0) return null;

                    string query = @"SELECT bi.Id, b.BookName, m.MemberName, bi.IssueDate, bi.ExpireDate, 
                                    bi.ReturnDate, bi.Qty, bi.Status
                                    FROM BookIssue bi
                                    INNER JOIN BookInformation b ON b.Id = bi.BookId
                                    INNER JOIN LibraryMember m ON m.Id = bi.LibraryMemberId
                                    WHERE bi.BookId=@bookID AND bi.LibraryMemberId=@memID";

                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.Add("@bookID", SqlDbType.Int).Value = bookID;
                        cmd.Parameters.Add("@memID", SqlDbType.Int).Value = memID;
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


        public DataTable GetBookIssueByID(int id) {
            if (id < 0) return null;
            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = "SELECT * FROM BookIssue WHERE Id=@id";
                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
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

        public DataTable GetBookIssueByIDToReturn(int id) {
            if (id < 0) return null;
            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = @"SELECT bi.Id, b.Id AS BookId, m.Id AS LibraryMemberId, b.IssnNo, m.MemberCode, bi.IssueDate, bi.ExpireDate, bi.ReturnDate, bi.Qty, bi.Status
                                    FROM BookIssue bi 
                                    INNER JOIN BookInformation b ON b.Id = bi.BookId
                                    INNER JOIN LibraryMember m ON m.Id = bi.LibraryMemberId
                                    WHERE bi.Id=@id";
                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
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

        public DataTable GetBookIssueStatistics() {
            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = @"SELECT b.BookName, COUNT(*) AS BorrowCount
                                    FROM BookIssue i
                                    INNER JOIN BookInformation b ON i.BookId = b.Id
                                    WHERE MONTH(i.IssueDate) = MONTH(GETDATE())
                                      AND YEAR(i.IssueDate) = YEAR(GETDATE())
                                    GROUP BY b.BookName
                                    ORDER BY BorrowCount DESC;";
                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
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

        public DataTable GetRecentlyIssueBook() {
            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = @"SELECT TOP 10 
                                    m.MemberName,
                                    b.BookName,
                                    i.IssueDate AS TransactionDate
                                FROM BookIssue i
                                INNER JOIN BookInformation b ON i.BookId = b.Id
                                INNER JOIN LibraryMember m ON i.LibraryMemberId = m.Id
                                ORDER BY TransactionDate DESC;";
                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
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

        public int CountExpiredBooks() {
            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = @"SELECT COUNT(*) FROM BookIssue 
                                    WHERE ExpireDate > GETDATE() 
                                    AND (ReturnDate IS NULL OR ReturnDate > ExpireDate)
                                    AND Status = 'Borrowing';";
                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        return (int)cmd.ExecuteScalar();
                    }
                }
            } catch (SqlException ex) {
                MessageBox.Show("Error: " + ex.Message);
                return 0;
            }
        }

        public int CountIssuedBooks() {
            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = @"SELECT COUNT(*) FROM BookIssue 
                                    WHERE MONTH(IssueDate) = MONTH(GETDATE())
                                    AND YEAR(IssueDate) = YEAR(GETDATE());";
                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        return (int)cmd.ExecuteScalar();
                    }
                }
            } catch (SqlException ex) {
                MessageBox.Show("Error: " + ex.Message);
                return 0;
            }
        }

        public DataTable GetBookIssueStatisticsByMonth(int month, int year) {
            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = @"SELECT b.BookName, COUNT(*) AS BorrowCount
                                    FROM BookIssue i
                                    INNER JOIN BookInformation b ON i.BookId = b.Id
                                    WHERE MONTH(i.IssueDate) = @Month
                                      AND YEAR(i.IssueDate) = @Year
                                    GROUP BY b.BookName
                                    ORDER BY BorrowCount DESC;";
                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.Add("@Month", SqlDbType.Int).Value = month;
                        cmd.Parameters.Add("@Year", SqlDbType.Int).Value = year;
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

        public int CountIssuedBooksByMonth(int month, int year) {
            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = @"SELECT COUNT(*) FROM BookIssue 
                                    WHERE MONTH(IssueDate) = @Month
                                    AND YEAR(IssueDate) = @Year;";
                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.Add("@Month", SqlDbType.Int).Value = month;
                        cmd.Parameters.Add("@Year", SqlDbType.Int).Value = year;
                        return (int)cmd.ExecuteScalar();
                    }
                }
            } catch (SqlException ex) {
                MessageBox.Show("Error: " + ex.Message);
                return 0;
            }
        }
    }
}
