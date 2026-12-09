using System;
using System.Collections.Generic;
using System.Text;
using ClinicManagement.Core.Entities;

namespace ClinicManagement.Core.Services
{
    public class AppointmentScheduler
    {
        // Thuật toán 1: Kiểm tra trùng khung giờ (Interval Overlap Detection)
        public bool HasConflict(DateTime newStart, DateTime newEnd, IEnumerable<Appointment> existingAppointments)
        {
            return existingAppointments
                .Where(a => a.Status != "Cancelled")
                .Any(a => newStart < a.EndTime && newEnd > a.StartTime);
        }

        // Thuật toán 2: Duyệt khoảng trống (Gap Finding) gợi ý khung giờ trống gần nhất trong ngày (08:00 - 17:00)
        public DateTime? SuggestNextAvailableSlot(
            DateTime desiredStart,
            TimeSpan duration,
            IEnumerable<Appointment> doctorAppointmentsOfDay)
        {
            var workStart = desiredStart.Date.AddHours(8);
            var workEnd = desiredStart.Date.AddHours(17);

            DateTime candidate = desiredStart < workStart ? workStart : desiredStart;

            var sorted = doctorAppointmentsOfDay
                .Where(a => a.Status != "Cancelled")
                .OrderBy(a => a.StartTime)
                .ToList();

            foreach (var appt in sorted)
            {
                if (appt.EndTime <= candidate) continue;

                // Nếu khoảng trống đủ lớn cho thời lượng khám -> chốt luôn
                if (candidate.Add(duration) <= appt.StartTime)
                {
                    return candidate.Add(duration) <= workEnd ? candidate : null;
                }

                if (appt.EndTime > candidate)
                {
                    candidate = appt.EndTime;
                }
            }

            return candidate.Add(duration) <= workEnd ? candidate : null;
        }
    }
}
