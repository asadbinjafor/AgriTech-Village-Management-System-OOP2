namespace AgriTech_Village.View
{
    partial class Addcrop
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
            btnView = new Button();
            txtPrice = new TextBox();
            label1 = new Label();
            btnClear = new Button();
            btnAdd = new Button();
            txtSearch = new TextBox();
            btnSearch = new Button();
            dataGridView1 = new DataGridView();
            button2 = new Button();
            label5 = new Label();
            label4 = new Label();
            txtQuantity = new TextBox();
            txtName = new TextBox();
            btnEdit = new Button();
            label2 = new Label();
            loginPanel = new Panel();
            dateTimePicker3 = new DateTimePicker();
            dateTimePicker2 = new DateTimePicker();
            label6 = new Label();
            dateTimePicker1 = new DateTimePicker();
            label7 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            loginPanel.SuspendLayout();
            SuspendLayout();
            // 
            // btnView
            // 
            btnView.BackColor = Color.DarkSeaGreen;
            btnView.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnView.Location = new Point(972, 29);
            btnView.Name = "btnView";
            btnView.Size = new Size(96, 29);
            btnView.TabIndex = 45;
            btnView.Text = "View";
            btnView.UseVisualStyleBackColor = false;
            btnView.Click += btnView_Click;
            // 
            // txtPrice
            // 
            txtPrice.BackColor = Color.DarkSeaGreen;
            txtPrice.Font = new Font("Sylfaen", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtPrice.Location = new Point(251, 293);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(202, 34);
            txtPrice.TabIndex = 49;
            txtPrice.TextChanged += txtPrice_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(148, 295);
            label1.Name = "label1";
            label1.Size = new Size(93, 25);
            label1.TabIndex = 48;
            label1.Text = "PRICE:";
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.DarkSeaGreen;
            btnClear.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.Location = new Point(218, 346);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(104, 38);
            btnClear.TabIndex = 40;
            btnClear.Text = "CLEAR";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.DarkSeaGreen;
            btnAdd.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.Location = new Point(349, 345);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(104, 38);
            btnAdd.TabIndex = 39;
            btnAdd.Text = "ADD";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(629, 29);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(133, 27);
            txtSearch.TabIndex = 43;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.DarkSeaGreen;
            btnSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.Location = new Point(768, 29);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(96, 29);
            btnSearch.TabIndex = 42;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.BackgroundColor = Color.PapayaWhip;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(529, 78);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(553, 320);
            dataGridView1.TabIndex = 41;
            dataGridView1.CellClick += dataGridView1_CellClick;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // button2
            // 
            button2.BackColor = Color.YellowGreen;
            button2.Cursor = Cursors.Hand;
            button2.FlatStyle = FlatStyle.Popup;
            button2.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.Location = new Point(5, 714);
            button2.Name = "button2";
            button2.Size = new Size(98, 45);
            button2.TabIndex = 40;
            button2.Text = "Back";
            button2.UseVisualStyleBackColor = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(83, 203);
            label5.Name = "label5";
            label5.Size = new Size(147, 25);
            label5.TabIndex = 13;
            label5.Text = "QUANTITY :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(10, 249);
            label4.Name = "label4";
            label4.Size = new Size(221, 23);
            label4.TabIndex = 12;
            label4.Text = "FIRTILIZATION DATE:";
            // 
            // txtQuantity
            // 
            txtQuantity.BackColor = Color.DarkSeaGreen;
            txtQuantity.Font = new Font("Sylfaen", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtQuantity.Location = new Point(251, 196);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(202, 34);
            txtQuantity.TabIndex = 10;
            txtQuantity.TextChanged += txtQuantity_TextChanged;
            // 
            // txtName
            // 
            txtName.BackColor = Color.DarkSeaGreen;
            txtName.Font = new Font("Sylfaen", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtName.Location = new Point(251, 20);
            txtName.Name = "txtName";
            txtName.Size = new Size(195, 34);
            txtName.TabIndex = 4;
            txtName.TextChanged += txtName_TextChanged;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.DarkSeaGreen;
            btnEdit.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEdit.Location = new Point(870, 28);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(96, 29);
            btnEdit.TabIndex = 44;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(156, 20);
            label2.Name = "label2";
            label2.Size = new Size(85, 25);
            label2.TabIndex = 4;
            label2.Text = "Name :";
            // 
            // loginPanel
            // 
            loginPanel.BackColor = Color.PapayaWhip;
            loginPanel.Controls.Add(txtPrice);
            loginPanel.Controls.Add(label1);
            loginPanel.Controls.Add(dateTimePicker3);
            loginPanel.Controls.Add(dateTimePicker2);
            loginPanel.Controls.Add(dateTimePicker1);
            loginPanel.Controls.Add(btnClear);
            loginPanel.Controls.Add(btnAdd);
            loginPanel.Controls.Add(label7);
            loginPanel.Controls.Add(label6);
            loginPanel.Controls.Add(label5);
            loginPanel.Controls.Add(label4);
            loginPanel.Controls.Add(txtQuantity);
            loginPanel.Controls.Add(txtName);
            loginPanel.Controls.Add(label2);
            loginPanel.Location = new Point(9, 12);
            loginPanel.Name = "loginPanel";
            loginPanel.Size = new Size(503, 387);
            loginPanel.TabIndex = 39;
            // 
            // dateTimePicker3
            // 
            dateTimePicker3.Location = new Point(251, 246);
            dateTimePicker3.Name = "dateTimePicker3";
            dateTimePicker3.Size = new Size(249, 27);
            dateTimePicker3.TabIndex = 43;
            dateTimePicker3.ValueChanged += dateTimePicker3_ValueChanged;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(251, 148);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(249, 27);
            dateTimePicker2.TabIndex = 42;
            dateTimePicker2.ValueChanged += dateTimePicker2_ValueChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(37, 148);
            label6.Name = "label6";
            label6.Size = new Size(202, 25);
            label6.TabIndex = 14;
            label6.Text = "HARVEST DATE :";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(251, 83);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(249, 27);
            dateTimePicker1.TabIndex = 41;
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(37, 83);
            label7.Name = "label7";
            label7.Size = new Size(215, 25);
            label7.TabIndex = 15;
            label7.Text = "PLANTING DATE :";
            // 
            // Addcrop
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.WhatsApp_Image_2025_06_12_at_16_58_08_06be2990;
            ClientSize = new Size(1087, 411);
            Controls.Add(btnView);
            Controls.Add(txtSearch);
            Controls.Add(btnSearch);
            Controls.Add(dataGridView1);
            Controls.Add(button2);
            Controls.Add(btnEdit);
            Controls.Add(loginPanel);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Addcrop";
            Text = "Addcrop";
            Load += Addcrop_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            loginPanel.ResumeLayout(false);
            loginPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnView;
        private TextBox txtPrice;
        private Label label1;
        private Button btnClear;
        private Button btnAdd;
        private TextBox txtSearch;
        private Button btnSearch;
        private DataGridView dataGridView1;
        private Button button2;
        private Label label5;
        private Label label4;
        private TextBox txtQuantity;
        private TextBox txtName;
        private Button btnEdit;
        private Label label2;
        private Panel loginPanel;
        private DateTimePicker dateTimePicker3;
        private DateTimePicker dateTimePicker2;
        private DateTimePicker dateTimePicker1;
        private Label label7;
        private Label label6;
    }
}