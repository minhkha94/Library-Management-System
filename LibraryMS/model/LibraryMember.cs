using LibraryMS.subModel;
using System;

namespace LibraryMS.model {
    public class LibraryMember {
        private int mID;
        private string mName;
        private string mCode;
        private ContactInfo contactInfo;
        private AddressInfo addressInfo;
        private string report;

        public LibraryMember() {
            contactInfo = new ContactInfo();
            addressInfo = new AddressInfo();
        }

        public int MID {
            get { return mID; }
            set { mID = value; }
        }

        public string MName {
            get { return mName; }
            set { mName = value; }
        }

        public string MCode {
            get { return mCode; }
            set { mCode = value; }
        }

        public ContactInfo ContactInfo {
            get { return contactInfo; }
            set { contactInfo = value; }
        }

        public AddressInfo AddressInfo {
            get { return addressInfo; }
            set { addressInfo = value; }
        }

        public string Report {
            get { return report; }
            set { report = value; }
        }
    }
}    
