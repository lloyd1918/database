namespace lloyd
{
    partial class STUDENT_LIST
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
            label1 = new Label();
            button2 = new Button();
            button1 = new Button();
            dataGridView1 = new DataGridView();
            btnRefresh = new Button();
            txtSearch = new TextBox();
            cbSection = new ComboBox();
            cbCourse = new ComboBox();
            btnSaverecord = new Button();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label7 = new Label();
            btnDeleterecord = new Button();
            txtFirstname = new TextBox();
            txtLastname = new TextBox();
            txtAge = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(23, 38);
            label1.Name = "label1";
            label1.Size = new Size(185, 21);
            label1.TabIndex = 0;
            label1.Text = "STUDENT MASTER LIST";
            // 
            // button2
            // 
            button2.BackColor = SystemColors.ActiveBorder;
            button2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(234, 84);
            button2.Name = "button2";
            button2.Size = new Size(104, 31);
            button2.TabIndex = 2;
            button2.Text = "SEARCH";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Location = new Point(192, 365);
            button1.Name = "button1";
            button1.Size = new Size(8, 8);
            button1.TabIndex = 3;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(23, 121);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(315, 317);
            dataGridView1.TabIndex = 4;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = SystemColors.ActiveBorder;
            btnRefresh.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRefresh.Location = new Point(283, 28);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(104, 31);
            btnRefresh.TabIndex = 5;
            btnRefresh.Text = "REFRESH";
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(23, 91);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(191, 23);
            txtSearch.TabIndex = 6;
            txtSearch.TextChanged += textBox1_TextChanged;
            // 
            // cbSection
            // 
            cbSection.FormattingEnabled = true;
            cbSection.Location = new Point(486, 209);
            cbSection.Name = "cbSection";
            cbSection.Size = new Size(254, 23);
            cbSection.TabIndex = 25;
            // 
            // cbCourse
            // 
            cbCourse.FormattingEnabled = true;
            cbCourse.Location = new Point(486, 172);
            cbCourse.Name = "cbCourse";
            cbCourse.Size = new Size(254, 23);
            cbCourse.TabIndex = 24;
            // 
            // btnSaverecord
            // 
            btnSaverecord.BackColor = SystemColors.ActiveBorder;
            btnSaverecord.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSaverecord.Location = new Point(486, 306);
            btnSaverecord.Name = "btnSaverecord";
            btnSaverecord.Size = new Size(254, 42);
            btnSaverecord.TabIndex = 23;
            btnSaverecord.Text = "SAVE RECORD";
            btnSaverecord.UseVisualStyleBackColor = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(413, 257);
            label6.Name = "label6";
            label6.Size = new Size(44, 21);
            label6.TabIndex = 19;
            label6.Text = "Age:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(386, 209);
            label5.Name = "label5";
            label5.Size = new Size(71, 21);
            label5.TabIndex = 18;
            label5.Text = "Section:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(389, 170);
            label4.Name = "label4";
            label4.Size = new Size(68, 21);
            label4.TabIndex = 17;
            label4.Text = " course:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(366, 131);
            label3.Name = "label3";
            label3.Size = new Size(91, 21);
            label3.TabIndex = 16;
            label3.Text = "Last name:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(364, 99);
            label2.Name = "label2";
            label2.Size = new Size(93, 21);
            label2.TabIndex = 15;
            label2.Text = "First name:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(475, 44);
            label7.Name = "label7";
            label7.Size = new Size(265, 21);
            label7.TabIndex = 14;
            label7.Text = "UPDATE STUDENT INFORMATION";
            // 
            // btnDeleterecord
            // 
            btnDeleterecord.BackColor = SystemColors.ActiveBorder;
            btnDeleterecord.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleterecord.Location = new Point(486, 365);
            btnDeleterecord.Name = "btnDeleterecord";
            btnDeleterecord.Size = new Size(254, 42);
            btnDeleterecord.TabIndex = 26;
            btnDeleterecord.Text = "DELETE RECORD";
            btnDeleterecord.UseVisualStyleBackColor = false;
            // 
            // txtFirstname
            // 
            txtFirstname.Location = new Point(486, 101);
            txtFirstname.Name = "txtFirstname";
            txtFirstname.Size = new Size(254, 23);
            txtFirstname.TabIndex = 27;
            // 
            // txtLastname
            // 
            txtLastname.Location = new Point(486, 133);
            txtLastname.Name = "txtLastname";
            txtLastname.Size = new Size(254, 23);
            txtLastname.TabIndex = 28;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(486, 255);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(254, 23);
            txtAge.TabIndex = 29;
            // 
            // STUDENT_LIST
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtAge);
            Controls.Add(txtLastname);
            Controls.Add(txtFirstname);
            Controls.Add(btnDeleterecord);
            Controls.Add(cbSection);
            Controls.Add(cbCourse);
            Controls.Add(btnSaverecord);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label7);
            Controls.Add(txtSearch);
            Controls.Add(btnRefresh);
            Controls.Add(dataGridView1);
            Controls.Add(button1);
            Controls.Add(button2);
            Controls.Add(label1);
            Name = "STUDENT_LIST";
            Text = "STUDENT_LIST";
            Load += STUDENT_LIST_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button2;
        private Button button1;
        private DataGridView dataGridView1;
        private Button btnRefresh;
        private TextBox txtSearch;
        private ComboBox cbSection;
        private ComboBox cbCourse;
        private Button btnSaverecord;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label7;
        private Button btnDeleterecord;
        private TextBox txtFirstname;
        private TextBox txtLastname;
        private TextBox txtAge;
    }
}