using LibraryMS.model;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace LibraryMS.dao {
    public interface CategoryDao {
        bool SaveCategory(Category category);

        bool DeleteCategory(int id);

        bool UpdateCategory(Category category);

        int GetTotalCategories();

        DataTable GetCategoriesDataTable();

        Category GetCategoryByID(int id);
    }
}   