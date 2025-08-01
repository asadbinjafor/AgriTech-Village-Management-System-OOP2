namespace AgriTech_Village.View
{
    partial class AdminAddInventory
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            btnView = new Button();
            btnEdit = new Button();
            txtSearch = new TextBox();
            btnSearch = new Button();
            dataGridView1 = new DataGridView();
            loginPanel = new Panel();
            txtPrice = new TextBox();
            label1 = new Label();
            btnClear = new Button();
            btnAdd = new Button();
            label7 = new Label();
            label5 = new Label();
            txtQuantity = new TextBox();
            txtCategory = new TextBox();
            txtItemName = new TextBox();
            label2 = new Label();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            loginPanel.SuspendLayout();
            SuspendLayout();
            // 
            // btnView
            // 
            btnView.BackColor = Color.DarkSeaGreen;
            btnView.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnView.Location = new Point(901, 3);
            btnView.Name = "btnView";
            btnView.Size = new Size(96, 29);
            btnView.TabIndex = 67;
            btnView.Text = "View";
            btnView.UseVisualStyleBackColor = false;
            btnView.Click += btnView_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.DarkSeaGreen;
            btnEdit.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEdit.Location = new Point(799, 2);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(96, 29);
            btnEdit.TabIndex = 66;
            btnEdit.Text = "update";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click_1;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(558, 3);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(133, 27);
            txtSearch.TabIndex = 65;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.DarkSeaGreen;
            btnSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.Location = new Point(697, 3);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(96, 29);
            btnSearch.TabIndex = 64;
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
            dataGridView1.Location = new Point(460, 37);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(548, 338);
            dataGridView1.TabIndex = 63;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // loginPanel
            // 
            loginPanel.BackColor = Color.PapayaWhip;
            loginPanel.Controls.Add(button1);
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
            loginPanel.Location = new Point(4, 39);
            loginPanel.Name = "loginPanel";
            loginPanel.Size = new Size(450, 268);
            loginPanel.TabIndex = 62;
            loginPanel.Paint += loginPanel_Paint_1;
            // 
            // txtPrice
            // 
            txtPrice.BackColor = Color.DarkSeaGreen;
            txtPrice.Font = new Font("Sylfaen", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtPrice.Location = new Point(201, 169);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(202, 34);
            txtPrice.TabIndex = 47;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Stencil", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(86, 176);
            label1.Name = "label1";
            label1.Size = new Size(91, 27);
            label1.TabIndex = 46;
            label1.Text = "PRICE:";
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.DarkSeaGreen;
            btnClear.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.Location = new Point(158, 218);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(104, 38);
            btnClear.TabIndex = 45;
            btnClear.Text = "CLEAR";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.DarkSeaGreen;
            btnAdd.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.Location = new Point(268, 218);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(104, 38);
            btnAdd.TabIndex = 44;
            btnAdd.Text = "ADD";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Stencil", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(29, 83);
            label7.Name = "label7";
            label7.Size = new Size(148, 27);
            label7.TabIndex = 15;
            label7.Text = "CATEGORY :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Stencil", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(31, 137);
            label5.Name = "label5";
            label5.Size = new Size(146, 27);
            label5.TabIndex = 13;
            label5.Text = "QUANTITY :";
            // 
            // txtQuantity
            // 
            txtQuantity.BackColor = Color.DarkSeaGreen;
            txtQuantity.Font = new Font("Sylfaen", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtQuantity.Location = new Point(201, 130);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(202, 34);
            txtQuantity.TabIndex = 10;
            // 
            // txtCategory
            // 
            txtCategory.BackColor = Color.DarkSeaGreen;
            txtCategory.Font = new Font("Sylfaen", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtCategory.Location = new Point(201, 76);
            txtCategory.Name = "txtCategory";
            txtCategory.Size = new Size(202, 34);
            txtCategory.TabIndex = 8;
            // 
            // txtItemName
            // 
            txtItemName.BackColor = Color.DarkSeaGreen;
            txtItemName.Font = new Font("Sylfaen", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtItemName.Location = new Point(201, 20);
            txtItemName.Name = "txtItemName";
            txtItemName.Size = new Size(202, 34);
            txtItemName.TabIndex = 4;
            txtItemName.TextChanged += txtItemName_TextChanged_1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Stencil", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(21, 20);
            label2.Name = "label2";
            label2.Size = new Size(156, 27);
            label2.TabIndex = 4;
            label2.Text = "Item Name :";
            // 
            // button1
            // 
            button1.BackColor = Color.DarkSeaGreen;
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(31, 218);
            button1.Name = "button1";
            button1.Size = new Size(104, 38);
            button1.TabIndex = 48;
            button1.Text = "Back";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click_1;
            // 
            // AdminAddInventory
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1017, 382);
            Controls.Add(btnView);
            Controls.Add(btnEdit);
            Controls.Add(txtSearch);
            Controls.Add(btnSearch);
            Controls.Add(dataGridView1);
            Controls.Add(loginPanel);
            Name = "AdminAddInventory";
            Text = "Add Inventory";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            loginPanel.ResumeLayout(false);
            loginPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
        private Button btnView;
        private Button btnEdit;
        private TextBox txtSearch;
        private Button btnSearch;
        private DataGridView dataGridView1;
        private Panel loginPanel;
        private TextBox txtPrice;
        private Label label1;
        private Button btnClear;
        private Button btnAdd;
        private Label label7;
        private Label label5;
        private TextBox txtQuantity;
        private TextBox txtCategory;
        private TextBox txtItemName;
        private Label label2;
        private Button button1;
    }
} 