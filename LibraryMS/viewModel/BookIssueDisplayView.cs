using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryMS.model {
    public class BookIssueDisplayView {
        private int id;
        private string bookName;
        private string libraryMemberName;
        private DateTime issueDate;
        private DateTime expireDate;
        private DateTime returnDate;
        private int qty;
        private string status;

        public BookIssueDisplayView() {
        }

        public BookIssueDisplayView(int id, string bookName, string libraryMemberName, DateTime issueDate, DateTime expireDate, DateTime returnDate, int qty, string status) {
            this.id = id;
            this.bookName = bookName;
            this.libraryMemberName = libraryMemberName;
            this.issueDate = issueDate;
            this.expireDate = expireDate;
            this.returnDate = returnDate;
            this.qty = qty;
            this.status = status;
        }

        public int ID {
            get { return id; }
            set { id = value; }
        }

        public string BookName {
            get { return bookName; }
            set { bookName = value; }
        }

        public string LibraryMemberName {
            get { return libraryMemberName; }
            set { libraryMemberName = value; }
        }

        public DateTime IssueDate {
            get { return issueDate; }
            set { issueDate = value; }
        }

        public DateTime ExpireDate {
            get { return expireDate; }
            set { expireDate = value; }
        }

        public DateTime ReturnDate {
            get { return returnDate; }
            set { returnDate = value; }
        }

        public int Qty {
            get { return qty; }
            set { qty = value; }
        }

        public string Status {
            get { return status; }
            set { status = value; }
        }
    }
}
