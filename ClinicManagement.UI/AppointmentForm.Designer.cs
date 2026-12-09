namespace ClinicManagement.UI
{
    partial class AppointmentForm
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
            cboDoctor = new ComboBox();
            dtpDate = new DateTimePicker();
            dtpStartTime = new DateTimePicker();
            numDuration = new NumericUpDown();
            cboPriority = new ComboBox();
            txtNotes = new TextBox();
            btnBook = new Button();
            lblCurrentCall = new Label();
            btnComplete = new Button();
            btnCallNext = new Button();
            dgvAppointments = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            ((System.ComponentModel.ISupportInitialize)numDuration).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).BeginInit();
            SuspendLayout();
            // 
            // cboPatient
            // 
            cboPatient.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPatient.FormattingEnabled = true;
            cboPatient.Location = new Point(88, 153);
            cboPatient.Name = "cboPatient";
            cboPatient.Size = new Size(151, 28);
            cboPatient.TabIndex = 0;
            // 
            // cboDoctor
            // 
            cboDoctor.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDoctor.FormattingEnabled = true;
            cboDoctor.Location = new Point(88, 187);
            cboDoctor.Name = "cboDoctor";
            cboDoctor.Size = new Size(151, 28);
            cboDoctor.TabIndex = 1;
            // 
            // dtpDate
            // 
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(88, 221);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(307, 27);
            dtpDate.TabIndex = 2;
            // 
            // dtpStartTime
            // 
            dtpStartTime.Format = DateTimePickerFormat.Short;
            dtpStartTime.Location = new Point(88, 254);
            dtpStartTime.Name = "dtpStartTime";
            dtpStartTime.Size = new Size(307, 27);
            dtpStartTime.TabIndex = 3;
            // 
            // numDuration
            // 
            numDuration.Location = new Point(374, 154);
            numDuration.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
            numDuration.Minimum = new decimal(new int[] { 15, 0, 0, 0 });
            numDuration.Name = "numDuration";
            numDuration.Size = new Size(150, 27);
            numDuration.TabIndex = 5;
            numDuration.Value = new decimal(new int[] { 30, 0, 0, 0 });
            // 
            // cboPriority
            // 
            cboPriority.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPriority.FormattingEnabled = true;
            cboPriority.Items.AddRange(new object[] { "1 - Cấp cứu ", "2 - Ưu tiên ", "3 - Thường" });
            cboPriority.Location = new Point(374, 189);
            cboPriority.Name = "cboPriority";
            cboPriority.Size = new Size(151, 28);
            cboPriority.TabIndex = 6;
            // 
            // txtNotes
            // 
            txtNotes.Location = new Point(88, 287);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(307, 110);
            txtNotes.TabIndex = 7;
            txtNotes.TextChanged += txtNotes_TextChanged;
            // 
            // btnBook
            // 
            btnBook.Location = new Point(88, 401);
            btnBook.Name = "btnBook";
            btnBook.Size = new Size(307, 29);
            btnBook.TabIndex = 8;
            btnBook.Text = "Đặt lịch hẹn";
            btnBook.UseVisualStyleBackColor = true;
            btnBook.Click += btnBook_Click;
            // 
            // lblCurrentCall
            // 
            lblCurrentCall.AutoSize = true;
            lblCurrentCall.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCurrentCall.Location = new Point(482, 226);
            lblCurrentCall.Name = "lblCurrentCall";
            lblCurrentCall.Size = new Size(237, 28);
            lblCurrentCall.TabIndex = 10;
            lblCurrentCall.Text = "Đang mời: (Chưa gọi ai)";
            lblCurrentCall.Click += lblCurrentCall_Click;
            // 
            // btnComplete
            // 
            btnComplete.Location = new Point(482, 303);
            btnComplete.Name = "btnComplete";
            btnComplete.Size = new Size(151, 29);
            btnComplete.TabIndex = 11;
            btnComplete.Text = "Hoàn tất khám";
            btnComplete.UseVisualStyleBackColor = true;
            // 
            // btnCallNext
            // 
            btnCallNext.Location = new Point(482, 270);
            btnCallNext.Name = "btnCallNext";
            btnCallNext.Size = new Size(151, 29);
            btnCallNext.TabIndex = 12;
            btnCallNext.Text = "Gọi bệnh nhân tiếp theo";
            btnCallNext.UseVisualStyleBackColor = true;
            // 
            // dgvAppointments
            // 
            dgvAppointments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAppointments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAppointments.Location = new Point(0, 0);
            dgvAppointments.Name = "dgvAppointments";
            dgvAppointments.ReadOnly = true;
            dgvAppointments.RowHeadersWidth = 51;
            dgvAppointments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAppointments.Size = new Size(1266, 128);
            dgvAppointments.TabIndex = 13;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 161);
            label1.Name = "label1";
            label1.Size = new Size(57, 20);
            label1.TabIndex = 14;
            label1.Text = "Họ tên:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 197);
            label2.Name = "label2";
            label2.Size = new Size(54, 20);
            label2.TabIndex = 15;
            label2.Text = "Bác sĩ: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 226);
            label3.Name = "label3";
            label3.Size = new Size(55, 20);
            label3.TabIndex = 16;
            label3.Text = "Từ giờ:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 254);
            label4.Name = "label4";
            label4.Size = new Size(65, 20);
            label4.TabIndex = 17;
            label4.Text = "Đến giờ:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 332);
            label5.Name = "label5";
            label5.Size = new Size(61, 20);
            label5.TabIndex = 18;
            label5.Text = "Ghi chú:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(245, 156);
            label6.Name = "label6";
            label6.Size = new Size(126, 20);
            label6.TabIndex = 19;
            label6.Text = "Khoảng thời gian:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(245, 192);
            label7.Name = "label7";
            label7.Size = new Size(63, 20);
            label7.TabIndex = 20;
            label7.Text = "Mức độ:";
            // 
            // AppointmentForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1267, 450);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvAppointments);
            Controls.Add(btnCallNext);
            Controls.Add(btnComplete);
            Controls.Add(lblCurrentCall);
            Controls.Add(btnBook);
            Controls.Add(txtNotes);
            Controls.Add(cboPriority);
            Controls.Add(numDuration);
            Controls.Add(dtpStartTime);
            Controls.Add(dtpDate);
            Controls.Add(cboDoctor);
            Controls.Add(cboPatient);
            Name = "AppointmentForm";
            Text = "AppointmentForm";
            ((System.ComponentModel.ISupportInitialize)numDuration).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cboPatient;
        private ComboBox cboDoctor;
        private DateTimePicker dtpDate;
        private DateTimePicker dtpStartTime;
        private NumericUpDown numDuration;
        private ComboBox cboPriority;
        private TextBox txtNotes;
        private Button btnBook;
        private Label lblCurrentCall;
        private Button btnComplete;
        private Button btnCallNext;
        private DataGridView dgvAppointments;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
    }
}