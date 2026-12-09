using System;
using System.Collections.Generic;
using System.Text;
using ClinicManagement.Core.Entities;
namespace ClinicManagement.Core.Interfaces
{
    public interface IPatientRepository
    {
        Task<List<Patient>> GetAllAsync();
        Task<int> AddAsync(Patient patient);
        Task<bool> UpdateAsync(Patient patient);
        Task<bool> DeleteAsync(int id);

    }
}
