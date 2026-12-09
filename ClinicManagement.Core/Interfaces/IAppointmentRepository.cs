using System;
using System.Collections.Generic;
using System.Text;
using ClinicManagement.Core.DTOs;
using ClinicManagement.Core.Entities;

namespace ClinicManagement.Core.Interfaces
{
    public interface IAppointmentRepository
    {
        Task<List<Doctor>> GetDoctorsAsync();
        Task<List<AppointmentDto>> GetByDateAsync(DateTime date);
        Task<List<Appointment>> GetByDoctorAndDateAsync(int doctorId, DateTime date);
        Task<int> AddAsync(Appointment appointment);
        Task<bool> UpdateStatusAsync(int id, string status);
    }
}
