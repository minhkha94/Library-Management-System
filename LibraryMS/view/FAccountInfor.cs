using LibraryMS.controller;
using LibraryMS.model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryMS.view {
    public partial class FAccountInfor : Form {
        private Librarian currentUser;

        public FAccountInfor(Librarian lib) {
            currentUser = lib;
            InitializeComponent();
            LoadAccountInfor();
        }

        public void LoadAccountInfor() {
            try {
                if (currentUser != null) {
                    currentUser = new LibrarianControllers().GetLibrarianByUsername(currentUser.Username);
                    string address = currentUser.AddressInfo.Detail + ", " + currentUser.AddressInfo.Division + ", " + currentUser.AddressInfo.Ward + ", " + currentUser.AddressInfo.Province;
                    lblFullname.Text = currentUser.Name;
                    lblStaffCode.Text = currentUser.StaffCode;
                    lblPhone.Text = currentUser.ContactInfo.Phone;
                    lblEmail.Text = currentUser.ContactInfo.Email;
                    lblAddress.Text = address;
                }
            } catch { }
        } 
    }
}
