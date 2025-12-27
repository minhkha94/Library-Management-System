using LibraryMS.connect;
using LibraryMS.dao;
using LibraryMS.model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace LibraryMS.controller {
    public class EditionControllers : EditionDao {
        private DBConnect dbConnect = new DBConnect();

        // Save Edition
        public bool SaveEdition(Edition edition) {
            if (edition == null || string.IsNullOrEmpty(edition.EditionName))
                return false;

            using (var conn = dbConnect.GetConnection()) {
                string query = "INSERT INTO Edition (EditionName) VALUES (@editionName)";
                using (SqlCommand cmd = new SqlCommand(query, conn)) {
                    cmd.Parameters.Add("@editionName", SqlDbType.NVarChar, 100).Value = edition.EditionName;
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // Update Edition
        public bool UpdateEdition(Edition edition) {
            if (edition == null || edition.ID <= 0 || string.IsNullOrEmpty(edition.EditionName))
                return false;

            using (var conn = dbConnect.GetConnection()) {
                string query = "UPDATE Edition SET EditionName = @editionName WHERE Id = @id";
                using (SqlCommand cmd = new SqlCommand(query, conn)) {
                    cmd.Parameters.Add("@editionName", SqlDbType.NVarChar, 100).Value = edition.EditionName;
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = edition.ID;
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // Delete Edition
        public bool DeleteEdition(int id) {
            if (id <= 0) return false;

            using (var conn = dbConnect.GetConnection()) {
                string query = "DELETE FROM Edition WHERE Id = @id";
                using (SqlCommand cmd = new SqlCommand(query, conn)) {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // Get DataTable for binding
        public DataTable GetEditionsDataTable() {
            DataTable dt = new DataTable();
            using (var conn = dbConnect.GetConnection()) {
                string query = "SELECT Id, EditionName FROM Edition";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataAdapter da = new SqlDataAdapter(cmd)) {
                    da.Fill(dt);
                }
            }
            return dt;
        }
    }
}
