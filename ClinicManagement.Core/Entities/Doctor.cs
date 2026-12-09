using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicManagement.Core.Entities
{
    public class Doctor
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Specialty { get; set; } = string.Empty;
        public string? Phone { get; set; }
    }
}
