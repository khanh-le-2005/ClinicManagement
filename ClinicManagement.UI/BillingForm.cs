using ClinicManagement.Core.DTOs;
using ClinicManagement.Core.Entities;
using ClinicManagement.Core.Interfaces;

namespace ClinicManagement.UI
{
    public partial class BillingForm : Form
    {
        private readonly IBillingRepository _billingRepo;
        private readonly IPatientRepository _patientRepo;

        // Dictionary cache thuốc để tra cứu O(1) không cần query lại DB mỗi lần chọn
        private Dictionary<int, Medicine> _medicineCache = new();
        private readonly List<PrescriptionItemDto> _cart = new();

        public BillingForm(IBillingRepository billingRepo, IPatientRepository patientRepo)
        {
            InitializeComponent();
            _billingRepo = billingRepo;
            _patientRepo = patientRepo;

            dtpFrom.Value = DateTime.Today.AddDays(-7);
            dtpTo.Value = DateTime.Today;

            this.Load += async (s, e) => await LoadInitialDataAsync();
            cboMedicine.SelectedIndexChanged += (s, e) => UpdateSelectedMedicineInfo();
            btnAddMed.Click += (s, e) => AddMedicineToCart();
            btnCheckout.Click += async (s, e) => await CheckoutAsync();
            btnReport.Click += async (s, e) => await LoadReportAsync();
        }

        private async Task LoadInitialDataAsync()
        {
            var patients = await _patientRepo.GetAllAsync();
            cboPatient.DataSource = patients;
            cboPatient.DisplayMember = "FullName";
            cboPatient.ValueMember = "Id";

            await RefreshMedicineCacheAsync();
            await LoadReportAsync();
        }

        private async Task RefreshMedicineCacheAsync()
        {
            var medicines = await _billingRepo.GetAllMedicinesAsync();
            _medicineCache = medicines.ToDictionary(m => m.Id);

            cboMedicine.DataSource = medicines;
            cboMedicine.DisplayMember = "Name";
            cboMedicine.ValueMember = "Id";
            UpdateSelectedMedicineInfo();
        }

        private void UpdateSelectedMedicineInfo()
        {
            if (cboMedicine.SelectedValue is int medId && _medicineCache.TryGetValue(medId, out var med))
            {
                lblMedInfo.Text = $"Đơn giá: {med.Price:N0} VNĐ/{med.Unit} | Tồn kho: {med.Stock}";
            }
        }

        private void AddMedicineToCart()
        {
            if (cboMedicine.SelectedValue is not int medId || !_medicineCache.TryGetValue(medId, out var med))
                return;

            int qty = (int)numQty.Value;
            var existing = _cart.FirstOrDefault(x => x.MedicineId == medId);
            int totalQtyAfterAdd = qty + (existing?.Quantity ?? 0);

            if (totalQtyAfterAdd > med.Stock)
            {
                MessageBox.Show($"Tồn kho chỉ còn {med.Stock} {med.Unit}!", "Không đủ hàng",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (existing != null)
                existing.Quantity += qty;
            else
                _cart.Add(new PrescriptionItemDto
                {
                    MedicineId = med.Id,
                    MedicineName = med.Name,
                    Unit = med.Unit,
                    Quantity = qty,
                    UnitPrice = med.Price
                });

            RefreshCartGrid();
        }

        private void RefreshCartGrid()
        {
            dgvCart.DataSource = null;
            dgvCart.DataSource = _cart.ToList();
            decimal total = _cart.Sum(x => x.SubTotal);
            lblTotalAmount.Text = $"Tổng tiền: {total:N0} VNĐ";
        }

        private async Task CheckoutAsync()
        {
            if (cboPatient.SelectedValue is not int patientId)
            {
                MessageBox.Show("Vui lòng chọn bệnh nhân!");
                return;
            }
            if (_cart.Count == 0)
            {
                MessageBox.Show("Đơn thuốc đang trống!");
                return;
            }

            try
            {
                int invoiceId = await _billingRepo.CreateInvoiceWithTransactionAsync(patientId, null, _cart);
                MessageBox.Show($"Xuất hóa đơn #{invoiceId} thành công! Tồn kho đã được cập nhật.",
                    "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);

                _cart.Clear();
                RefreshCartGrid();
                await RefreshMedicineCacheAsync();
                await LoadReportAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Giao dịch thất bại (đã Rollback): {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadReportAsync()
        {
            var data = await _billingRepo.GetRevenueReportAsync(dtpFrom.Value.Date, dtpTo.Value.Date);
            dgvReport.DataSource = null;
            dgvReport.DataSource = data;
        }

        private void cboPatient_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblMedInfo_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void BillingForm_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}