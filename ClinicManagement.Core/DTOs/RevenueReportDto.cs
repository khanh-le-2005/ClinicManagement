namespace ClinicManagement.Core.DTOs
{
    public class RevenueReportDto
    {
        public DateTime ReportDate { get; set; }
        public int TotalInvoices { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}