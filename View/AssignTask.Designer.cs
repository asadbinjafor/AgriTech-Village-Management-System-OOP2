namespace AgriTech_Village.View
{
    partial class AssignTask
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
            dateTimePicker2 = new DateTimePicker();
            dateTimePicker1 = new DateTimePicker();
            btnClear = new Button();
            btnAdd = new Button();
            label1 = new Label();
            txtEmployeeId = new TextBox();
            label6 = new Label();
            btnView = new Button();
            txtSearch = new TextBox();
            label4 = new Label();
            txtDescription = new TextBox();
            label2 = new Label();
            btnSearch = new Button();
            button2 = new Button();
            loginPanel = new Panel();
            button1 = new Button();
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
            dataGridView1.Location = new Point(528, 64);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(553, 338);
            dataGridView1.TabIndex = 53;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(274, 155);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(230, 27);
            dateTimePicker2.TabIndex = 45;
            dateTimePicker2.ValueChanged += dateTimePicker2_ValueChanged;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(274, 91);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(230, 27);
            dateTimePicker1.TabIndex = 44;
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.DarkSeaGreen;
            btnClear.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.Location = new Point(274, 272);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(104, 38);
            btnClear.TabIndex = 43;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.DarkSeaGreen;
            btnAdd.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.Location = new Point(405, 272);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(104, 38);
            btnAdd.TabIndex = 42;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(-2, 226);
            label1.Name = "label1";
            label1.Size = new Size(249, 23);
            label1.TabIndex = 19;
            label1.Text = "EMPLOYEE USERNAME :";
            label1.Click += label1_Click;
            // 
            // txtEmployeeId
            // 
            txtEmployeeId.BackColor = Color.DarkSeaGreen;
            txtEmployeeId.Font = new Font("Sylfaen", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtEmployeeId.Location = new Point(274, 215);
            txtEmployeeId.Name = "txtEmployeeId";
            txtEmployeeId.Size = new Size(235, 34);
            txtEmployeeId.TabIndex = 18;
            txtEmployeeId.TextChanged += txtEmployeeId_TextChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(1, 155);
            label6.Name = "label6";
            label6.Size = new Size(255, 25);
            label6.TabIndex = 17;
            label6.Text = "COMPLETION DATE :";
            // 
            // btnView
            // 
            btnView.BackColor = Color.DarkSeaGreen;
            btnView.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnView.Location = new Point(895, 23);
            btnView.Name = "btnView";
            btnView.Size = new Size(96, 29);
            btnView.TabIndex = 57;
            btnView.Text = "View";
            btnView.UseVisualStyleBackColor = false;
            btnView.Click += btnView_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(628, 23);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(133, 27);
            txtSearch.TabIndex = 55;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(68, 92);
            label4.Name = "label4";
            label4.Size = new Size(179, 25);
            label4.TabIndex = 16;
            label4.Text = "ASSIGN DATE :";
            // 
            // txtDescription
            // 
            txtDescription.BackColor = Color.DarkSeaGreen;
            txtDescription.Font = new Font("Sylfaen", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtDescription.Location = new Point(274, 20);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(235, 34);
            txtDescription.TabIndex = 4;
            txtDescription.TextChanged += txtDescription_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(68, 23);
            label2.Name = "label2";
            label2.Size = new Size(188, 25);
            label2.TabIndex = 4;
            label2.Text = "DESCRIPTION :";
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.DarkSeaGreen;
            btnSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.Location = new Point(782, 22);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(96, 29);
            btnSearch.TabIndex = 54;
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
            button2.Location = new Point(0, 710);
            button2.Name = "button2";
            button2.Size = new Size(98, 45);
            button2.TabIndex = 52;
            button2.Text = "Back";
            button2.UseVisualStyleBackColor = false;
            // 
            // loginPanel
            // 
            loginPanel.BackColor = Color.LightYellow;
            loginPanel.Controls.Add(button1);
            loginPanel.Controls.Add(dateTimePicker2);
            loginPanel.Controls.Add(dateTimePicker1);
            loginPanel.Controls.Add(btnClear);
            loginPanel.Controls.Add(btnAdd);
            loginPanel.Controls.Add(label1);
            loginPanel.Controls.Add(txtEmployeeId);
            loginPanel.Controls.Add(label6);
            loginPanel.Controls.Add(label4);
            loginPanel.Controls.Add(txtDescription);
            loginPanel.Controls.Add(label2);
            loginPanel.Location = new Point(3, 64);
            loginPanel.Name = "loginPanel";
            loginPanel.Size = new Size(519, 325);
            loginPanel.TabIndex = 51;
            // 
            // button1
            // 
            button1.BackColor = Color.DarkSeaGreen;
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(99, 272);
            button1.Name = "button1";
            button1.Size = new Size(104, 38);
            button1.TabIndex = 46;
            button1.Text = "Back";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // AssignTask
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.WhatsApp_Image_2025_06_12_at_16_58_08_06be2990;
            ClientSize = new Size(1087, 411);
            Controls.Add(dataGridView1);
            Controls.Add(btnView);
            Controls.Add(txtSearch);
            Controls.Add(btnSearch);
            Controls.Add(button2);
            Controls.Add(loginPanel);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AssignTask";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AssignTask";
            Load += AssignTask_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            loginPanel.ResumeLayout(false);
            loginPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private DateTimePicker dateTimePicker2;
        private DateTimePicker dateTimePicker1;
        private Button btnClear;
        private Button btnAdd;
        private Label label1;
        private TextBox txtEmployeeId;
        private Label label6;
        private Button btnView;
        private TextBox txtSearch;
        private Label label4;
        private TextBox txtDescription;
        private Label label2;
        private Button btnSearch;
        private Button button2;
        private Panel loginPanel;
        private Button button1;
    }
}