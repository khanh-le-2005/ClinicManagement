using System.Data;
using System.Data.Common;
using ClinicManagement.Core.DTOs;
using ClinicManagement.Core.Entities;
using ClinicManagement.Core.Interfaces;
using Dapper;

namespace ClinicManagement.Data.Repositories
{
    public class BillingRepository : IBillingRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public BillingRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<List<Medicine>> GetAllMedicinesAsync()
        {
            const string sql = "SELECT Id, Code, Name, Unit, Price, Stock FROM Medicines ORDER BY Name;";
            await using var conn = _connectionFactory.CreateConnection();
            return (await conn.QueryAsync<Medicine>(sql)).ToList();
        }

        // ADO.NET thuần + Transaction đảm bảo ACID: Tạo hóa đơn + Chi tiết + Trừ tồn kho
        public async Task<int> CreateInvoiceWithTransactionAsync(int patientId, int? appointmentId, List<PrescriptionItemDto> items)
        {
            await using var conn = _connectionFactory.CreateConnection();
            await conn.OpenAsync();
            await using var transaction = await conn.BeginTransactionAsync();

            try
            {
                decimal totalAmount = items.Sum(i => i.SubTotal);

                // 1. Tạo Hóa đơn
                await using var cmdInvoice = conn.CreateCommand();
                cmdInvoice.Transaction = transaction;
                cmdInvoice.CommandText = @"
                    INSERT INTO Invoices (PatientId, AppointmentId, TotalAmount)
                    VALUES (@PatientId, @AppointmentId, @TotalAmount);
                    SELECT LAST_INSERT_ID();";
                AddParam(cmdInvoice, "@PatientId", patientId);
                AddParam(cmdInvoice, "@AppointmentId", (object?)appointmentId ?? DBNull.Value);
                AddParam(cmdInvoice, "@TotalAmount", totalAmount);

                int invoiceId = Convert.ToInt32(await cmdInvoice.ExecuteScalarAsync());

                // 2. Trừ tồn kho an toàn & Lưu chi tiết đơn thuốc
                foreach (var item in items)
                {
                    await using var cmdStock = conn.CreateCommand();
                    cmdStock.Transaction = transaction;
                    cmdStock.CommandText = @"
                        UPDATE Medicines
                        SET Stock = Stock - @Qty
                        WHERE Id = @MedicineId AND Stock >= @Qty;";
                    AddParam(cmdStock, "@Qty", item.Quantity);
                    AddParam(cmdStock, "@MedicineId", item.MedicineId);

                    int affected = await cmdStock.ExecuteNonQueryAsync();
                    if (affected == 0)
                    {
                        throw new InvalidOperationException($"Thuốc '{item.MedicineName}' không đủ tồn kho!");
                    }

                    await using var cmdDetail = conn.CreateCommand();
                    cmdDetail.Transaction = transaction;
                    cmdDetail.CommandText = @"
                        INSERT INTO InvoiceDetails (InvoiceId, MedicineId, Quantity, UnitPrice)
                        VALUES (@InvoiceId, @MedicineId, @Quantity, @UnitPrice);";
                    AddParam(cmdDetail, "@InvoiceId", invoiceId);
                    AddParam(cmdDetail, "@MedicineId", item.MedicineId);
                    AddParam(cmdDetail, "@Quantity", item.Quantity);
                    AddParam(cmdDetail, "@UnitPrice", item.UnitPrice);

                    await cmdDetail.ExecuteNonQueryAsync();
                }

                await transaction.CommitAsync();
                return invoiceId;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // ADO.NET thuần gọi Stored Procedure + DbDataReader
        public async Task<List<RevenueReportDto>> GetRevenueReportAsync(DateTime fromDate, DateTime toDate)
        {
            await using var conn = _connectionFactory.CreateConnection();
            await conn.OpenAsync();

            await using var cmd = conn.CreateCommand();
            cmd.CommandText = "sp_GetRevenueReport";
            cmd.CommandType = CommandType.StoredProcedure;
            AddParam(cmd, "p_FromDate", fromDate.Date);
            AddParam(cmd, "p_ToDate", toDate.Date);

            var result = new List<RevenueReportDto>();
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                result.Add(new RevenueReportDto
                {
                    ReportDate = reader.GetDateTime(reader.GetOrdinal("ReportDate")),
                    TotalInvoices = reader.GetInt32(reader.GetOrdinal("TotalInvoices")),
                    TotalRevenue = reader.GetDecimal(reader.GetOrdinal("TotalRevenue"))
                });
            }

            return result;
        }

        private static void AddParam(DbCommand cmd, string name, object value)
        {
            var param = cmd.CreateParameter();
            param.ParameterName = name;
            param.Value = value;
            cmd.Parameters.Add(param);
        }
    }
}