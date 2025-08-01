namespace AgriTech_Village.View
{
    partial class Signup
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Signup));
            loginPanel = new Panel();
            label3 = new Label();
            comboBox1 = new ComboBox();
            textBox1 = new TextBox();
            label4 = new Label();
            label11 = new Label();
            label1 = new Label();
            comboBox_security = new ComboBox();
            btnHIdeUnhide = new PictureBox();
            label8 = new Label();
            txtPassword = new TextBox();
            comboPosition = new ComboBox();
            txtAge = new TextBox();
            txtName = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label2 = new Label();
            btnClear = new Button();
            btnSignUp = new Button();
            button_back = new Button();
            loginPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)btnHIdeUnhide).BeginInit();
            SuspendLayout();
            // 
            // loginPanel
            // 
            loginPanel.BackColor = Color.LightYellow;
            loginPanel.Controls.Add(label3);
            loginPanel.Controls.Add(comboBox1);
            loginPanel.Controls.Add(textBox1);
            loginPanel.Controls.Add(label4);
            loginPanel.Controls.Add(label11);
            loginPanel.Controls.Add(label1);
            loginPanel.Controls.Add(comboBox_security);
            loginPanel.Controls.Add(btnHIdeUnhide);
            loginPanel.Controls.Add(label8);
            loginPanel.Controls.Add(txtPassword);
            loginPanel.Controls.Add(comboPosition);
            loginPanel.Controls.Add(txtAge);
            loginPanel.Controls.Add(txtName);
            loginPanel.Controls.Add(label7);
            loginPanel.Controls.Add(label6);
            loginPanel.Controls.Add(label5);
            loginPanel.Controls.Add(label2);
            loginPanel.Location = new Point(317, 26);
            loginPanel.Name = "loginPanel";
            loginPanel.Size = new Size(436, 447);
            loginPanel.TabIndex = 16;
            loginPanel.Paint += loginPanel_Paint;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(46, 253);
            label3.Name = "label3";
            label3.Size = new Size(60, 24);
            label3.TabIndex = 32;
            label3.Text = "Role";
            label3.Click += label3_Click;
            // 
            // comboBox1
            // 
            comboBox1.BackColor = Color.DarkSeaGreen;
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Admin", "Manager", "Farmer" });
            comboBox1.Location = new Point(151, 249);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(201, 28);
            comboBox1.TabIndex = 31;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.DarkSeaGreen;
            textBox1.Font = new Font("Sylfaen", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(148, 111);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(202, 34);
            textBox1.TabIndex = 30;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(52, 116);
            label4.Name = "label4";
            label4.Size = new Size(93, 24);
            label4.TabIndex = 29;
            label4.Text = "User Id:";
            label4.Click += label4_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Stencil", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(42, 323);
            label11.Name = "label11";
            label11.Size = new Size(90, 20);
            label11.TabIndex = 28;
            label11.Text = "SECURITY";
            label11.Click += label11_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Stencil", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(42, 343);
            label1.Name = "label1";
            label1.Size = new Size(100, 20);
            label1.TabIndex = 27;
            label1.Text = "QUESTION :";
            label1.Click += label1_Click;
            // 
            // comboBox_security
            // 
            comboBox_security.BackColor = Color.DarkSeaGreen;
            comboBox_security.FormattingEnabled = true;
            comboBox_security.Items.AddRange(new object[] { "HOBBY", "COLOR", "NICKNAME" });
            comboBox_security.Location = new Point(150, 323);
            comboBox_security.Name = "comboBox_security";
            comboBox_security.Size = new Size(201, 28);
            comboBox_security.TabIndex = 26;
            comboBox_security.SelectedIndexChanged += comboBox_security_SelectedIndexChanged;
            // 
            // btnHIdeUnhide
            // 
            btnHIdeUnhide.BackColor = Color.Transparent;
            btnHIdeUnhide.Image = (Image)resources.GetObject("btnHIdeUnhide.Image");
            btnHIdeUnhide.Location = new Point(358, 288);
            btnHIdeUnhide.Name = "btnHIdeUnhide";
            btnHIdeUnhide.Size = new Size(26, 20);
            btnHIdeUnhide.SizeMode = PictureBoxSizeMode.Zoom;
            btnHIdeUnhide.TabIndex = 21;
            btnHIdeUnhide.TabStop = false;
            btnHIdeUnhide.Click += btnHIdeUnhide_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(21, 288);
            label8.Name = "label8";
            label8.Size = new Size(124, 24);
            label8.TabIndex = 20;
            label8.Text = "PASSWORD :";
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.DarkSeaGreen;
            txtPassword.Font = new Font("Sylfaen", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtPassword.Location = new Point(150, 283);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(202, 34);
            txtPassword.TabIndex = 17;
            txtPassword.TextChanged += txtPassword_TextChanged;
            // 
            // comboPosition
            // 
            comboPosition.BackColor = Color.DarkSeaGreen;
            comboPosition.FormattingEnabled = true;
            comboPosition.Items.AddRange(new object[] { "Male ", "Female" });
            comboPosition.Location = new Point(149, 209);
            comboPosition.Name = "comboPosition";
            comboPosition.Size = new Size(201, 28);
            comboPosition.TabIndex = 19;
            comboPosition.SelectedIndexChanged += comboPosition_SelectedIndexChanged;
            // 
            // txtAge
            // 
            txtAge.BackColor = Color.DarkSeaGreen;
            txtAge.Font = new Font("Sylfaen", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtAge.Location = new Point(148, 158);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(202, 34);
            txtAge.TabIndex = 17;
            txtAge.TextChanged += txtAge_TextChanged;
            // 
            // txtName
            // 
            txtName.BackColor = Color.DarkSeaGreen;
            txtName.Font = new Font("Sylfaen", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtName.Location = new Point(149, 64);
            txtName.Name = "txtName";
            txtName.Size = new Size(202, 34);
            txtName.TabIndex = 13;
            txtName.TextChanged += txtName_TextChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(73, 158);
            label7.Name = "label7";
            label7.Size = new Size(57, 24);
            label7.TabIndex = 18;
            label7.Text = "AGE :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(73, 69);
            label6.Name = "label6";
            label6.Size = new Size(69, 24);
            label6.TabIndex = 14;
            label6.Text = "NAME:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Times New Roman", 22.2F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label5.Location = new Point(127, 10);
            label5.Name = "label5";
            label5.Size = new Size(167, 42);
            label5.TabIndex = 10;
            label5.Text = "SIGN UP";
            label5.Click += label5_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(33, 210);
            label2.Name = "label2";
            label2.Size = new Size(86, 24);
            label2.TabIndex = 4;
            label2.Text = "Gender";
            label2.Click += label2_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(64, 64, 0);
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatStyle = FlatStyle.Popup;
            btnClear.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(424, 488);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(107, 45);
            btnClear.TabIndex = 8;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnSignUp
            // 
            btnSignUp.BackColor = Color.FromArgb(64, 64, 0);
            btnSignUp.Cursor = Cursors.Hand;
            btnSignUp.FlatStyle = FlatStyle.Popup;
            btnSignUp.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSignUp.ForeColor = Color.White;
            btnSignUp.Location = new Point(549, 488);
            btnSignUp.Name = "btnSignUp";
            btnSignUp.Size = new Size(150, 45);
            btnSignUp.TabIndex = 4;
            btnSignUp.Text = "Sign Up";
            btnSignUp.UseVisualStyleBackColor = false;
            btnSignUp.Click += btnSignUp_Click;
            // 
            // button_back
            // 
            button_back.BackColor = Color.FromArgb(192, 255, 192);
            button_back.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_back.Location = new Point(22, 543);
            button_back.Name = "button_back";
            button_back.Size = new Size(94, 38);
            button_back.TabIndex = 17;
            button_back.Text = "BACK";
            button_back.UseVisualStyleBackColor = false;
            button_back.Click += button_back_Click;
            // 
            // Signup
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.download__8_;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1082, 603);
            Controls.Add(button_back);
            Controls.Add(loginPanel);
            Controls.Add(btnSignUp);
            Controls.Add(btnClear);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Name = "Signup";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Signup";
            Load += Signup_Load;
            loginPanel.ResumeLayout(false);
            loginPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)btnHIdeUnhide).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel loginPanel;
        private PictureBox btnHIdeUnhide;
        private Label label8;
        private TextBox txtPassword;
        private ComboBox comboPosition;
        private TextBox txtAge;
        private TextBox txtName;
        private Label label7;
        private Label label6;
        private Label label5;
        private Button btnClear;
        private Label label2;
        private Button btnSignUp;
        private Label label11;
        private Label label1;
        private ComboBox comboBox_security;
        private Button button_back;
        private TextBox textBox1;
        private Label label4;
        private Label label3;
        private ComboBox comboBox1;
    }
}