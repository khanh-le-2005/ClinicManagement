using ClinicManagement.Core.Entities;
using ClinicManagement.Core.Helpers;
using ClinicManagement.Core.Interfaces;
using MySqlConnector;
using Microsoft.Extensions.DependencyInjection;

namespace ClinicManagement.UI
{
    public partial class Form1 : Form
    {
        private readonly IPatientRepository _patientRepo;

        // Cache danh sách & HashSet kiểm tra trùng SĐT O(1)
        private List<Patient> _allPatients = new();
        private HashSet<string> _phoneSet = new();
        private int? _selectedPatientId = null;

        public Form1(IPatientRepository patientRepo)
        {
            InitializeComponent();
            _patientRepo = patientRepo;
            {
                btnOpenAppointments.Click += (s, e) =>
                {
                    var form = Program.ServiceProvider.GetRequiredService<AppointmentForm>();
                    form.ShowDialog();
                };

                btnOpenBilling.Click += (s, e) =>
                {
                    var form = Program.ServiceProvider.GetRequiredService<BillingForm>();
                    form.ShowDialog();
                };
            }

            // Gán sự kiện trực tiếp bằng code (khỏi sợ quên click ngoài Designer)
            this.Load += async (s, e) => await LoadPatientsAsync();
            txtSearch.TextChanged += (s, e) => ApplyFilter();
            dgvPatients.CellClick += DgvPatients_CellClick;
            btnAdd.Click += async (s, e) => await AddPatientAsync();
            btnUpdate.Click += async (s, e) => await UpdatePatientAsync();
            btnDelete.Click += async (s, e) => await DeletePatientAsync();
            btnClear.Click += (s, e) => ClearForm();

            if (cboGender.Items.Count > 0) cboGender.SelectedIndex = 0;
        }

        private async Task LoadPatientsAsync()
        {
            _allPatients = await _patientRepo.GetAllAsync();
            _phoneSet = _allPatients.Select(p => p.Phone).ToHashSet();
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            string keyword = VietnameseTextHelper.RemoveDiacritics(txtSearch.Text.Trim());

            var filtered = string.IsNullOrEmpty(keyword)
                ? _allPatients
                : _allPatients.Where(p =>
                    VietnameseTextHelper.RemoveDiacritics(p.FullName).Contains(keyword) ||
                    p.Phone.Contains(keyword))
                  .ToList();

            dgvPatients.DataSource = null;
            dgvPatients.DataSource = filtered;
        }

        private void DgvPatients_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvPatients.Rows[e.RowIndex].DataBoundItem is not Patient patient) return;

            _selectedPatientId = patient.Id;
            txtFullName.Text = patient.FullName;
            txtPhone.Text = patient.Phone;
            dtpDob.Value = patient.DateOfBirth ?? DateTime.Today;
            cboGender.SelectedItem = patient.Gender ?? "Nam";
            txtAddress.Text = patient.Address ?? string.Empty;
        }

        private async Task AddPatientAsync()
        {
            string name = txtFullName.Text.Trim();
            string phone = txtPhone.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(phone))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Họ tên và Số điện thoại!");
                return;
            }

            // Kiểm tra trùng SĐT bằng HashSet O(1) trước khi gọi xuống DB
            if (_phoneSet.Contains(phone))
            {
                MessageBox.Show("Số điện thoại này đã tồn tại trong hệ thống!", "Trùng dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var patient = new Patient
            {
                FullName = name,
                Phone = phone,
                DateOfBirth = dtpDob.Value.Date,
                Gender = cboGender.SelectedItem?.ToString(),
                Address = txtAddress.Text.Trim()
            };

            await _patientRepo.AddAsync(patient);
            await LoadPatientsAsync();
            ClearForm();
            MessageBox.Show("Thêm bệnh nhân thành công!");
        }

        private async Task UpdatePatientAsync()
        {
            if (_selectedPatientId is null)
            {
                MessageBox.Show("Vui lòng chọn một bệnh nhân trên bảng để sửa!");
                return;
            }

            try
            {
                var patient = new Patient
                {
                    Id = _selectedPatientId.Value,
                    FullName = txtFullName.Text.Trim(),
                    Phone = txtPhone.Text.Trim(),
                    DateOfBirth = dtpDob.Value.Date,
                    Gender = cboGender.SelectedItem?.ToString(),
                    Address = txtAddress.Text.Trim()
                };

                await _patientRepo.UpdateAsync(patient);
                await LoadPatientsAsync();
                ClearForm();
                MessageBox.Show("Cập nhật thành công!");
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show("Số điện thoại này đã thuộc về bệnh nhân khác!");
            }
        }

        private async Task DeletePatientAsync()
        {
            if (_selectedPatientId is null)
            {
                MessageBox.Show("Vui lòng chọn bệnh nhân cần xóa!");
                return;
            }

            var confirm = MessageBox.Show("Bạn có chắc muốn xóa bệnh nhân này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                await _patientRepo.DeleteAsync(_selectedPatientId.Value);
                await LoadPatientsAsync();
                ClearForm();
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                MessageBox.Show("Không thể xóa bệnh nhân đã có lịch hẹn hoặc hóa đơn!", "Ràng buộc dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        private void ClearForm()
        {
            _selectedPatientId = null;
            txtFullName.Clear();
            txtPhone.Clear();
            txtAddress.Clear();
            dtpDob.Value = DateTime.Today;
            if (cboGender.Items.Count > 0) cboGender.SelectedIndex = 0;
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnOpenBilling_Click(object sender, EventArgs e)
        {

        }
    }
}