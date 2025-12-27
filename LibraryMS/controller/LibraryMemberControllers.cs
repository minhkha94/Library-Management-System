using LibraryMS.connect;
using LibraryMS.dao;
using LibraryMS.model;
using LibraryMS.subModel;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Windows.Forms;

namespace LibraryMS.controller {
    public class LibraryMemberControllers : LibraryMemberDao {
        private readonly DBConnect dBConnect = new DBConnect();

        public bool SaveLibraryMemberInformation(LibraryMember libraryMember) {
            if (libraryMember == null || string.IsNullOrWhiteSpace(libraryMember.MName)) return false;

            try {
                using (var conn = dBConnect.GetConnection()) {
                    string query = @"INSERT INTO LibraryMember 
                                    (MemberName, MemberCode, phone, email, Detail, Division, Ward, Province, Report) 
                                    VALUES (@mName, @mCode, @phone, @email, @detail, @division, @ward, @province, 'GOOD')";

                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.Add("@mName", SqlDbType.NVarChar, 255).Value = libraryMember.MName;
                        cmd.Parameters.Add("@mCode", SqlDbType.NVarChar, 255).Value = libraryMember.MCode;
                        cmd.Parameters.Add("@phone", SqlDbType.NVarChar, 255).Value = libraryMember.ContactInfo.Phone;
                        cmd.Parameters.Add("@email", SqlDbType.NVarChar, 255).Value = libraryMember.ContactInfo.Email;
                        cmd.Parameters.Add("@detail", SqlDbType.NVarChar, 255).Value = libraryMember.AddressInfo.Detail;
                        cmd.Parameters.Add("@division", SqlDbType.NVarChar, 255).Value = libraryMember.AddressInfo.Division;
                        cmd.Parameters.Add("@ward", SqlDbType.NVarChar, 255).Value = libraryMember.AddressInfo.Ward;
                        cmd.Parameters.Add("@province", SqlDbType.NVarChar, 255).Value = libraryMember.AddressInfo.Province;

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            } catch (SqlException ex) {
                MessageBox.Show("Error: " + ex.Message);
                return false;
            }
        }

        public bool UpdateLibraryMemberInformation(LibraryMember libraryMember) {
            if (string.IsNullOrEmpty(libraryMember.MName) || libraryMember.MID <= 0)
                return false;

            try {
                using (var conn = dBConnect.GetConnection()) {
                    string query = @"UPDATE LibraryMember
                            SET MemberName = @mName,
                                MemberCode = @mCode,
                                Phone = @phone,
                                Email = @email,
                                Detail = @detail,
                                Division = @division,
                                Ward = @ward,
                                Province = @province,
                                Report = @report
                            WHERE Id = @id";

                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.Add("@mName", SqlDbType.NVarChar).Value = libraryMember.MName;
                        cmd.Parameters.Add("@mCode", SqlDbType.NVarChar).Value = libraryMember.MCode;
                        cmd.Parameters.Add("@phone", SqlDbType.NVarChar).Value = libraryMember.ContactInfo.Phone;
                        cmd.Parameters.Add("@email", SqlDbType.NVarChar).Value = libraryMember.ContactInfo.Email;
                        cmd.Parameters.Add("@detail", SqlDbType.NVarChar).Value = libraryMember.AddressInfo.Detail;
                        cmd.Parameters.Add("@division", SqlDbType.NVarChar).Value = libraryMember.AddressInfo.Division;
                        cmd.Parameters.Add("@ward", SqlDbType.NVarChar).Value = libraryMember.AddressInfo.Ward;
                        cmd.Parameters.Add("@province", SqlDbType.NVarChar).Value = libraryMember.AddressInfo.Province;
                        cmd.Parameters.Add("@report", SqlDbType.NVarChar).Value = libraryMember.Report;
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = libraryMember.MID;

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            } catch (SqlException ex) {
                MessageBox.Show("Error: " + ex.Message);
                return false;
            }
        }

        public bool DeleteLibraryMemberInformation(int id) {
            if (id <= 0) return false;

            try {
                using (var conn = dBConnect.GetConnection()) {
                    string query = "DELETE FROM LibraryMember WHERE Id=@id";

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

        public int GetTotalLibraryMembers() {
            try {
                using (var conn = dBConnect.GetConnection()) {
                    string query = "SELECT COUNT(*) FROM LibraryMember";
                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        return (int)cmd.ExecuteScalar();
                    }
                }
            } catch (SqlException ex) {
                MessageBox.Show("Error: " + ex.Message);
                return 0;
            }
        }

        public DataTable GetAllLibMemDataTable() {
            try {
                using (var conn = dBConnect.GetConnection()) {
                    string query = "SELECT * FROM LibraryMember";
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

        public DataTable GetAllLibMemDisplayDataTable() {
            try {
                using (var conn = dBConnect.GetConnection()) {
                    string query = @"SELECT Id, MemberName, MemberCode, Phone, Email, (Detail + ', ' + Division + ', ' + Ward + ', ' + Province) AS Address, Report 
                                FROM LibraryMember";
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

        public DataTable GetLibMemByIDDataTable(int id) {
            try {
                using (var conn = dBConnect.GetConnection()) {
                    string query = @"SELECT * FROM LibraryMember WHERE Id=@id";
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
    }
}
