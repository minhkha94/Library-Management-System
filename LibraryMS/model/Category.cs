using System;

namespace LibraryMS.model
{
    public class Category {
        private int id;
        private string categoryName;

        public Category(){
        }

        public Category(string categoryName){
            this.categoryName = categoryName;
        }

        public int ID {
            get { return id; }
            set { id = value; }
        }

        public string CategoryName {
            get { return categoryName; }
            set { categoryName = value; }
        }
    }
}
