namespace AgriTech_Village.View
{
    partial class AddInventory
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
            dataGridView1 = new DataGridView();
            txtPrice = new TextBox();
            label1 = new Label();
            btnClear = new Button();
            btnAdd = new Button();
            label7 = new Label();
            label5 = new Label();
            txtQuantity = new TextBox();
            btnView = new Button();
            btnEdit = new Button();
            txtSearch = new TextBox();
            txtCategory = new TextBox();
            txtItemName = new TextBox();
            label2 = new Label();
            btnSearch = new Button();
            button2 = new Button();
            loginPanel = new Panel();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            loginPanel.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.BackgroundColor = Color.PapayaWhip;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(517, 58);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(553, 338);
            dataGridView1.TabIndex = 58;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // txtPrice
            // 
            txtPrice.BackColor = Color.DarkSeaGreen;
            txtPrice.Font = new Font("Sylfaen", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtPrice.Location = new Point(244, 165);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(202, 34);
            txtPrice.TabIndex = 47;
            txtPrice.TextChanged += txtPrice_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(138, 167);
            label1.Name = "label1";
            label1.Size = new Size(93, 25);
            label1.TabIndex = 46;
            label1.Text = "PRICE:";
            label1.Click += label1_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.DarkSeaGreen;
            btnClear.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.Location = new Point(332, 218);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(104, 38);
            btnClear.TabIndex = 45;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.DarkSeaGreen;
            btnAdd.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.Location = new Point(171, 218);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(104, 38);
            btnAdd.TabIndex = 44;
            btnAdd.Text = "Back";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(78, 68);
            label7.Name = "label7";
            label7.Size = new Size(153, 25);
            label7.TabIndex = 15;
            label7.Text = "CATEGORY :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(85, 126);
            label5.Name = "label5";
            label5.Size = new Size(147, 25);
            label5.TabIndex = 13;
            label5.Text = "QUANTITY :";
            // 
            // txtQuantity
            // 
            txtQuantity.BackColor = Color.DarkSeaGreen;
            txtQuantity.Font = new Font("Sylfaen", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtQuantity.Location = new Point(244, 119);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(202, 34);
            txtQuantity.TabIndex = 10;
            // 
            // btnView
            // 
            btnView.BackColor = Color.DarkSeaGreen;
            btnView.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnView.Location = new Point(953, 16);
            btnView.Name = "btnView";
            btnView.Size = new Size(96, 29);
            btnView.TabIndex = 62;
            btnView.Text = "View";
            btnView.UseVisualStyleBackColor = false;
            btnView.Click += btnView_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.DarkSeaGreen;
            btnEdit.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEdit.Location = new Point(851, 15);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(96, 29);
            btnEdit.TabIndex = 61;
            btnEdit.Text = "update";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(610, 16);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(133, 27);
            txtSearch.TabIndex = 60;
            // 
            // txtCategory
            // 
            txtCategory.BackColor = Color.DarkSeaGreen;
            txtCategory.Font = new Font("Sylfaen", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtCategory.Location = new Point(244, 65);
            txtCategory.Name = "txtCategory";
            txtCategory.Size = new Size(202, 34);
            txtCategory.TabIndex = 8;
            // 
            // txtItemName
            // 
            txtItemName.BackColor = Color.DarkSeaGreen;
            txtItemName.Font = new Font("Sylfaen", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtItemName.Location = new Point(244, 19);
            txtItemName.Name = "txtItemName";
            txtItemName.Size = new Size(202, 34);
            txtItemName.TabIndex = 4;
            txtItemName.TextChanged += txtItemName_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(66, 22);
            label2.Name = "label2";
            label2.Size = new Size(165, 25);
            label2.TabIndex = 4;
            label2.Text = "ITEM NAME :";
            label2.Click += label2_Click;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.DarkSeaGreen;
            btnSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.Location = new Point(749, 16);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(96, 29);
            btnSearch.TabIndex = 59;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.YellowGreen;
            button2.Cursor = Cursors.Hand;
            button2.FlatStyle = FlatStyle.Popup;
            button2.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.Location = new Point(13, 715);
            button2.Name = "button2";
            button2.Size = new Size(98, 45);
            button2.TabIndex = 57;
            button2.Text = "Back";
            button2.UseVisualStyleBackColor = false;
            // 
            // loginPanel
            // 
            loginPanel.BackColor = Color.PapayaWhip;
            loginPanel.Controls.Add(txtPrice);
            loginPanel.Controls.Add(label1);
            loginPanel.Controls.Add(btnClear);
            loginPanel.Controls.Add(btnAdd);
            loginPanel.Controls.Add(label7);
            loginPanel.Controls.Add(label5);
            loginPanel.Controls.Add(txtQuantity);
            loginPanel.Controls.Add(txtCategory);
            loginPanel.Controls.Add(txtItemName);
            loginPanel.Controls.Add(label2);
            loginPanel.Location = new Point(23, 85);
            loginPanel.Name = "loginPanel";
            loginPanel.Size = new Size(472, 268);
            loginPanel.TabIndex = 56;
            loginPanel.Paint += loginPanel_Paint;
            // 
            // AddInventory
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.WhatsApp_Image_2025_06_12_at_16_58_08_06be2990;
            ClientSize = new Size(1087, 411);
            Controls.Add(dataGridView1);
            Controls.Add(btnView);
            Controls.Add(btnEdit);
            Controls.Add(txtSearch);
            Controls.Add(btnSearch);
            Controls.Add(button2);
            Controls.Add(loginPanel);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddInventory";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AddInventory";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            loginPanel.ResumeLayout(false);
            loginPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private TextBox txtPrice;
        private Label label1;
        private Button btnClear;
        private Button btnAdd;
        private Label label7;
        private Label label5;
        private TextBox txtQuantity;
        private Button btnView;
        private Button btnEdit;
        private TextBox txtSearch;
        private TextBox txtCategory;
        private TextBox txtItemName;
        private Label label2;
        private Button btnSearch;
        private Button button2;
        private Panel loginPanel;
    }
}