namespace AgriTech_Village.View
{
    partial class AdminAddCrops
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
            label3 = new Label();
            textBox1 = new TextBox();
            button1 = new Button();
            txtPrice = new TextBox();
            label1 = new Label();
            btnClear = new Button();
            label5 = new Label();
            txtQuantity = new TextBox();
            txtName = new TextBox();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            loginPanel.SuspendLayout();
            SuspendLayout();
            // 
            // btnView
            // 
            btnView.BackColor = Color.DarkSeaGreen;
            btnView.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnView.Location = new Point(911, 32);
            btnView.Name = "btnView";
            btnView.Size = new Size(96, 29);
            btnView.TabIndex = 50;
            btnView.Text = "View";
            btnView.UseVisualStyleBackColor = false;
            btnView.Click += btnView_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.DarkSeaGreen;
            btnEdit.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEdit.Location = new Point(809, 31);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(96, 29);
            btnEdit.TabIndex = 49;
            btnEdit.Text = "Update";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(568, 32);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(133, 27);
            txtSearch.TabIndex = 48;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.DarkSeaGreen;
            btnSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.Location = new Point(707, 32);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(96, 29);
            btnSearch.TabIndex = 47;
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
            dataGridView1.Location = new Point(505, 67);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(553, 318);
            dataGridView1.TabIndex = 46;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // loginPanel
            // 
            loginPanel.BackColor = Color.PapayaWhip;
            loginPanel.Controls.Add(label3);
            loginPanel.Controls.Add(textBox1);
            loginPanel.Controls.Add(button1);
            loginPanel.Controls.Add(txtPrice);
            loginPanel.Controls.Add(label1);
            loginPanel.Controls.Add(btnClear);
            loginPanel.Controls.Add(label5);
            loginPanel.Controls.Add(txtQuantity);
            loginPanel.Controls.Add(txtName);
            loginPanel.Controls.Add(label2);
            loginPanel.Location = new Point(32, 22);
            loginPanel.Name = "loginPanel";
            loginPanel.Size = new Size(473, 412);
            loginPanel.TabIndex = 45;
            loginPanel.Paint += loginPanel_Paint;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Stencil", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(40, 221);
            label3.Name = "label3";
            label3.Size = new Size(172, 27);
            label3.TabIndex = 52;
            label3.Text = "TOTAL PRICE:";
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.DarkSeaGreen;
            textBox1.Font = new Font("Sylfaen", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(220, 221);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(202, 34);
            textBox1.TabIndex = 51;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // button1
            // 
            button1.BackColor = Color.DarkSeaGreen;
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(165, 343);
            button1.Name = "button1";
            button1.Size = new Size(104, 38);
            button1.TabIndex = 50;
            button1.Text = "Back";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // txtPrice
            // 
            txtPrice.BackColor = Color.DarkSeaGreen;
            txtPrice.Font = new Font("Sylfaen", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtPrice.Location = new Point(220, 167);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(202, 34);
            txtPrice.TabIndex = 49;
            txtPrice.TextChanged += txtPrice_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Stencil", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(27, 169);
            label1.Name = "label1";
            label1.Size = new Size(185, 27);
            label1.TabIndex = 48;
            label1.Text = "PRICE PER KG:";
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.DarkSeaGreen;
            btnClear.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.Location = new Point(165, 286);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(104, 38);
            btnClear.TabIndex = 40;
            btnClear.Text = "CLEAR";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Stencil", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(66, 108);
            label5.Name = "label5";
            label5.Size = new Size(146, 27);
            label5.TabIndex = 13;
            label5.Text = "QUANTITY :";
            label5.Click += label5_Click_1;
            // 
            // txtQuantity
            // 
            txtQuantity.BackColor = Color.DarkSeaGreen;
            txtQuantity.Font = new Font("Sylfaen", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtQuantity.Location = new Point(220, 108);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(202, 34);
            txtQuantity.TabIndex = 10;
            txtQuantity.TextChanged += txtQuantity_TextChanged;
            // 
            // txtName
            // 
            txtName.BackColor = Color.DarkSeaGreen;
            txtName.Font = new Font("Sylfaen", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtName.Location = new Point(227, 20);
            txtName.Name = "txtName";
            txtName.Size = new Size(195, 34);
            txtName.TabIndex = 4;
            txtName.TextChanged += txtName_TextChanged_1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Stencil", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(121, 27);
            label2.Name = "label2";
            label2.Size = new Size(91, 27);
            label2.TabIndex = 4;
            label2.Text = "Name :";
            label2.Click += label2_Click;
            // 
            // AdminAddCrops
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1096, 450);
            Controls.Add(btnView);
            Controls.Add(btnEdit);
            Controls.Add(txtSearch);
            Controls.Add(btnSearch);
            Controls.Add(dataGridView1);
            Controls.Add(loginPanel);
            Name = "AdminAddCrops";
            Text = "Add Crops";
            Load += AdminAddCrops_Load;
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
        private Label label5;
        private TextBox txtQuantity;
        private TextBox txtName;
        private Label label2;
        private Button button1;
        private Label label3;
        private TextBox textBox1;
    }
} 