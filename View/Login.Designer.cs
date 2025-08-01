namespace AgriTech_Village.View
{
    partial class Login
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            label2 = new Label();
            txtUsername = new TextBox();
            label3 = new Label();
            txtPassword = new TextBox();
            btnClear = new Button();
            label_createacc = new Label();
            label5 = new Label();
            btnHIdeUnhide = new PictureBox();
            btnLogin = new Button();
            label_forgot = new Label();
            loginPanel = new Panel();
            ((System.ComponentModel.ISupportInitialize)btnHIdeUnhide).BeginInit();
            loginPanel.SuspendLayout();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(18, 129);
            label2.Name = "label2";
            label2.Size = new Size(125, 24);
            label2.TabIndex = 4;
            label2.Text = "Username :";
            label2.Click += label2_Click;
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.DarkSeaGreen;
            txtUsername.Font = new Font("Sylfaen", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtUsername.Location = new Point(149, 124);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(202, 34);
            txtUsername.TabIndex = 4;
            txtUsername.TextChanged += txtUsername_TextChanged_1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(18, 179);
            label3.Name = "label3";
            label3.Size = new Size(124, 24);
            label3.TabIndex = 7;
            label3.Text = "Password :";
            label3.Click += label3_Click;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.DarkSeaGreen;
            txtPassword.Font = new Font("Sylfaen", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtPassword.Location = new Point(149, 174);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(202, 34);
            txtPassword.TabIndex = 6;
            txtPassword.TextChanged += txtPassword_TextChanged_1;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(128, 255, 128);
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatStyle = FlatStyle.Popup;
            btnClear.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.Location = new Point(149, 223);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(87, 45);
            btnClear.TabIndex = 8;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click_1;
            // 
            // label_createacc
            // 
            label_createacc.AutoSize = true;
            label_createacc.Font = new Font("Tahoma", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_createacc.Location = new Point(29, 316);
            label_createacc.Name = "label_createacc";
            label_createacc.Size = new Size(374, 24);
            label_createacc.TabIndex = 9;
            label_createacc.Text = "Don't Have an Accout ? Create One. ";
            label_createacc.Click += label4_Click_1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Wide Latin", 25.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(65, 40);
            label5.Name = "label5";
            label5.Size = new Size(305, 54);
            label5.TabIndex = 10;
            label5.Text = "LOGIN";
            label5.Click += label5_Click_1;
            // 
            // btnHIdeUnhide
            // 
            btnHIdeUnhide.BackColor = Color.Transparent;
            btnHIdeUnhide.Image = (Image)resources.GetObject("btnHIdeUnhide.Image");
            btnHIdeUnhide.Location = new Point(357, 183);
            btnHIdeUnhide.Name = "btnHIdeUnhide";
            btnHIdeUnhide.Size = new Size(26, 20);
            btnHIdeUnhide.SizeMode = PictureBoxSizeMode.Zoom;
            btnHIdeUnhide.TabIndex = 12;
            btnHIdeUnhide.TabStop = false;
            btnHIdeUnhide.Click += btnHIdeUnhide_Click_1;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(128, 255, 128);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatStyle = FlatStyle.Popup;
            btnLogin.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.Location = new Point(264, 223);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(87, 45);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click_1;
            // 
            // label_forgot
            // 
            label_forgot.AutoSize = true;
            label_forgot.Font = new Font("Tahoma", 12F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label_forgot.Location = new Point(149, 282);
            label_forgot.Name = "label_forgot";
            label_forgot.Size = new Size(179, 24);
            label_forgot.TabIndex = 13;
            label_forgot.Text = "Forgot Password";
            label_forgot.Click += label_forgot_Click;
            // 
            // loginPanel
            // 
            loginPanel.BackColor = Color.PapayaWhip;
            loginPanel.Controls.Add(label_forgot);
            loginPanel.Controls.Add(btnLogin);
            loginPanel.Controls.Add(btnHIdeUnhide);
            loginPanel.Controls.Add(label5);
            loginPanel.Controls.Add(label_createacc);
            loginPanel.Controls.Add(btnClear);
            loginPanel.Controls.Add(txtPassword);
            loginPanel.Controls.Add(label3);
            loginPanel.Controls.Add(txtUsername);
            loginPanel.Controls.Add(label2);
            loginPanel.Location = new Point(337, 282);
            loginPanel.Name = "loginPanel";
            loginPanel.Size = new Size(421, 388);
            loginPanel.TabIndex = 5;
            loginPanel.Paint += loginPanel_Paint_1;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.download__8_;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1091, 753);
            Controls.Add(loginPanel);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MaximizeBox = false;
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AgriTech Village: Smart Farm Solutions";
            Load += Login_Load;
            ((System.ComponentModel.ISupportInitialize)btnHIdeUnhide).EndInit();
            loginPanel.ResumeLayout(false);
            loginPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label2;
        private TextBox txtUsername;
        private Label label3;
        private TextBox txtPassword;
        private Button btnClear;
        private Label label_createacc;
        private Label label5;
        private PictureBox btnHIdeUnhide;
        private Button btnLogin;
        private Label label_forgot;
        private Panel loginPanel;
    }
}
