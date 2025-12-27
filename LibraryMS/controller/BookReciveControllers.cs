using LibraryMS.connect;
using LibraryMS.dao;
using LibraryMS.model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryMS.controller {
    public class BookReciveControllers : BookReciveDao {
        private SqlConnection conn;

        public BookReciveControllers() {
            this.conn = new DBConnect().GetConnection();
        }

        public void SaveBookRecive(BookRecive bookRecive) {
            try {
                if (bookRecive.LibMemberId > 0) {
                    string query = "INSERT INTO BookRecive (BookId, LibraryMemberId, SubmitDate, Qty, SubmitBy) " +
                                    "VALUES (@bookId, @libMemberId, @submitDate, @qty, @submitBy)";

                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.AddWithValue("@bookId", bookRecive.BookId);
                        cmd.Parameters.AddWithValue("@libMemberId", bookRecive.LibMemberId);
                        cmd.Parameters.AddWithValue("@submitDate", bookRecive.SubmitDate);
                        cmd.Parameters.AddWithValue("@qty", bookRecive.Qty);
                        cmd.Parameters.AddWithValue("@submitBy", bookRecive.SubmitBy);

                        cmd.ExecuteNonQuery();
                    }
                }
            } catch (Exception ex) {
                MessageBox.Show("Error Save Book Recive: " + ex.Message);
            }
        }

        public void DeleteBookRecive(int id) {
            try {
                if (id > 0) {
                    string query = "DELETE FROM BookRecive WHERE Id = @id";

                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
            } catch (Exception ex) {
                MessageBox.Show("Error Delete Recive Book: " + ex.Message);
            }
        }

        public List<BookRecive> GetBookReciveList() {
            List<BookRecive> list = new List<BookRecive>();

            try {
                string query = "SELECT * FROM BookRecive";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader()) {
                    while (reader.Read()) {
                        BookRecive bookRecive = new BookRecive {
                            Id = reader.GetInt32(0),
                            BookId = reader.GetString(1),
                            LibMemberId = reader.GetInt32(2),
                            SubmitDate = reader.IsDBNull(3) ? DateTime.MinValue : reader.GetDateTime(3),
                            Qty = reader.GetInt32(4),
                            SubmitBy = reader.GetString(5)
                        };

                        list.Add(bookRecive);
                    }
                }
            } catch (Exception ex) {
                MessageBox.Show("Error Get Book Receive List: " + ex.Message);
            }

            return list;
        }

        public void UpdateQtyInBookReciveTable(string bookId, int currentQty) {
            int mainQty = 0;

            try {
                if (!string.IsNullOrEmpty(bookId)) {
                    string selectQuery = "SELECT qty FROM BookInformation WHERE BookCode = @bookId";

                    using (SqlCommand selectCmd = new SqlCommand(selectQuery, conn)) {
                        selectCmd.Parameters.AddWithValue("@bookId", bookId);

                        object result = selectCmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value) {
                            mainQty = Convert.ToInt32(result);
                        }
                    }

                    if (currentQty != 0) {
                        string updateQuery = "UPDATE BookInformation SET Qty = @newQty WHERE BookCode = @bookId";

                        using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn)) {
                            updateCmd.Parameters.AddWithValue("@newQty", mainQty + currentQty);
                            updateCmd.Parameters.AddWithValue("@bookId", bookId);

                            updateCmd.ExecuteNonQuery();
                        }
                    }
                }
            } catch (Exception ex) {
                MessageBox.Show("Error Update Quantity In Book Receive Table: " + ex.Message);
            }

        }
    }
}
