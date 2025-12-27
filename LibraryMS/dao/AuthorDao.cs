using LibraryMS.model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryMS.dao {
    public interface AuthorDao {

        bool SaveAuthorInformation(Authors author);

        bool DeleteAuthorInformation(int id);

        bool UpdateAuthorInformation(Authors author);

        DataTable GetAuthorByID(int authorID);

        DataTable GetAuthors();
    }
}
