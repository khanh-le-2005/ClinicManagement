using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using ClinicManagement.Core.DTOs;
using ClinicManagement.Core.Entities;
using ClinicManagement.Core.Interfaces;
using ClinicManagement.Core.Services;

namespace ClinicManagement.UI
{
    public partial class AppointmentForm : Form
    {
        private readonly IAppointmentRepository _apptRepo;
        private readonly IPatientRepository _patientRepo;
        private readonly AppointmentScheduler _scheduler;

        // Hàng đợi ưu tiên của .NET: Priority nhỏ hơn đứng trước, cùng Priority thì StartTime sớm hơn đứng trước
        private PriorityQueue<AppointmentDto, (int Priority, DateTime StartTime)> _waitingQueue = new();
        private AppointmentDto? _currentInProgress;

        public AppointmentForm(
            IAppointmentRepository apptRepo,
            IPatientRepository patientRepo,
            AppointmentScheduler scheduler)
        {
            InitializeComponent();
            _apptRepo = apptRepo;
            _patientRepo = patientRepo;
            _scheduler = scheduler;

            // Biến dtpStartTime thành ô chọn Giờ:Phút
            dtpStartTime.Format = DateTimePickerFormat.Custom;
            dtpStartTime.CustomFormat = "HH:mm";
            dtpStartTime.ShowUpDown = true;

            if (cboPriority.Items.Count > 2) cboPriority.SelectedIndex = 2; // Mặc định: 3 - Thường

            this.Load += async (s, e) => await InitializeDataAsync();
            dtpDate.ValueChanged += async (s, e) => await LoadAppointmentsAsync();
            btnBook.Click += async (s, e) => await BookAppointmentAsync();
            btnCallNext.Click += async (s, e) => await CallNextPatientAsync();
            btnComplete.Click += async (s, e) => await CompleteCurrentAsync();
        }

        private async Task InitializeDataAsync()
        {
            var patients = await _patientRepo.GetAllAsync();
            cboPatient.DataSource = patients;
            cboPatient.DisplayMember = "FullName";
            cboPatient.ValueMember = "Id";

            var doctors = await _apptRepo.GetDoctorsAsync();
            cboDoctor.DataSource = doctors;
            cboDoctor.DisplayMember = "FullName";
            cboDoctor.ValueMember = "Id";

            await LoadAppointmentsAsync();
        }

        private async Task LoadAppointmentsAsync()
        {
            var list = await _apptRepo.GetByDateAsync(dtpDate.Value.Date);

            dgvAppointments.DataSource = null;
            dgvAppointments.DataSource = list;

            // Đổ các lịch đang chờ (Scheduled) vào PriorityQueue
            _waitingQueue = new PriorityQueue<AppointmentDto, (int, DateTime)>();
            foreach (var item in list.Where(a => a.Status == "Scheduled"))
            {
                _waitingQueue.Enqueue(item, (item.Priority, item.StartTime));
            }

            _currentInProgress = list.FirstOrDefault(a => a.Status == "InProgress");
            lblCurrentCall.Text = _currentInProgress is null
                ? "Đang mời: (Chưa có bệnh nhân đang khám)"
                : $"Đang mời: {_currentInProgress.PatientName} ({_currentInProgress.PriorityText}) - {_currentInProgress.DoctorName}";
        }

        private async Task BookAppointmentAsync()
        {
            if (cboPatient.SelectedValue is not int patientId || cboDoctor.SelectedValue is not int doctorId)
            {
                MessageBox.Show("Vui lòng chọn bệnh nhân và bác sĩ!");
                return;
            }

            var startTime = dtpDate.Value.Date.Add(new TimeSpan(dtpStartTime.Value.Hour, dtpStartTime.Value.Minute, 0));
            var duration = TimeSpan.FromMinutes((double)numDuration.Value);
            var endTime = startTime.Add(duration);

            // Kiểm tra trùng lịch bằng thuật toán AppointmentScheduler
            var doctorAppts = await _apptRepo.GetByDoctorAndDateAsync(doctorId, dtpDate.Value.Date);
            if (_scheduler.HasConflict(startTime, endTime, doctorAppts))
            {
                var suggestion = _scheduler.SuggestNextAvailableSlot(startTime, duration, doctorAppts);
                string suggestMsg = suggestion.HasValue
                    ? $"\n\nGợi ý khung giờ trống gần nhất: {suggestion.Value:HH:mm} - {suggestion.Value.Add(duration):HH:mm}"
                    : "\n\nBác sĩ đã kín lịch trong ngày hôm nay.";

                MessageBox.Show($"Khung giờ {startTime:HH:mm} - {endTime:HH:mm} đã bị trùng lịch của bác sĩ!{suggestMsg}",
                    "Trùng lịch hẹn", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                // Tự động điền giờ gợi ý cho tiện đặt lại
                if (suggestion.HasValue) dtpStartTime.Value = suggestion.Value;
                return;
            }

            int priority = cboPriority.SelectedIndex + 1;
            var appointment = new Appointment
            {
                PatientId = patientId,
                DoctorId = doctorId,
                StartTime = startTime,
                EndTime = endTime,
                Priority = priority,
                Status = "Scheduled",
                Notes = txtNotes.Text.Trim()
            };

            await _apptRepo.AddAsync(appointment);
            txtNotes.Clear();
            await LoadAppointmentsAsync();
            MessageBox.Show("Đặt lịch hẹn thành công!");
        }

        private async Task CallNextPatientAsync()
        {
            if (_currentInProgress != null)
            {
                MessageBox.Show($"Bệnh nhân {_currentInProgress.PatientName} đang khám! Vui lòng bấm 'Hoàn tất khám' trước.");
                return;
            }

            if (!_waitingQueue.TryDequeue(out var nextAppt, out _))
            {
                MessageBox.Show("Hàng đợi hôm nay đã trống!");
                return;
            }

            await _apptRepo.UpdateStatusAsync(nextAppt.Id, "InProgress");
            await LoadAppointmentsAsync();
        }

        private async Task CompleteCurrentAsync()
        {
            if (_currentInProgress == null)
            {
                MessageBox.Show("Hiện chưa có bệnh nhân nào đang khám!");
                return;
            }

            await _apptRepo.UpdateStatusAsync(_currentInProgress.Id, "Completed");
            await LoadAppointmentsAsync();
        }

        private void txtNotes_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnBook_Click(object sender, EventArgs e)
        {

        }

        private void lblCurrentCall_Click(object sender, EventArgs e)
        {

        }
    }
}
