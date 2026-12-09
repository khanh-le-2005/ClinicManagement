using System;
using System.Collections.Generic;
using System.Text;
using ClinicManagement.Core.Entities;
using ClinicManagement.Core.Interfaces;
using Dapper;

namespace ClinicManagement.Data.Repositories
{
    public class PatientRepository : IPatientRepository
        {
            private readonly IDbConnectionFactory _connectionFactory;

            public PatientRepository(IDbConnectionFactory connectionFactory)
            {
                _connectionFactory = connectionFactory;
            }

            public async Task<List<Patient>> GetAllAsync()
            {
                const string sql = @"
                SELECT Id, FullName, Phone, DateOfBirth, Gender, Address, CreatedAt
                FROM Patients
                ORDER BY Id DESC;";

                await using var conn = _connectionFactory.CreateConnection();
                var result = await conn.QueryAsync<Patient>(sql);

                return result.ToList();
            }

            public async Task<int> AddAsync(Patient patient)
            {
                const string sql = @"
                INSERT INTO Patients (FullName, Phone, DateOfBirth, Gender, Address)
                VALUES (@FullName, @Phone, @DateOfBirth, @Gender, @Address);
                SELECT LAST_INSERT_ID();";

                await using var conn = _connectionFactory.CreateConnection();
                return await conn.ExecuteScalarAsync<int>(sql, patient);
            }

            public async Task<bool> UpdateAsync(Patient patient)
            {
                const string sql = @"
                UPDATE Patients
                SET FullName = @FullName,
                    Phone = @Phone,
                    DateOfBirth = @DateOfBirth,
                    Gender = @Gender,
                    Address = @Address
                WHERE Id = @Id;";

                await using var conn = _connectionFactory.CreateConnection();
                int rows = await conn.ExecuteAsync(sql, patient);

                return rows > 0;
            }

            public async Task<bool> DeleteAsync(int id)
            {
                const string sql = "DELETE FROM Patients WHERE Id = @Id;";

                await using var conn = _connectionFactory.CreateConnection();
                int rows = await conn.ExecuteAsync(sql, new { Id = id });

                return rows > 0;
            }
        }
}
