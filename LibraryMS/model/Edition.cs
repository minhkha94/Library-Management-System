using System;

namespace LibraryMS.model
{
    public class Edition
    {
        private int id;
        private string editionName;

        public Edition() {
        }

        public Edition(string editionName) {
            this.editionName = editionName;
        }

        public int ID {
            get { return id; }
            set { id = value; }
        }

        public string EditionName {
            get { return editionName; }
            set { editionName = value; }
        }
    }
}
