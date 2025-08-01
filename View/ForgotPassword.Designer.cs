namespace AgriTech_Village.View
{
    partial class ForgotPassword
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ForgotPassword));
            loginPanel = new Panel();
            pictureBox1 = new PictureBox();
            btnHIdeUnhide = new PictureBox();
            text_password = new TextBox();
            text_confirmpassword = new TextBox();
            label4 = new Label();
            label1 = new Label();
            text_username = new TextBox();
            label3 = new Label();
            txt_security = new TextBox();
            label2 = new Label();
            button_updatepass = new Button();
            button_back = new Button();
            loginPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnHIdeUnhide).BeginInit();
            SuspendLayout();
            // 
            // loginPanel
            // 
            loginPanel.BackColor = Color.PapayaWhip;
            loginPanel.Controls.Add(pictureBox1);
            loginPanel.Controls.Add(btnHIdeUnhide);
            loginPanel.Controls.Add(text_password);
            loginPanel.Controls.Add(text_confirmpassword);
            loginPanel.Controls.Add(label4);
            loginPanel.Controls.Add(label1);
            loginPanel.Controls.Add(text_username);
            loginPanel.Controls.Add(label3);
            loginPanel.Controls.Add(txt_security);
            loginPanel.Controls.Add(label2);
            loginPanel.Controls.Add(button_updatepass);
            loginPanel.Location = new Point(262, 87);
            loginPanel.Name = "loginPanel";
            loginPanel.Size = new Size(569, 348);
            loginPanel.TabIndex = 5;
            loginPanel.Paint += loginPanel_Paint;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(433, 187);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(26, 20);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 14;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // btnHIdeUnhide
            // 
            btnHIdeUnhide.BackColor = Color.Transparent;
            btnHIdeUnhide.Image = (Image)resources.GetObject("btnHIdeUnhide.Image");
            btnHIdeUnhide.Location = new Point(433, 135);
            btnHIdeUnhide.Name = "btnHIdeUnhide";
            btnHIdeUnhide.Size = new Size(26, 20);
            btnHIdeUnhide.SizeMode = PictureBoxSizeMode.Zoom;
            btnHIdeUnhide.TabIndex = 13;
            btnHIdeUnhide.TabStop = false;
            btnHIdeUnhide.Click += btnHIdeUnhide_Click;
            // 
            // text_password
            // 
            text_password.BackColor = Color.DarkSeaGreen;
            text_password.Font = new Font("Sylfaen", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            text_password.Location = new Point(225, 130);
            text_password.Name = "text_password";
            text_password.PasswordChar = '*';
            text_password.Size = new Size(202, 34);
            text_password.TabIndex = 12;
            text_password.TextChanged += textBox3_TextChanged;
            // 
            // text_confirmpassword
            // 
            text_confirmpassword.BackColor = Color.DarkSeaGreen;
            text_confirmpassword.Font = new Font("Sylfaen", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            text_confirmpassword.Location = new Point(225, 178);
            text_confirmpassword.Name = "text_confirmpassword";
            text_confirmpassword.PasswordChar = '*';
            text_confirmpassword.Size = new Size(202, 34);
            text_confirmpassword.TabIndex = 11;
            text_confirmpassword.TextChanged += textBox2_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(20, 95);
            label4.Name = "label4";
            label4.Size = new Size(199, 24);
            label4.TabIndex = 10;
            label4.Text = "SECURITY ANSWER :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(3, 183);
            label1.Name = "label1";
            label1.Size = new Size(216, 24);
            label1.TabIndex = 9;
            label1.Text = "Confirm Password :";
            // 
            // text_username
            // 
            text_username.BackColor = Color.DarkSeaGreen;
            text_username.Font = new Font("Sylfaen", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            text_username.Location = new Point(225, 38);
            text_username.Name = "text_username";
            text_username.Size = new Size(202, 34);
            text_username.TabIndex = 6;
            text_username.TextChanged += textBox4_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(49, 135);
            label3.Name = "label3";
            label3.Size = new Size(170, 24);
            label3.TabIndex = 7;
            label3.Text = "New Password :";
            // 
            // txt_security
            // 
            txt_security.BackColor = Color.DarkSeaGreen;
            txt_security.Font = new Font("Sylfaen", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txt_security.Location = new Point(225, 85);
            txt_security.Name = "txt_security";
            txt_security.Size = new Size(202, 34);
            txt_security.TabIndex = 4;
            txt_security.TextChanged += txt_security_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(77, 43);
            label2.Name = "label2";
            label2.Size = new Size(125, 24);
            label2.TabIndex = 4;
            label2.Text = "Username :";
            label2.Click += label2_Click;
            // 
            // button_updatepass
            // 
            button_updatepass.BackColor = Color.FromArgb(128, 255, 128);
            button_updatepass.Cursor = Cursors.Hand;
            button_updatepass.FlatStyle = FlatStyle.Popup;
            button_updatepass.Font = new Font("Stencil", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_updatepass.Location = new Point(190, 236);
            button_updatepass.Name = "button_updatepass";
            button_updatepass.Size = new Size(237, 45);
            button_updatepass.TabIndex = 4;
            button_updatepass.Text = "Update Password";
            button_updatepass.UseVisualStyleBackColor = false;
            button_updatepass.Click += button1_Click;
            // 
            // button_back
            // 
            button_back.BackColor = Color.FromArgb(192, 255, 192);
            button_back.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_back.Location = new Point(38, 543);
            button_back.Name = "button_back";
            button_back.Size = new Size(94, 38);
            button_back.TabIndex = 13;
            button_back.Text = "BACK";
            button_back.UseVisualStyleBackColor = false;
            button_back.Click += button_back_Click;
            // 
            // ForgotPassword
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.download__8_;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1084, 606);
            Controls.Add(button_back);
            Controls.Add(loginPanel);
            Name = "ForgotPassword";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ForgotPassword";
            Load += ForgotPassword_Load;
            loginPanel.ResumeLayout(false);
            loginPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnHIdeUnhide).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel loginPanel;
        private Label label4;
        private Label label1;
        private TextBox text_username;
        private Label label3;
        private TextBox txt_security;
        private Label label2;
        private Button button_updatepass;
        private TextBox text_password;
        private TextBox text_confirmpassword;
        private Button button_back;
        private PictureBox pictureBox1;
        private PictureBox btnHIdeUnhide;
    }
}