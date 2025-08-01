namespace AgriTech_Village.View
{
    partial class FarmerTask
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
            btnfarmer_taskcomplete = new Button();
            TaskdataGridView1 = new DataGridView();
            Back_button = new Button();
            ((System.ComponentModel.ISupportInitialize)TaskdataGridView1).BeginInit();
            SuspendLayout();
            // 
            // btnfarmer_taskcomplete
            // 
            btnfarmer_taskcomplete.BackColor = SystemColors.ActiveCaption;
            btnfarmer_taskcomplete.Location = new Point(863, 127);
            btnfarmer_taskcomplete.Name = "btnfarmer_taskcomplete";
            btnfarmer_taskcomplete.Size = new Size(102, 62);
            btnfarmer_taskcomplete.TabIndex = 1;
            btnfarmer_taskcomplete.Text = "Completed";
            btnfarmer_taskcomplete.UseVisualStyleBackColor = false;
            btnfarmer_taskcomplete.Click += taskbutton1_Click;
            // 
            // TaskdataGridView1
            // 
            TaskdataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            TaskdataGridView1.Location = new Point(27, 26);
            TaskdataGridView1.Name = "TaskdataGridView1";
            TaskdataGridView1.RowHeadersWidth = 51;
            TaskdataGridView1.Size = new Size(800, 280);
            TaskdataGridView1.TabIndex = 0;
            TaskdataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Back_button
            // 
            Back_button.BackColor = SystemColors.ActiveCaption;
            Back_button.Location = new Point(863, 215);
            Back_button.Name = "Back_button";
            Back_button.Size = new Size(102, 62);
            Back_button.TabIndex = 2;
            Back_button.Text = "Back";
            Back_button.UseVisualStyleBackColor = false;
            Back_button.Click += button1_Click;
            // 
            // FarmerTask
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkOrange;
            ClientSize = new Size(994, 401);
            Controls.Add(Back_button);
            Controls.Add(TaskdataGridView1);
            Controls.Add(btnfarmer_taskcomplete);
            Name = "FarmerTask";
            Text = "Farmer Tasks";
            Load += FarmerTask_Load;
            ((System.ComponentModel.ISupportInitialize)TaskdataGridView1).EndInit();
            ResumeLayout(false);
        }

        private Button btnfarmer_taskcomplete;
        private DataGridView TaskdataGridView1;
        private Button Back_button;
    }
} 