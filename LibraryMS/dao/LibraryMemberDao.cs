using LibraryMS.model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryMS.dao {
    public interface LibraryMemberDao {
        bool SaveLibraryMemberInformation(LibraryMember libraryMember);

        bool UpdateLibraryMemberInformation(LibraryMember libraryMember);

        bool DeleteLibraryMemberInformation(int id);

        int GetTotalLibraryMembers();

        DataTable GetAllLibMemDataTable();

        DataTable GetAllLibMemDisplayDataTable();

        DataTable GetLibMemByIDDataTable(int id);
    }
}
