using LibraryMS.model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryMS.dao {
    public interface BookReceiveDao {
        bool SaveBookRecive(BookReceive bookRecive);

        bool DeleteBookRecive(int id);

        int GetTotalBookReciveCount();

        DataTable GetRecentlyReceiveBook();

        DataTable GetBookRecivesDataTable();

        DataTable GetBookRecivesDiaplayDataTable();

        bool UpdateQtyInBookReciveTable(int bookID, int currentQty);
    }
}
