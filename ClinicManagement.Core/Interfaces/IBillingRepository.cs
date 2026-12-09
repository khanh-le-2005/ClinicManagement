using ClinicManagement.Core.DTOs;
using ClinicManagement.Core.Entities;

namespace ClinicManagement.Core.Interfaces
{
    public interface IBillingRepository
    {
        Task<List<Medicine>> GetAllMedicinesAsync();
        Task<int> CreateInvoiceWithTransactionAsync(int patientId, int? appointmentId, List<PrescriptionItemDto> items);
        Task<List<RevenueReportDto>> GetRevenueReportAsync(DateTime fromDate, DateTime toDate);
    }
}