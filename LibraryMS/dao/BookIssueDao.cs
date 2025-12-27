using LibraryMS.model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryMS.dao {
    public interface BookIssueDao {
        bool SaveIssueBook(BookIssue bookIssue);

        bool DeleteIssueBook(int id);

        DataTable GetIssueBookDataTable();

        DataTable GetIssueBookDisplayDataTable();

        DataTable GetIssueBookDataTableByLibMemberId(int id);

        DataTable GetIBBorrow();

        bool UpdateQtyInBook(int bookID, int currentQty);

        bool ReturnBook(string msv, string issn);

        DataTable GetBookIssueByMemCodeCAndISSN(string msv, string issn);

        DataTable GetBookIssueByID(int id);

        DataTable GetBookIssueByIDToReturn(int id);

        DataTable GetBookIssueStatistics();

        DataTable GetRecentlyIssueBook();

        int CountExpiredBooks();

        int CountIssuedBooks();

        DataTable GetBookIssueStatisticsByMonth(int month, int year);

        int CountIssuedBooksByMonth(int month, int year);
    }
}
