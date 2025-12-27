using LibraryMS.model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace LibraryMS.dao {
    public interface LibrarianDao {

        bool CheckLogin(string userName, string password);

        bool IsActive(string userName);

        bool SaveLibrarianInformation(Librarian librarian);

        bool UpdateLibrarianInformation(Librarian librarian);

        bool DeleteLibrarianInformation(int id);

        Librarian SearchLibrarianAccountByCode(string staffCode);

        Librarian GetLibrarianByUsername(string username);

        DataTable GetLibrariansDataTable();

        DataTable GetLibrarianDisplayDataTable();

        DataTable GetLibrarianDataTableByID(int id);

        bool ValidateUsername(string username);

        bool ValidatePassword(string password);

        bool ValidateUserCredentials(string username, string password);
    }
}
