using LibraryMS.model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace LibraryMS.dao {
    public interface BookInformationDao {

        bool SaveBookInformation(BookInformation bookInformation);

        bool UpdateBookInformation(BookInformation bookInformation);

        bool DeleteBookInformation(int id);

        int GetTotalBooks();

        DataTable GetBookInforDataTableByCode(string bookCode);

        DataTable GetBookInforDataTableByID(int id);

        DataTable GetBooksDataTable();

        DataTable SearchBooks(string keyword, DateTime? purchaseDate, GroupBox groupBoxFilters, int categoryId = 0);
    }
}
