namespace AgriTech_Village.View
{
    partial class FarmerDashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnViewTasks = new Button();
            btnHelpRequest = new Button();
            btnLogout = new Button();
            btnExit = new Button();
            button1 = new Button();
            SuspendLayout();
            // 
            // btnViewTasks
            // 
            btnViewTasks.BackColor = Color.Orange;
            btnViewTasks.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnViewTasks.Location = new Point(117, 121);
            btnViewTasks.Name = "btnViewTasks";
            btnViewTasks.Size = new Size(200, 80);
            btnViewTasks.TabIndex = 0;
            btnViewTasks.Text = "Task";
            btnViewTasks.UseVisualStyleBackColor = false;
            btnViewTasks.Click += btnViewTasks_Click;
            // 
            // btnHelpRequest
            // 
            btnHelpRequest.BackColor = Color.PaleGoldenrod;
            btnHelpRequest.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHelpRequest.Location = new Point(743, 121);
            btnHelpRequest.Name = "btnHelpRequest";
            btnHelpRequest.Size = new Size(200, 80);
            btnHelpRequest.TabIndex = 2;
            btnHelpRequest.Text = "Help & Request";
            btnHelpRequest.UseVisualStyleBackColor = false;
            btnHelpRequest.Click += btnHelpRequest_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.YellowGreen;
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatStyle = FlatStyle.Popup;
            btnLogout.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.Location = new Point(12, 460);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(90, 40);
            btnLogout.TabIndex = 3;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.Salmon;
            btnExit.Cursor = Cursors.Hand;
            btnExit.FlatStyle = FlatStyle.Popup;
            btnExit.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.Location = new Point(941, 460);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(90, 40);
            btnExit.TabIndex = 4;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.Orange;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(421, 121);
            button1.Name = "button1";
            button1.Size = new Size(200, 80);
            button1.TabIndex = 5;
            button1.Text = "Add Crops";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // FarmerDashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.WhatsApp_Image_2025_06_12_at_02_57_43_61faab7c;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1188, 603);
            Controls.Add(button1);
            Controls.Add(btnExit);
            Controls.Add(btnLogout);
            Controls.Add(btnHelpRequest);
            Controls.Add(btnViewTasks);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FarmerDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Farmer Dashboard - AgriTech Village";
            TransparencyKey = Color.White;
            Load += FarmerDashboard_Load;
            ResumeLayout(false);
        }

        #endregion
        private Button btnViewTasks;
        private Button btnHelpRequest;
        private Button btnLogout;
        private Button btnExit;
        private Button button1;
    }
} 