using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryMS.model {
    public class BookDisplayView {
        private int id;
        private string bookName;
        private string bookCode;
        private string authorName;
        private string publisherName;
        private string editionName;
        private string categoryName;
        private decimal unitPrice;
        private int qty;
        private decimal totalPrice;
        private int rackNo;
        private string issnNo;
        private DateTime purchaseDate;

        public BookDisplayView() {
        }

        public BookDisplayView(int id, string bookName, string bookCode, string authorName, string publisherName,
                               string editionName, string categoryName, decimal unitPrice, int qty, decimal totalPrice,
                               int rackNo, string issnNo, DateTime purchaseDate) {
            this.id = id;
            this.bookName = bookName;
            this.bookCode = bookCode;
            this.authorName = authorName;
            this.publisherName = publisherName;
            this.editionName = editionName;
            this.categoryName = categoryName;
            this.unitPrice = unitPrice;
            this.qty = qty;
            this.totalPrice = totalPrice;
            this.rackNo = rackNo;
            this.issnNo = issnNo;
            this.purchaseDate = purchaseDate;
        }

        public int ID {
            get { return id; }
            set { id = value; }
        }

        public string BookName {
            get { return bookName; }
            set { bookName = value; }
        }

        public string BookCode {
            get { return bookCode; }
            set { bookCode = value; }
        }

        public string AuthorName {
            get { return authorName; }
            set { authorName = value; }
        }

        public string PublisherName {
            get { return publisherName; }
            set { publisherName = value; }
        }

        public string EditionName {
            get { return editionName; }
            set { editionName = value; }
        }

        public string CategoryName {
            get { return categoryName; }
            set { categoryName = value; }
        }

        public decimal UnitPrice {
            get { return unitPrice; }
            set { unitPrice = value; }
        }

        public int Qty {
            get { return qty; }
            set { qty = value; }
        }

        public decimal TotalPrice {
            get { return totalPrice; }
            set { totalPrice = value; }
        }

        public int RackNo {
            get { return rackNo; }
            set { rackNo = value; }
        }

        public string IssnNo {
            get { return issnNo; }
            set { issnNo = value; }
        }

        public DateTime PurchaseDate {
            get { return purchaseDate; }
            set { purchaseDate = value; }
        }
    }
}
