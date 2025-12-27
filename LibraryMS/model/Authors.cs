using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryMS.model {
    public class Authors {
        private int id;
        private string authorName;
        private DateTime? dob;
        private DateTime? dod;
        private string about;

        public Authors() {
        }

        public Authors(int id, string authorName, DateTime? dob, DateTime? dod, string about) {
            this.authorName = authorName;
            this.dob = dob;
            this.dod = dod;
            this.about = about;
        }

        public int ID {
            get { return id; }
            set { id = value; } 
        }

        public string AuthorName {
            get { return authorName; }
            set { authorName = value; }
        }

        public DateTime? DOB {
            get { return dob; }
            set { dob = value; }
        }

        public DateTime? DOD {
            get { return dod; }
            set { dod = value; }
        }

        public string About {
            get { return about; }
            set { about = value; }
        }
    }
}
