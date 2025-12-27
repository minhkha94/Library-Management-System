using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryMS.view {
    partial class FLoading {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            this.components = new System.ComponentModel.Container();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblLoading = new System.Windows.Forms.Label();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.lblProgress = new System.Windows.Forms.Label();
            this.lblVersion = new System.Windows.Forms.Label();
            this.animationTimer = new System.Windows.Forms.Timer(this.components);
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(233, 276);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(316, 41);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Hệ thống quản lý thư viện";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLoading
            // 
            this.lblLoading.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblLoading.ForeColor = System.Drawing.Color.LightGray;
            this.lblLoading.Location = new System.Drawing.Point(11, 331);
            this.lblLoading.Name = "lblLoading";
            this.lblLoading.Size = new System.Drawing.Size(757, 20);
            this.lblLoading.TabIndex = 1;
            this.lblLoading.Text = "Loading...";
            this.lblLoading.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // progressBar
            // 
            this.progressBar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.progressBar.Location = new System.Drawing.Point(12, 363);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(756, 20);
            this.progressBar.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.progressBar.TabIndex = 2;
            // 
            // lblProgress
            // 
            this.lblProgress.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblProgress.ForeColor = System.Drawing.Color.LightGray;
            this.lblProgress.Location = new System.Drawing.Point(12, 386);
            this.lblProgress.Name = "lblProgress";
            this.lblProgress.Size = new System.Drawing.Size(756, 20);
            this.lblProgress.TabIndex = 3;
            this.lblProgress.Text = "0%";
            this.lblProgress.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblVersion
            // 
            this.lblVersion.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblVersion.ForeColor = System.Drawing.Color.Gray;
            this.lblVersion.Location = new System.Drawing.Point(230, 416);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(300, 15);
            this.lblVersion.TabIndex = 4;
            this.lblVersion.Text = "Version 1.0 © 2025";
            this.lblVersion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // animationTimer
            // 
            this.animationTimer.Interval = 500;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::LibraryMS.Properties.Resources.Logo_Hoc_Vien_Ky_Thuat_Mat_Ma_ACTVN_200;
            this.pictureBox1.Location = new System.Drawing.Point(290, 40);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(200, 200);
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // fLoading
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.ClientSize = new System.Drawing.Size(780, 440);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblLoading);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.lblProgress);
            this.Controls.Add(this.lblVersion);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "fLoading";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.TopMost = true;
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        #region Function For UI
        private readonly string[] loadingSteps = {
            "Initializing application...",
            "Loading configuration...",
            "Connecting to database...",
            "Loading user data...",
            "Preparing interface...",
            "Ready!"
        };
        private readonly int[] progressValues = { 10, 25, 40, 60, 80, 100 };
        private readonly int[] stepDelays = { 800, 600, 1000, 700, 500, 300 };

        private void AnimationTimer_Tick(object sender, EventArgs e) {
            currentTextIndex = (currentTextIndex + 1) % loadingTexts.Length;

            // Only update if not in loading process
            if (!loadingTimer.Enabled) {
                lblLoading.Text = loadingTexts[currentTextIndex];
            }
        }

        public void StartLoading() {
            animationTimer.Start();
            currentStep = 0;

            // Initialize loading timer
            loadingTimer = new Timer();
            loadingTimer.Tick += LoadingTimer_Tick;
            loadingTimer.Interval = stepDelays[currentStep];

            // Start first step
            UpdateProgress(progressValues[currentStep], loadingSteps[currentStep]);
            loadingTimer.Start();
        }

        private void LoadingTimer_Tick(object sender, EventArgs e) {
            currentStep++;

            if (currentStep < loadingSteps.Length) {
                // Update progress for current step
                UpdateProgress(progressValues[currentStep], loadingSteps[currentStep]);

                // Set next delay
                loadingTimer.Interval = stepDelays[currentStep];
            } else {
                // Loading completed
                loadingTimer.Stop();
                animationTimer.Stop();
                OnLoadingCompleted();
            }
        }

        private void UpdateProgress(int percentage, string message) {
            if (InvokeRequired) {
                Invoke(new Action(() => UpdateProgress(percentage, message)));
                return;
            }

            progressBar.Value = percentage;
            lblProgress.Text = $"{percentage}%";
            lblLoading.Text = message;
            Application.DoEvents(); // Force UI update
        }

        private void OnLoadingCompleted() {
            // This method will be called when loading is finished
            // You can override this or add event handler
            LoadingCompleted?.Invoke();
        }

        // Event to notify when loading is complete
        public event Action LoadingCompleted;

        protected override void OnFormClosing(FormClosingEventArgs e) {
            animationTimer?.Stop();
            animationTimer?.Dispose();
            loadingTimer?.Stop();
            loadingTimer?.Dispose();
            base.OnFormClosing(e);
        }
        #endregion

        private ProgressBar progressBar;
        private Label lblLoading;
        private Label lblProgress;
        private Timer animationTimer;
        private Timer loadingTimer;
        private string[] loadingTexts = { "Loading", "Loading.", "Loading..", "Loading..." };
        private int currentTextIndex = 0;
        private int currentStep = 0;
        private Label lblTitle;
        private Label lblVersion;
        private PictureBox pictureBox1;
    }
}