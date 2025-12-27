using System;

namespace LibraryMS.subModel {
    public class AddressInfo {
        private string detail;
        private string division;
        private string ward;
        private string province;

        public AddressInfo() {
        }

        public AddressInfo(string detail, string division, string ward, string province) {
            this.detail = detail;
            this.division = division;
            this.ward = ward;
            this.province = province;
        }

        public string Detail {
            get { return detail; }
            set { detail = value; }
        }

        public string Division {
            get { return division; }
            set { division = value; }
        }

        public string Ward {
            get { return ward; }
            set { ward = value; }
        }

        public string Province {
            get { return province; }
            set { province = value; }
        }
    }
}
