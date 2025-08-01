namespace AgriTech_Village.View
{
    partial class AdminDashboard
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
            btnUserManagement = new Button();
            comboBoxManageResources = new ComboBox();
            btnLogout = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // btnUserManagement
            // 
            btnUserManagement.BackColor = Color.PaleGreen;
            btnUserManagement.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUserManagement.Location = new Point(231, 184);
            btnUserManagement.Name = "btnUserManagement";
            btnUserManagement.Size = new Size(150, 67);
            btnUserManagement.TabIndex = 36;
            btnUserManagement.Text = "User Management";
            btnUserManagement.UseVisualStyleBackColor = false;
            btnUserManagement.Click += btnUserManagement_Click;
            // 
            // comboBoxManageResources
            // 
            comboBoxManageResources.BackColor = Color.PaleGreen;
            comboBoxManageResources.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            comboBoxManageResources.FormattingEnabled = true;
            comboBoxManageResources.Items.AddRange(new object[] { "Crops", "Inventory" });
            comboBoxManageResources.Location = new Point(546, 204);
            comboBoxManageResources.Name = "comboBoxManageResources";
            comboBoxManageResources.Size = new Size(177, 28);
            comboBoxManageResources.TabIndex = 41;
            comboBoxManageResources.Text = "Manage Resources";
            comboBoxManageResources.SelectedIndexChanged += comboBoxManageResources_SelectedIndexChanged;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.YellowGreen;
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatStyle = FlatStyle.Popup;
            btnLogout.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.Location = new Point(12, 520);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(90, 40);
            btnLogout.TabIndex = 43;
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
            btnExit.Location = new Point(926, 520);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(90, 40);
            btnExit.TabIndex = 44;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // AdminDashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.WhatsApp_Image_2025_06_12_at_02_57_43_61faab7c;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1028, 572);
            Controls.Add(btnExit);
            Controls.Add(btnLogout);
            Controls.Add(comboBoxManageResources);
            Controls.Add(btnUserManagement);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AdminDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Admin Dashboard - AgriTech Village";
            Load += AdminDashboard_Load;
            ResumeLayout(false);
        }

        #endregion
        private Button btnUserManagement;
        private ComboBox comboBoxManageResources;
        private Button btnLogout;
        private Button btnExit;
    }
} 