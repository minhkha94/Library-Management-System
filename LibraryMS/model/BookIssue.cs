using System;

namespace LibraryMS.model {
    public class BookIssue {
        private int id;
        private int bookId;
        private int libraryMemberId;
        private DateTime issueDate;
        private DateTime expireDate;
        private DateTime? returnDate;
        private int qty;
        private string status;

        public BookIssue() {
        }

        public BookIssue(int bookId, int libraryMemberId, DateTime issueDate, DateTime expireDate, DateTime? returnDate, int qty, string status) {
            this.bookId = bookId;
            this.libraryMemberId = libraryMemberId;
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

        public int BookId {
            get { return bookId; }
            set { bookId = value; }
        }

        public int LibraryMemberId {
            get { return libraryMemberId; }
            set { libraryMemberId = value; }
        }

        public DateTime IssueDate {
            get { return issueDate; }
            set { issueDate = value; }
        }

        public DateTime ExpireDate {
            get { return expireDate; }
            set { expireDate = value; }
        }

        public DateTime? ReturnDate {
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
