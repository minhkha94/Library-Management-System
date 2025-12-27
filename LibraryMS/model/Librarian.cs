using LibraryMS.subModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryMS.model {
    public class Librarian {
        private int id;
        private string name;
        private string staffCode;
        private ContactInfo contactInfo;
        private AddressInfo addressInfo;
        private string shift;
        private string username;
        private string password;
        private string status;

        public Librarian() {
            contactInfo = new ContactInfo();
            addressInfo = new AddressInfo();
        }

        public Librarian(int id, string name, string staffCode, ContactInfo contactInfo, AddressInfo addressInfo, string shift, string username, string password, string status) {
            this.id = id;
            this.name = name;
            this.staffCode = staffCode;
            this.contactInfo = contactInfo;
            this.addressInfo = addressInfo;
            this.shift = shift;
            this.username = username;
            this.password = password;
            this.status = status;
        }

        public int ID {
            get { return id; }
            set { id = value; }
        }

        public string Name {
            get { return name; }
            set { name = value; }
        }

        public string StaffCode {
            get { return staffCode; }
            set { staffCode = value; }
        }

        public ContactInfo ContactInfo {
            get { return contactInfo; }
            set { contactInfo = value; }
        }

        public AddressInfo AddressInfo {
            get { return addressInfo; }
            set { addressInfo = value; }
        }

        public string Shift {
            get { return shift; }
            set { shift = value; }
        }

        public string Username {
            get { return username; }
            set { username = value; }
        }

        public string Password {
            get { return password; }
            set { password = value; }
        }

        public string Status {
            get { return status; }
            set { status = value; }
        }
    }
}
