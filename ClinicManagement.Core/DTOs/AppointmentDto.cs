using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicManagement.Core.DTOs
{
    public class AppointmentDto
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string PatientPhone { get; set; } = string.Empty;
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int Priority { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? Notes { get; set; }

        public string PriorityText => Priority switch
        {
            1 => "1 - Cấp cứu",
            2 => "2 - Ưu tiên",
            _ => "3 - Thường"
        };
    }
}
