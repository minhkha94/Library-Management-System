using LibraryMS.model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace LibraryMS.dao {
    public interface PublisherDao {
        bool SavePublisher(Publishers publisher);

        bool DeletePublisher(int id);

        bool UpdatePublisher(Publishers publisher);

        DataTable GetPublishersDataTable();

        Publishers GetPublisherByID(int id);
    }
}
