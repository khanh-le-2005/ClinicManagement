namespace ClinicManagement.UI
{
    partial class BillingForm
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
            cboPatient = new ComboBox();
            cboMedicine = new ComboBox();
            lblMedInfo = new Label();
            numQty = new NumericUpDown();
            btnAddMed = new Button();
            dgvCart = new DataGridView();
            lblTotalAmount = new Label();
            btnCheckout = new Button();
            dtpFrom = new DateTimePicker();
            dtpTo = new DateTimePicker();
            btnReport = new Button();
            dgvReport = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            btnOpenAppointments = new Button();
            ((System.ComponentModel.ISupportInitialize)numQty).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
            SuspendLayout();
            // 
            // cboPatient
            // 
            cboPatient.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPatient.FormattingEnabled = true;
            cboPatient.Location = new Point(246, 279);
            cboPatient.Name = "cboPatient";
            cboPatient.Size = new Size(151, 28);
            cboPatient.TabIndex = 0;
            cboPatient.SelectedIndexChanged += cboPatient_SelectedIndexChanged;
            // 
            // cboMedicine
            // 
            cboMedicine.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMedicine.FormattingEnabled = true;
            cboMedicine.Location = new Point(246, 315);
            cboMedicine.Name = "cboMedicine";
            cboMedicine.Size = new Size(151, 28);
            cboMedicine.TabIndex = 1;
            // 
            // lblMedInfo
            // 
            lblMedInfo.AutoSize = true;
            lblMedInfo.Location = new Point(162, 247);
            lblMedInfo.Name = "lblMedInfo";
            lblMedInfo.Size = new Size(89, 20);
            lblMedInfo.TabIndex = 2;
            lblMedInfo.Text = "Giá & tồn kho";
            lblMedInfo.Click += lblMedInfo_Click;
            // 
            // numQty
            // 
            numQty.Location = new Point(246, 349);
            numQty.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numQty.Name = "numQty";
            numQty.Size = new Size(150, 27);
            numQty.TabIndex = 3;
            numQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnAddMed
            // 
            btnAddMed.Location = new Point(167, 382);
            btnAddMed.Name = "btnAddMed";
            btnAddMed.Size = new Size(229, 29);
            btnAddMed.TabIndex = 4;
            btnAddMed.Text = "Thêm đơn thuốc";
            btnAddMed.UseVisualStyleBackColor = true;
            // 
            // dgvCart
            // 
            dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCart.Location = new Point(-1, 1);
            dgvCart.MultiSelect = false;
            dgvCart.Name = "dgvCart";
            dgvCart.ReadOnly = true;
            dgvCart.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            dgvCart.Size = new Size(1203, 188);
            dgvCart.TabIndex = 5;
            // 
            // lblTotalAmount
            // 
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Location = new Point(162, 416);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(75, 20);
            lblTotalAmount.TabIndex = 6;
            lblTotalAmount.Text = "Tổng tiền:";
            // 
            // btnCheckout
            // 
            btnCheckout.Location = new Point(168, 439);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.Size = new Size(229, 29);
            btnCheckout.TabIndex = 7;
            btnCheckout.Text = "Thanh toán và Xuất hóa đơn";
            btnCheckout.UseVisualStyleBackColor = true;
            // 
            // dtpFrom
            // 
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(906, 254);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(140, 27);
            dtpFrom.TabIndex = 9;
            // 
            // dtpTo
            // 
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(906, 291);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(140, 27);
            dtpTo.TabIndex = 10;
            // 
            // btnReport
            // 
            btnReport.Location = new Point(825, 324);
            btnReport.Name = "btnReport";
            btnReport.Size = new Size(254, 29);
            btnReport.TabIndex = 11;
            btnReport.Text = "Xem doanh thu";
            btnReport.UseVisualStyleBackColor = true;
            // 
            // dgvReport
            // 
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReport.Location = new Point(664, 366);
            dgvReport.Name = "dgvReport";
            dgvReport.ReadOnly = true;
            dgvReport.RowHeadersWidth = 51;
            dgvReport.Size = new Size(548, 57);
            dgvReport.TabIndex = 12;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(156, 282);
            label1.Name = "label1";
            label1.Size = new Size(57, 20);
            label1.TabIndex = 13;
            label1.Text = "Họ tên:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(156, 318);
            label2.Name = "label2";
            label2.Size = new Size(81, 20);
            label2.TabIndex = 14;
            label2.Text = "Loại thuốc:";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(156, 351);
            label3.Name = "label3";
            label3.Size = new Size(72, 20);
            label3.TabIndex = 15;
            label3.Text = "Số lượng:";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(825, 259);
            label4.Name = "label4";
            label4.Size = new Size(68, 20);
            label4.TabIndex = 16;
            label4.Text = "Từ Ngày:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(825, 298);
            label5.Name = "label5";
            label5.Size = new Size(75, 20);
            label5.TabIndex = 17;
            label5.Text = "Đến ngày:";
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Showcard Gothic", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(778, 222);
            label6.Name = "label6";
            label6.Size = new Size(324, 29);
            label6.TabIndex = 18;
            label6.Text = "Khu Báo cáo Doanh thu";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Showcard Gothic", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(154, 205);
            label7.Name = "label7";
            label7.Size = new Size(271, 29);
            label7.TabIndex = 19;
            label7.Text = "Khu Kê đơn & Hóa đơn";
            // 
            // btnOpenAppointments
            // 
            btnOpenAppointments.Location = new Point(836, 439);
            btnOpenAppointments.Name = "btnOpenAppointments";
            btnOpenAppointments.Size = new Size(243, 29);
            btnOpenAppointments.TabIndex = 20;
            btnOpenAppointments.Text = "Lịch hẹn và Hàng đợi";
            btnOpenAppointments.UseVisualStyleBackColor = true;
            // 
            // BillingForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1211, 513);
            Controls.Add(btnOpenAppointments);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvReport);
            Controls.Add(btnReport);
            Controls.Add(dtpTo);
            Controls.Add(dtpFrom);
            Controls.Add(btnCheckout);
            Controls.Add(lblTotalAmount);
            Controls.Add(dgvCart);
            Controls.Add(btnAddMed);
            Controls.Add(numQty);
            Controls.Add(lblMedInfo);
            Controls.Add(cboMedicine);
            Controls.Add(cboPatient);
            Name = "BillingForm";
            Text = "BillingForm";
            Load += BillingForm_Load;
            ((System.ComponentModel.ISupportInitialize)numQty).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cboPatient;
        private ComboBox cboMedicine;
        private Label lblMedInfo;
        private NumericUpDown numQty;
        private Button btnAddMed;
        private DataGridView dgvCart;
        private Label lblTotalAmount;
        private Button btnCheckout;
        private DateTimePicker dtpFrom;
        private DateTimePicker dtpTo;
        private Button btnReport;
        private DataGridView dgvReport;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Button btnOpenAppointments;
    }
}