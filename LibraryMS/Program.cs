using LibraryMS.connect;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using LibraryMS.view;

namespace LibraryMS {
    internal static class Program {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main() {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try {
                FLoading loadingForm = new FLoading();

                loadingForm.LoadingCompleted += () => {
                    loadingForm.Hide();

                    FLogin loginForm = new FLogin();
                    DialogResult loginResult = loginForm.ShowDialog();

                    loadingForm.Close();
                };

                loadingForm.Show();
                loadingForm.StartLoading();

                Application.Run(loadingForm);
                //Application.Run(new FReceiveBook());
            } catch (Exception ex) {
                MessageBox.Show($"Application startup error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
