namespace ClinicManagement.UI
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
            txtSearch = new TextBox();
            dgvPatients = new DataGridView();
            txtPhone = new TextBox();
            txtFullName = new TextBox();
            dtpDob = new DateTimePicker();
            cboGender = new ComboBox();
            txtAddress = new TextBox();
            btnAdd = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnClear = new Button();
            btnOpenAppointments = new Button();
            btnOpenBilling = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvPatients).BeginInit();
            SuspendLayout();
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(184, 12);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(634, 27);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // dgvPatients
            // 
            dgvPatients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPatients.Location = new Point(1, 47);
            dgvPatients.Name = "dgvPatients";
            dgvPatients.ReadOnly = true;
            dgvPatients.RowHeadersWidth = 51;
            dgvPatients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPatients.Size = new Size(817, 182);
            dgvPatients.TabIndex = 1;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(116, 290);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(264, 27);
            txtPhone.TabIndex = 2;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(116, 257);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(264, 27);
            txtFullName.TabIndex = 3;
            // 
            // dtpDob
            // 
            dtpDob.Format = DateTimePickerFormat.Short;
            dtpDob.Location = new Point(116, 323);
            dtpDob.Name = "dtpDob";
            dtpDob.Size = new Size(264, 27);
            dtpDob.TabIndex = 4;
            // 
            // cboGender
            // 
            cboGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGender.FormattingEnabled = true;
            cboGender.Items.AddRange(new object[] { "Nam", "Nữ" });
            cboGender.Location = new Point(116, 357);
            cboGender.Name = "cboGender";
            cboGender.Size = new Size(85, 28);
            cboGender.TabIndex = 5;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(116, 391);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(264, 27);
            txtAddress.TabIndex = 6;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(568, 333);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 7;
            btnAdd.Text = "Thêm mới";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(568, 368);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 8;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(668, 333);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 29);
            btnUpdate.TabIndex = 8;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(668, 368);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 29);
            btnClear.TabIndex = 9;
            btnClear.Text = "Làm mới";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // btnOpenAppointments
            // 
            btnOpenAppointments.Location = new Point(568, 255);
            btnOpenAppointments.Name = "btnOpenAppointments";
            btnOpenAppointments.Size = new Size(194, 29);
            btnOpenAppointments.TabIndex = 10;
            btnOpenAppointments.Text = "Lịch hẹn và Hàng đợi";
            btnOpenAppointments.UseVisualStyleBackColor = true;
            // 
            // btnOpenBilling
            // 
            btnOpenBilling.Location = new Point(568, 290);
            btnOpenBilling.Name = "btnOpenBilling";
            btnOpenBilling.Size = new Size(194, 29);
            btnOpenBilling.TabIndex = 11;
            btnOpenBilling.Text = "Kê đơn và Doanh thu";
            btnOpenBilling.UseVisualStyleBackColor = true;
            btnOpenBilling.Click += btnOpenBilling_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(28, 261);
            label1.Name = "label1";
            label1.Size = new Size(57, 20);
            label1.TabIndex = 12;
            label1.Text = "Họ tên:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(28, 297);
            label2.Name = "label2";
            label2.Size = new Size(38, 20);
            label2.TabIndex = 13;
            label2.Text = "SDT:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(28, 330);
            label3.Name = "label3";
            label3.Size = new Size(77, 20);
            label3.TabIndex = 14;
            label3.Text = "Ngày sinh:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(28, 365);
            label4.Name = "label4";
            label4.Size = new Size(68, 20);
            label4.TabIndex = 15;
            label4.Text = "Giới tính:";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(28, 398);
            label5.Name = "label5";
            label5.Size = new Size(58, 20);
            label5.TabIndex = 16;
            label5.Text = "Địa chỉ:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(39, 15);
            label6.Name = "label6";
            label6.Size = new Size(139, 20);
            label6.TabIndex = 17;
            label6.Text = "Tìm kiếm tên / SĐT:";
            label6.Click += label6_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(818, 424);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnOpenBilling);
            Controls.Add(btnOpenAppointments);
            Controls.Add(btnClear);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(txtAddress);
            Controls.Add(cboGender);
            Controls.Add(dtpDob);
            Controls.Add(txtFullName);
            Controls.Add(txtPhone);
            Controls.Add(dgvPatients);
            Controls.Add(txtSearch);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvPatients).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSearch;
        private DataGridView dgvPatients;
        private TextBox txtPhone;
        private TextBox txtFullName;
        private DateTimePicker dtpDob;
        private ComboBox cboGender;
        private TextBox txtAddress;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnClear;
        private Button btnOpenAppointments;
        private Button btnOpenBilling;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
    }
}
