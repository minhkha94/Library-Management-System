using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryMS.model {
    public class Publishers {
        private int id;
        private string publisherName;

        public Publishers() {
        }

        public Publishers(int id, string publisherName) {
            this.publisherName = publisherName;
        }

        public int ID {
            get { return id; }
            set { id = value; }
        }

        public string PublisherName {
            get { return publisherName; }
            set { publisherName = value; }
        }
    }
}
