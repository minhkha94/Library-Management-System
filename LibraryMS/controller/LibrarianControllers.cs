using LibraryMS.connect;
using LibraryMS.dao;
using LibraryMS.model;
using LibraryMS.subModel;
using LibraryMS.util;
using LibraryMS.view;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using BCrypt.Net;

namespace LibraryMS.controller {
    public class LibrarianControllers : LibrarianDao {
        private Utils util = new Utils();
        private readonly DBConnect dbConnect = new DBConnect();

        public bool CheckLogin(string userName, string password) {
            if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(password)) return false;
            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = "SELECT LibPassword FROM Librarian WHERE UserName=@username";
                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.Add("@username", SqlDbType.NVarChar, 50).Value = userName;

                        using (SqlDataReader reader = cmd.ExecuteReader()) {
                            if (reader.Read()) {
                                string dbPassword = reader.GetString(0); // hash đã lưu

                                // So sánh password người dùng nhập với hash trong DB
                                bool isPasswordCorrect = BCrypt.Net.BCrypt.Verify(password, dbPassword);

                                return isPasswordCorrect;
                            }
                        }
                    }
                }
                return false;
            } catch (SqlException ex) {
                MessageBox.Show("Error: " + ex.Message);
                return false;
            }
        }


        public bool IsActive(string userName) {
            if (string.IsNullOrEmpty(userName)) return false;
            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = "SELECT Status FROM Librarian WHERE UserName=@username";
                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.Add("@username", SqlDbType.NVarChar, 50).Value = userName;

                        using (SqlDataReader reader = cmd.ExecuteReader()) {
                            if (reader.Read()) {
                                string dbStatus = reader.GetString(0).Trim().ToUpper();
                                bool isActive = dbStatus.Equals("ACTIVE");

                                if (isActive) return true;
                            }
                        }
                    }
                }
                return false;
            } catch (SqlException ex) {
                MessageBox.Show("Error: " + ex.Message);
                return false;
            }
        }

        public bool SaveLibrarianInformation(Librarian librarian) {
            if (librarian == null) return false;

            if (ValidateUserCredentials(librarian.Username, librarian.Password) == false) return false;

            if (string.IsNullOrWhiteSpace(librarian.Name)) return false;

            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = @"INSERT INTO Librarian 
                            (LibName, StaffCode, Phone, Email, Detail, Division, Ward, Province, Shift, Username, LibPassword, Status)
                            VALUES 
                            (@name, @staffCode, @phone, @email, @detail, @division, @ward, @province, @shift, @username, @password, @status)";

                    string hashPass = BCrypt.Net.BCrypt.HashPassword(librarian.Password);

                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = librarian.Name;
                        cmd.Parameters.Add("@staffCode", SqlDbType.NVarChar, 30).Value = librarian.StaffCode;
                        cmd.Parameters.Add("@phone", SqlDbType.NVarChar, 15).Value = librarian.ContactInfo.Phone ?? "";
                        cmd.Parameters.Add("@email", SqlDbType.NVarChar, 100).Value = librarian.ContactInfo.Email ?? "";
                        cmd.Parameters.Add("@detail", SqlDbType.NVarChar, 255).Value = librarian.AddressInfo.Detail ?? "";
                        cmd.Parameters.Add("@division", SqlDbType.NVarChar, 50).Value = librarian.AddressInfo.Division ?? "";
                        cmd.Parameters.Add("@ward", SqlDbType.NVarChar, 50).Value = librarian.AddressInfo.Ward ?? "";
                        cmd.Parameters.Add("@province", SqlDbType.NVarChar, 50).Value = librarian.AddressInfo.Province ?? "";
                        cmd.Parameters.Add("@shift", SqlDbType.NVarChar, 20).Value = librarian.Shift ?? "";
                        cmd.Parameters.Add("@username", SqlDbType.NVarChar, 50).Value = librarian.Username;
                        cmd.Parameters.Add("@password", SqlDbType.NVarChar, 255).Value = hashPass;
                        cmd.Parameters.Add("@status", SqlDbType.NVarChar, 20).Value = librarian.Status ?? "";

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            } catch (SqlException ex) {
                MessageBox.Show("Error: " + ex.Message);
                return false;
            }
        }

        public bool UpdateLibrarianInformation(Librarian librarian) {
            if (librarian == null) return false;

            if (string.IsNullOrWhiteSpace(librarian.Name)) {
                return false;
            }

            if (ValidateUserCredentials(librarian.Username, librarian.Password) == false) {
                return false;
            }

            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = @"UPDATE Librarian
                                    SET LibName = @name,
                                        StaffCode = @staffCode,
                                        Phone = @phone,
                                        Email = @email,
                                        Detail = @detail,
                                        Division = @division,
                                        Ward = @ward,
                                        Province = @province,
                                        Shift = @shift,
                                        Username = @username,
                                        LibPassword = @password,
                                        Status = @status
                                    WHERE Id = @id";

                    string hashPass = BCrypt.Net.BCrypt.HashPassword(librarian.Password);

                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = librarian.Name;
                        cmd.Parameters.Add("@staffCode", SqlDbType.NVarChar, 30).Value = librarian.StaffCode;
                        cmd.Parameters.Add("@phone", SqlDbType.NVarChar, 15).Value = librarian.ContactInfo.Phone ?? "";
                        cmd.Parameters.Add("@email", SqlDbType.NVarChar, 100).Value = librarian.ContactInfo.Email ?? "";
                        cmd.Parameters.Add("@detail", SqlDbType.NVarChar, 255).Value = librarian.AddressInfo.Detail ?? "";
                        cmd.Parameters.Add("@division", SqlDbType.NVarChar, 50).Value = librarian.AddressInfo.Division ?? "";
                        cmd.Parameters.Add("@ward", SqlDbType.NVarChar, 50).Value = librarian.AddressInfo.Ward ?? "";
                        cmd.Parameters.Add("@province", SqlDbType.NVarChar, 50).Value = librarian.AddressInfo.Province ?? "";
                        cmd.Parameters.Add("@shift", SqlDbType.NVarChar, 20).Value = librarian.Shift ?? "";
                        cmd.Parameters.Add("@username", SqlDbType.NVarChar, 50).Value = librarian.Username;
                        cmd.Parameters.Add("@password", SqlDbType.NVarChar, 255).Value = hashPass;
                        cmd.Parameters.Add("@status", SqlDbType.NVarChar, 20).Value = librarian.Status ?? "";
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = librarian.ID;

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            } catch (SqlException ex) {
                MessageBox.Show("Error: " + ex.Message);
                return false;
            }
        }

        public bool DeleteLibrarianInformation(int id) {
            if (id < 0) return false;
            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = "DELETE FROM Librarian WHERE id=@id";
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

        public bool InactivateLibrarianAccount(int id) {
            if (id < 0) return false;
            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = "UPDATE Librarian SET Status='INACTIVE' WHERE id=@id";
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

        // Search by StaffCode
        public Librarian SearchLibrarianAccountByCode(string staffCode) {
            try {
                Librarian librarian = null;

                using (var conn = dbConnect.GetConnection()) {
                    string query = "SELECT * FROM Librarian WHERE StaffCode=@codeNo";
                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.Add("@codeNo", SqlDbType.NVarChar, 255).Value = staffCode;

                        using (SqlDataReader reader = cmd.ExecuteReader()) {
                            if (reader.Read()) {
                                librarian = new Librarian {
                                    ID = reader.GetInt32(0),
                                    Name = reader.IsDBNull(1) ? null : reader.GetString(1),
                                    StaffCode = reader.GetString(2),
                                    ContactInfo = new ContactInfo {
                                        Phone = reader.GetString(3) ?? "",
                                        Email = reader.GetString(4) ?? ""
                                    },
                                    AddressInfo = new AddressInfo {
                                        Detail = reader.GetString(5) ?? "",
                                        Division = reader.GetString(6) ?? "",
                                        Ward = reader.GetString(7) ?? "",
                                        Province = reader.GetString(8) ?? ""
                                    },
                                    Shift = reader.GetString(9),
                                    Username = reader.GetString(10),
                                    Password = reader.GetString(11),
                                    Status = reader.GetString(12)
                                };
                            }
                        }
                    }
                }

                return librarian;
            } catch (SqlException ex) {
                MessageBox.Show("Error: " + ex.Message);
                return null;
            }
        }

        // Search by Uusername
        public Librarian GetLibrarianByUsername(string username) {
            try {
                Librarian lib = new Librarian(); ;
                using (var conn = dbConnect.GetConnection()) {
                    string query = "SELECT * FROM Librarian WHERE UserName=@username";
                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.Add("@username", SqlDbType.NVarChar, 255).Value = username;

                        using (SqlDataReader reader = cmd.ExecuteReader()) {
                            if (reader.Read()) {
                                lib.ID = reader.GetInt32(0);
                                lib.Name = reader.IsDBNull(1) ? null : reader.GetString(1);
                                lib.StaffCode = reader.GetString(2);
                                lib.ContactInfo = new ContactInfo {
                                    Phone = reader.GetString(3) ?? "",
                                    Email = reader.GetString(4) ?? ""
                                };
                                lib.AddressInfo = new AddressInfo {
                                    Detail = reader.GetString(5) ?? "",
                                    Division = reader.GetString(6) ?? "",
                                    Ward = reader.GetString(7) ?? "",
                                    Province = reader.GetString(8) ?? "",
                                };
                                lib.Shift = reader.GetString(9);
                                lib.Username = reader.GetString(10);
                                lib.Password = reader.GetString(11);
                                lib.Status = reader.GetString(12);
                            }
                        }
                    }
                }

                return lib;
            } catch (SqlException ex) {
                MessageBox.Show("Error: " + ex.Message);
                return null;
            }
        }

        public DataTable GetLibrariansDataTable() {
            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = @"SELECT * FROM Librarian";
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


        public DataTable GetLibrarianDisplayDataTable() {
            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = @"SELECT Id,
                                        LibName,
                                        StaffCode,
                                        Phone,
                                        Email,
                                        CONCAT(Detail, ', ', Division, ', ', Ward, ', ', Province) AS Address,
                                        Shift,
                                        UserName,
                                        Status
                                FROM Librarian;";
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

        public DataTable GetLibrarianDataTableByID(int id) {
            try {
                using (var conn = dbConnect.GetConnection()) {
                    string query = @"SELECT * FROM Librarian WHERE Id=@id";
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

        // Validation cho Username
        public bool ValidateUsername(string username) {
            if (string.IsNullOrWhiteSpace(username)) {
                MessageBox.Show("Username không được để trống");
                return false;
            }

            // Kiểm tra độ dài (3-20 ký tự)
            if (username.Length < 3 || username.Length > 20) {
                MessageBox.Show("Username phải có độ dài từ 3-20 ký tự");
                return false;
            }

            // Kiểm tra ký tự hợp lệ (chỉ chữ cái, số, dấu gạch dưới, dấu gạch ngang)
            if (!Regex.IsMatch(username, @"^[a-zA-Z0-9_-]+$")) {
                MessageBox.Show("Username chỉ được chứa chữ cái, số, dấu gạch dưới (_) và dấu gạch ngang (-)");
                return false;
            }

            // Kiểm tra không bắt đầu bằng số hoặc ký tự đặc biệt
            if (!Regex.IsMatch(username, @"^[a-zA-Z]")) {
                MessageBox.Show("Username phải bắt đầu bằng chữ cái");
                return false;
            }

            return true;
        }

        // Validation cho Password
        public bool ValidatePassword(string password) {
            if (string.IsNullOrWhiteSpace(password)) {
                MessageBox.Show("Password không được để trống");
                return false;
            }

            // Kiểm tra độ dài tối thiểu (8 ký tự)
            if (password.Length < 8) {
                MessageBox.Show("Password phải có ít nhất 8 ký tự");
                return false;
            }

            // Kiểm tra độ dài tối đa (50 ký tự)
            if (password.Length > 50) {
                MessageBox.Show("Password không được vượt quá 50 ký tự");
                return false;
            }

            // Kiểm tra có ít nhất 1 chữ thường
            if (!Regex.IsMatch(password, @"[a-z]")) {
                MessageBox.Show("Password phải chứa ít nhất 1 chữ cái thường");
                return false;
            }

            // Kiểm tra có ít nhất 1 chữ hoa
            if (!Regex.IsMatch(password, @"[A-Z]")) {
                MessageBox.Show("Password phải chứa ít nhất 1 chữ cái in hoa");
                return false;
            }

            // Kiểm tra có ít nhất 1 số
            if (!Regex.IsMatch(password, @"[0-9]")) {
                MessageBox.Show("Password phải chứa ít nhất 1 chữ số");
                return false;
            }

            // Kiểm tra có ít nhất 1 ký tự đặc biệt
            if (!Regex.IsMatch(password, @"[!@#$%^&*()_+\-=\[\]{};':""\\|,.<>\/?]")) {
                MessageBox.Show("Password phải chứa ít nhất 1 ký tự đặc biệt");
                return false;
            }

            // Kiểm tra không chứa khoảng trắng
            if (password.Contains(" ")) {
                MessageBox.Show("Password không được chứa khoảng trắng");
                return false;
            }

            return true;
        }

        // Validation kết hợp username và password
        public bool ValidateUserCredentials(string username, string password) {
            if (!string.IsNullOrWhiteSpace(username) && !string.IsNullOrWhiteSpace(password)) {
                bool usernameResult = ValidateUsername(username);
                bool passwordResult = ValidatePassword(password);
                if (!usernameResult || !passwordResult) {
                    return false;
                }
                if (password.ToLower().Contains(username.ToLower())) {
                    MessageBox.Show("Password không được chứa username");
                    return false;
                }
                return true;
            }
            return false;
        }
    }
}
