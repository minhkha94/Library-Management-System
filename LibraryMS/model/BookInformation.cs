using System;

namespace LibraryMS.model {
    public class BookInformation {
        private int id;
        private string bookName;
        private string bookCode;
        private int authorId;
        private int publisherId;
        private int editionId;
        private int categoryId;
        private decimal unitPrice;
        private int qty;
        private decimal totalPrice;
        private int rackNo;
        private string issnNo;
        private DateTime purchaseDate;

        public BookInformation() {
        }

        public BookInformation(string bookName, string bookCode, int authorId, int publisherId, int editionId,
                               int categoryId, decimal unitPrice, int qty, decimal totalPrice, int rackNo, string issnNo, DateTime purchaseDate) {
            this.bookName = bookName;
            this.bookCode = bookCode;
            this.authorId = authorId;
            this.publisherId = publisherId;
            this.editionId = editionId;
            this.categoryId = categoryId;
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

        public int AuthorId {
            get { return authorId; }
            set { authorId = value; }
        }

        public int PublisherId {
            get { return publisherId; }
            set { authorId = value; }
        }

        public int EditionId {
            get { return editionId; }
            set { authorId = value; }
        }

        public int CategoryId {
            get { return categoryId; }
            set { authorId = value; }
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
