namespace AgriTech_Village.View
{
    partial class FarmerHelpRequest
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
            dataGridView1 = new DataGridView();
            loginPanel = new Panel();
            button1 = new Button();
            btnsend_request = new Button();
            txtDescription = new TextBox();
            label1 = new Label();
            btnClear = new Button();
            btnAdd = new Button();
            label5 = new Label();
            txtType = new TextBox();
            txtAssignedTo = new TextBox();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            loginPanel.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(466, 28);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(606, 278);
            dataGridView1.TabIndex = 54;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick_1;
            // 
            // loginPanel
            // 
            loginPanel.BackColor = Color.PapayaWhip;
            loginPanel.Controls.Add(button1);
            loginPanel.Controls.Add(btnsend_request);
            loginPanel.Controls.Add(txtDescription);
            loginPanel.Controls.Add(label1);
            loginPanel.Controls.Add(btnClear);
            loginPanel.Controls.Add(btnAdd);
            loginPanel.Controls.Add(label5);
            loginPanel.Controls.Add(txtType);
            loginPanel.Controls.Add(txtAssignedTo);
            loginPanel.Controls.Add(label2);
            loginPanel.Location = new Point(1, 28);
            loginPanel.Name = "loginPanel";
            loginPanel.Size = new Size(459, 278);
            loginPanel.TabIndex = 53;
            loginPanel.Paint += loginPanel_Paint;
            // 
            // button1
            // 
            button1.BackColor = Color.DarkSeaGreen;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(76, 197);
            button1.Name = "button1";
            button1.Size = new Size(121, 47);
            button1.TabIndex = 51;
            button1.Text = "Back";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // btnsend_request
            // 
            btnsend_request.BackColor = Color.DarkSeaGreen;
            btnsend_request.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnsend_request.Location = new Point(280, 197);
            btnsend_request.Name = "btnsend_request";
            btnsend_request.Size = new Size(121, 47);
            btnsend_request.TabIndex = 50;
            btnsend_request.Text = "Send";
            btnsend_request.UseVisualStyleBackColor = false;
            btnsend_request.Click += btnsend_request_Click;
            // 
            // txtDescription
            // 
            txtDescription.BackColor = Color.DarkSeaGreen;
            txtDescription.Font = new Font("Sylfaen", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtDescription.Location = new Point(187, 138);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(202, 34);
            txtDescription.TabIndex = 49;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Stencil", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(3, 138);
            label1.Name = "label1";
            label1.Size = new Size(178, 27);
            label1.TabIndex = 48;
            label1.Text = "Description:";
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.DarkSeaGreen;
            btnClear.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.Location = new Point(108, 349);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(104, 38);
            btnClear.TabIndex = 40;
            btnClear.Text = "CLEAR";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.DarkSeaGreen;
            btnAdd.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.Location = new Point(297, 346);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(104, 38);
            btnAdd.TabIndex = 39;
            btnAdd.Text = "ADD";
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Stencil", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(94, 82);
            label5.Name = "label5";
            label5.Size = new Size(87, 27);
            label5.TabIndex = 13;
            label5.Text = "Type :";
            // 
            // txtType
            // 
            txtType.BackColor = Color.DarkSeaGreen;
            txtType.Font = new Font("Sylfaen", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtType.Location = new Point(187, 80);
            txtType.Name = "txtType";
            txtType.Size = new Size(202, 34);
            txtType.TabIndex = 10;
            // 
            // txtAssignedTo
            // 
            txtAssignedTo.BackColor = Color.DarkSeaGreen;
            txtAssignedTo.Font = new Font("Sylfaen", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtAssignedTo.Location = new Point(194, 20);
            txtAssignedTo.Name = "txtAssignedTo";
            txtAssignedTo.Size = new Size(195, 34);
            txtAssignedTo.TabIndex = 4;
            txtAssignedTo.TextChanged += txtAssignedTo_TextChanged_1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Stencil", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(16, 20);
            label2.Name = "label2";
            label2.Size = new Size(165, 27);
            label2.TabIndex = 4;
            label2.Text = "Request To:";
            // 
            // FarmerHelpRequest
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1084, 350);
            Controls.Add(dataGridView1);
            Controls.Add(loginPanel);
            Name = "FarmerHelpRequest";
            Text = "Help Request";
            Load += FarmerHelpRequest_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            loginPanel.ResumeLayout(false);
            loginPanel.PerformLayout();
            ResumeLayout(false);
        }
        private DataGridView dataGridView1;
        private Panel loginPanel;
        private Button btnsend_request;
        private TextBox txtDescription;
        private Label label1;
        private Button btnClear;
        private Button btnAdd;
        private Label label5;
        private TextBox txtType;
        private TextBox txtAssignedTo;
        private Label label2;
        private Button button1;
    }
} 