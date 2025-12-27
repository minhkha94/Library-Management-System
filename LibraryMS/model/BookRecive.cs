using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryMS.model {
    public class BookRecive {
        private int id;
        private string bookId;
        private int libMemberId;
        private DateTime submitDate;
        private int qty;
        private string submitBy;

        public BookRecive() {
        }

        public BookRecive(string bookId, int libMemberId, DateTime submitDate, int qty, string submitBy) {
            this.bookId = bookId;
            this.libMemberId = libMemberId;
            this.submitDate = submitDate;
            this.qty = qty;
            this.submitBy = submitBy;
        }

        public int Id {
            get { return id; }
            set { id = value; }
        }

        public string BookId {
            get { return bookId; }
            set { bookId = value; }
        }

        public int LibMemberId {
            get { return libMemberId; }
            set { libMemberId = value; }
        }

        public DateTime SubmitDate {
            get { return submitDate; }
            set { submitDate = value; }
        }

        public int Qty {
            get { return qty; }
            set { qty = value; }
        }

        public string SubmitBy {
            get { return submitBy; }
            set { submitBy = value; }
        }
    }
}
