using LibraryMS.connect;
using LibraryMS.dao;
using LibraryMS.model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryMS.controller {
    public class BookReceiveControllers : BookReceiveDao {
        private DBConnect dbConnect = new DBConnect();

        public bool SaveBookRecive(BookReceive bookRecive) {
            using (var conn = dbConnect.GetConnection()) {
                if (bookRecive.LibMemberId <= 0) return false;

                string query = @"INSERT INTO BookReceive (BookId, LibraryMemberId, SubmitDate, Qty, SubmitBy) 
                                VALUES (@bookId, @libMemberId, @submitDate, @qty, @submitBy)";

                using (SqlCommand cmd = new SqlCommand(query, conn)) {
                    cmd.Parameters.Add("@bookId", SqlDbType.Int).Value = bookRecive.BookId;
                    cmd.Parameters.Add("@libMemberId", SqlDbType.Int).Value = bookRecive.LibMemberId;
                    cmd.Parameters.Add("@submitDate", SqlDbType.DateTime).Value = bookRecive.SubmitDate;
                    cmd.Parameters.Add("@qty", SqlDbType.Int).Value = bookRecive.Qty;
                    cmd.Parameters.Add("@submitBy", SqlDbType.NVarChar, 100).Value = bookRecive.SubmitBy;

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool DeleteBookRecive(int id) {
            if (id <= 0) return false;

            using (var conn = dbConnect.GetConnection()) {
                string query = "DELETE FROM BookReceive WHERE Id = @id";

                using (SqlCommand cmd = new SqlCommand(query, conn)) {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public int GetTotalBookReciveCount() {
            using (var conn = dbConnect.GetConnection()) {
                string query = "SELECT COUNT(*) FROM BookReceive WHERE MONTH(SubmitDate) = MONTH(GETDATE()) AND YEAR(SubmitDate) = YEAR(GETDATE())";
                using (SqlCommand cmd = new SqlCommand(query, conn)) {
                    object result = cmd.ExecuteScalar();
                    return (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;
                }
            }
        }

        public DataTable GetRecentlyReceiveBook() {
            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = @"SELECT TOP 10 
                                        m.MemberName,
                                        b.BookName,
                                        r.SubmitDate AS TransactionDate
                                    FROM BookReceive r
                                    INNER JOIN BookInformation b ON r.BookId = b.Id
                                    INNER JOIN LibraryMember m ON r.LibraryMemberId = m.Id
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

        public DataTable GetBookRecivesDataTable() {
            using (var conn = dbConnect.GetConnection()) {
                string query = "SELECT * FROM BookReceive";

                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn)) {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }

        public DataTable GetBookRecivesDiaplayDataTable() {
            using (var conn = dbConnect.GetConnection()) {
                string query = @"SELECT bc.Id, b.BookName, m.MemberName, bc.SubmitDate, bc.Qty, bc.SubmitBy
                                FROM BookReceive bc 
                                INNER JOIN BookInformation b ON b.Id = bc.BookId
                                INNER JOIN LibraryMember m ON m.Id = bc.LibraryMemberId";
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn)) {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }

        public bool UpdateQtyInBookReciveTable(int bookId, int currentQty) {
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

                    int tampQty = mainQty + currentQty;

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
    }
}
