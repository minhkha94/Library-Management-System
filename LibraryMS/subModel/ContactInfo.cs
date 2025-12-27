using System;

namespace LibraryMS.subModel {
    public class ContactInfo {
        private string phone;
        private string email;

        public ContactInfo() {
        }

        public ContactInfo(string phone, string email) {
            this.phone = phone;
            this.email = email;
        }

        public string Phone {
            get { return phone; }
            set { phone = value; }
        }

        public string Email {
            get { return email; }
            set { email = value; }
        }
    }
}
