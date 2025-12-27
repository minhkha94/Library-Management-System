using LibraryMS.model;
using System.Collections.Generic;
using System.Data;

namespace LibraryMS.dao {
    public interface EditionDao {
        bool SaveEdition(Edition edition);

        bool UpdateEdition(Edition edition);

        bool DeleteEdition(int id);

        DataTable GetEditionsDataTable();
    }
}
