namespace AgriTech_Village.View
{
    partial class ManagerDashboard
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
            button2 = new Button();
            btnManageInventory = new Button();
            btnViewTasks = new Button();
            button_helpreq = new Button();
            SuspendLayout();
            // 
            // button2
            // 
            button2.BackColor = Color.YellowGreen;
            button2.Cursor = Cursors.Hand;
            button2.FlatStyle = FlatStyle.Popup;
            button2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(12, 592);
            button2.Name = "button2";
            button2.Size = new Size(98, 45);
            button2.TabIndex = 40;
            button2.Text = "Logout";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // btnManageInventory
            // 
            btnManageInventory.BackColor = Color.GreenYellow;
            btnManageInventory.FlatStyle = FlatStyle.Popup;
            btnManageInventory.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnManageInventory.Location = new Point(477, 30);
            btnManageInventory.Name = "btnManageInventory";
            btnManageInventory.Size = new Size(187, 63);
            btnManageInventory.TabIndex = 38;
            btnManageInventory.Text = "Manage Inventory";
            btnManageInventory.UseVisualStyleBackColor = false;
            btnManageInventory.Click += btnManageInventory_Click;
            // 
            // btnViewTasks
            // 
            btnViewTasks.BackColor = Color.GreenYellow;
            btnViewTasks.FlatStyle = FlatStyle.Popup;
            btnViewTasks.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnViewTasks.Location = new Point(204, 30);
            btnViewTasks.Name = "btnViewTasks";
            btnViewTasks.Size = new Size(197, 63);
            btnViewTasks.TabIndex = 37;
            btnViewTasks.Text = "ASSIGN TASKS";
            btnViewTasks.UseVisualStyleBackColor = false;
            btnViewTasks.Click += btnViewTasks_Click;
            // 
            // button_helpreq
            // 
            button_helpreq.BackColor = Color.GreenYellow;
            button_helpreq.FlatStyle = FlatStyle.Popup;
            button_helpreq.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_helpreq.Location = new Point(736, 30);
            button_helpreq.Name = "button_helpreq";
            button_helpreq.Size = new Size(167, 63);
            button_helpreq.TabIndex = 41;
            button_helpreq.Text = "Help Request";
            button_helpreq.UseVisualStyleBackColor = false;
            button_helpreq.Click += button1_Click;
            // 
            // ManagerDashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.WhatsApp_Image_2025_06_12_at_02_57_43_61faab7c;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1178, 649);
            Controls.Add(button_helpreq);
            Controls.Add(button2);
            Controls.Add(btnManageInventory);
            Controls.Add(btnViewTasks);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ManagerDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ManagerDashboard";
            Load += ManagerDashboard_Load;
            ResumeLayout(false);
        }

        #endregion
        private Button button2;
        private Button btnManageInventory;
        private Button btnViewTasks;
        private Button button_helpreq;
    }
}