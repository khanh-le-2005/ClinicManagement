using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicManagement.Core.Entities
{
    public class Appointment
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int Priority { get; set; } = 3; // 1: Cấp cứu, 2: Ưu tiên, 3: Thường
        public string Status { get; set; } = "Scheduled";
        public string? Notes { get; set; }
    }
}
