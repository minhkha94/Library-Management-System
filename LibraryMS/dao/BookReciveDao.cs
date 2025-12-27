using LibraryMS.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryMS.dao {
    public interface BookReciveDao {
        void SaveBookRecive(BookRecive bookRecive);

        void DeleteBookRecive(int id);

        List<BookRecive> GetBookReciveList();

        void UpdateQtyInBookReciveTable(String bookId, int currentQty);
    }
}
