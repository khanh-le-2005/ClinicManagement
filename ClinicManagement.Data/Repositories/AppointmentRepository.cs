using System;
using System.Collections.Generic;
using System.Text;
using ClinicManagement.Core.DTOs;
using ClinicManagement.Core.Entities;
using ClinicManagement.Core.Interfaces;
using Dapper;

namespace ClinicManagement.Data.Repositories
{
    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public AppointmentRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<List<Doctor>> GetDoctorsAsync()
        {
            const string sql = "SELECT Id, FullName, Specialty, Phone FROM Doctors ORDER BY FullName;";
            await using var conn = _connectionFactory.CreateConnection();
            return (await conn.QueryAsync<Doctor>(sql)).ToList();
        }

        public async Task<List<AppointmentDto>> GetByDateAsync(DateTime date)
        {
            const string sql = @"
                SELECT a.Id, a.PatientId, p.FullName AS PatientName, p.Phone AS PatientPhone,
                       a.DoctorId, d.FullName AS DoctorName,
                       a.StartTime, a.EndTime, a.Priority, a.Status, a.Notes
                FROM Appointments a
                INNER JOIN Patients p ON a.PatientId = p.Id
                INNER JOIN Doctors d ON a.DoctorId = d.Id
                WHERE a.StartTime >= @DayStart AND a.StartTime < @DayEnd
                ORDER BY a.Priority ASC, a.StartTime ASC;";

            await using var conn = _connectionFactory.CreateConnection();
            var list = await conn.QueryAsync<AppointmentDto>(sql, new
            {
                DayStart = date.Date,
                DayEnd = date.Date.AddDays(1)
            });
            return list.ToList();
        }

        public async Task<List<Appointment>> GetByDoctorAndDateAsync(int doctorId, DateTime date)
        {
            const string sql = @"
                SELECT Id, PatientId, DoctorId, StartTime, EndTime, Priority, Status, Notes
                FROM Appointments
                WHERE DoctorId = @DoctorId
                  AND StartTime >= @DayStart AND StartTime < @DayEnd;";

            await using var conn = _connectionFactory.CreateConnection();
            var list = await conn.QueryAsync<Appointment>(sql, new
            {
                DoctorId = doctorId,
                DayStart = date.Date,
                DayEnd = date.Date.AddDays(1)
            });
            return list.ToList();
        }

        public async Task<int> AddAsync(Appointment appointment)
        {
            const string sql = @"
                INSERT INTO Appointments (PatientId, DoctorId, StartTime, EndTime, Priority, Status, Notes)
                VALUES (@PatientId, @DoctorId, @StartTime, @EndTime, @Priority, @Status, @Notes);
                SELECT LAST_INSERT_ID();";

            await using var conn = _connectionFactory.CreateConnection();
            return await conn.ExecuteScalarAsync<int>(sql, appointment);
        }

        public async Task<bool> UpdateStatusAsync(int id, string status)
        {
            const string sql = "UPDATE Appointments SET Status = @Status WHERE Id = @Id;";
            await using var conn = _connectionFactory.CreateConnection();
            return await conn.ExecuteAsync(sql, new { Id = id, Status = status }) > 0;
        }
    }
}
