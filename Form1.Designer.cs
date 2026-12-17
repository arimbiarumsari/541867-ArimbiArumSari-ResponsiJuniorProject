namespace responsi_junpro
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tbNama = new TextBox();
            cbProyek = new ComboBox();
            cbStatus = new ComboBox();
            numFitur = new NumericUpDown();
            numBug = new NumericUpDown();
            btnInsert = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            dgvData = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            lblSkor = new Label();
            lblGaji = new Label();
            ((System.ComponentModel.ISupportInitialize)numFitur).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numBug).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            SuspendLayout();
            // 
            // tbNama
            // 
            tbNama.Location = new Point(197, 79);
            tbNama.Name = "tbNama";
            tbNama.Size = new Size(216, 23);
            tbNama.TabIndex = 0;
            // 
            // cbProyek
            // 
            cbProyek.DropDownStyle = ComboBoxStyle.DropDownList;
            cbProyek.FormattingEnabled = true;
            cbProyek.Items.AddRange(new object[] { "Web Company Profile", "Sistem Parkir QR", "IoT Agriculture App", "E-Commerce Startup", "AI Fraud Detection" });
            cbProyek.Location = new Point(197, 108);
            cbProyek.Name = "cbProyek";
            cbProyek.Size = new Size(216, 23);
            cbProyek.TabIndex = 1;
            // 
            // cbStatus
            // 
            cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStatus.FormattingEnabled = true;
            cbStatus.Items.AddRange(new object[] { "Fulltime", "Freelancer" });
            cbStatus.Location = new Point(197, 137);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(216, 23);
            cbStatus.TabIndex = 2;
            // 
            // numFitur
            // 
            numFitur.Location = new Point(197, 189);
            numFitur.Name = "numFitur";
            numFitur.Size = new Size(119, 23);
            numFitur.TabIndex = 3;
            // 
            // numBug
            // 
            numBug.Location = new Point(197, 218);
            numBug.Name = "numBug";
            numBug.Size = new Size(119, 23);
            numBug.TabIndex = 4;
            // 
            // btnInsert
            // 
            btnInsert.Location = new Point(61, 289);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(210, 34);
            btnInsert.TabIndex = 5;
            btnInsert.Text = "Insert";
            btnInsert.UseVisualStyleBackColor = true;
            btnInsert.Click += btnInsert_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(277, 289);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(210, 34);
            btnUpdate.TabIndex = 6;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(493, 289);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(210, 34);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // dgvData
            // 
            dgvData.AllowUserToAddRows = false;
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvData.Location = new Point(61, 345);
            dgvData.Name = "dgvData";
            dgvData.ReadOnly = true;
            dgvData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvData.Size = new Size(642, 150);
            dgvData.TabIndex = 8;
            dgvData.CellClick += dgvData_CellClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(61, 79);
            label1.Name = "label1";
            label1.Size = new Size(42, 15);
            label1.TabIndex = 9;
            label1.Text = "Nama:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(61, 111);
            label2.Name = "label2";
            label2.Size = new Size(72, 15);
            label2.TabIndex = 10;
            label2.Text = "Pilih Proyek:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(61, 140);
            label3.Name = "label3";
            label3.Size = new Size(86, 15);
            label3.TabIndex = 11;
            label3.Text = "Status Kontrak:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(61, 191);
            label4.Name = "label4";
            label4.Size = new Size(69, 15);
            label4.TabIndex = 12;
            label4.Text = "Fitur Selesai";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(61, 220);
            label5.Name = "label5";
            label5.Size = new Size(69, 15);
            label5.TabIndex = 13;
            label5.Text = "Jumlah Bug";
            // 
            // lblSkor
            // 
            lblSkor.AutoSize = true;
            lblSkor.Location = new Point(61, 262);
            lblSkor.Name = "lblSkor";
            lblSkor.Size = new Size(41, 15);
            lblSkor.TabIndex = 14;
            lblSkor.Text = "Skor: -";
            // 
            // lblGaji
            // 
            lblGaji.AutoSize = true;
            lblGaji.Location = new Point(278, 262);
            lblGaji.Name = "lblGaji";
            lblGaji.Size = new Size(38, 15);
            lblGaji.TabIndex = 15;
            lblGaji.Text = "Gaji: -";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(759, 517);
            Controls.Add(lblGaji);
            Controls.Add(lblSkor);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvData);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnInsert);
            Controls.Add(numBug);
            Controls.Add(numFitur);
            Controls.Add(cbStatus);
            Controls.Add(cbProyek);
            Controls.Add(tbNama);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)numFitur).EndInit();
            ((System.ComponentModel.ISupportInitialize)numBug).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox tbNama;
        private ComboBox cbProyek;
        private ComboBox cbStatus;
        private NumericUpDown numFitur;
        private NumericUpDown numBug;
        private Button btnInsert;
        private Button btnUpdate;
        private Button btnDelete;
        private DataGridView dgvData;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label lblSkor;
        private Label lblGaji;
    }
}
