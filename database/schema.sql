CREATE DATABASE IF NOT EXISTS clinic_db CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE clinic_db;

-- 1. Bảng Bệnh nhân (Đánh Index/Unique cho Phone để tìm kiếm nhanh)
CREATE TABLE IF NOT EXISTS Patients (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    FullName VARCHAR(100) NOT NULL,
    Phone VARCHAR(20) NOT NULL UNIQUE,
    DateOfBirth DATE NULL,
    Gender VARCHAR(10) NULL,
    Address VARCHAR(255) NULL,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
);

-- 2. Bảng Bác sĩ
CREATE TABLE IF NOT EXISTS Doctors (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    FullName VARCHAR(100) NOT NULL,
    Specialty VARCHAR(100) NOT NULL,
    Phone VARCHAR(20) NULL
);

-- 3. Bảng Lịch hẹn (Đánh Index kép cho thuật toán check trùng lịch bác sĩ)
CREATE TABLE IF NOT EXISTS Appointments (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    PatientId INT NOT NULL,
    DoctorId INT NOT NULL,
    StartTime DATETIME NOT NULL,
    EndTime DATETIME NOT NULL,
    Priority INT NOT NULL DEFAULT 3, -- 1: Cấp cứu, 2: Ưu tiên/Hẹn trước, 3: Thường
    Status VARCHAR(30) NOT NULL DEFAULT 'Scheduled', -- Scheduled, InProgress, Completed, Cancelled
    Notes VARCHAR(255) NULL,
    FOREIGN KEY (PatientId) REFERENCES Patients(Id),
    FOREIGN KEY (DoctorId) REFERENCES Doctors(Id),
    INDEX idx_appointments_doctor_time (DoctorId, StartTime, EndTime)
);

-- 4. Bảng Thuốc
CREATE TABLE IF NOT EXISTS Medicines (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Code VARCHAR(50) NOT NULL UNIQUE,
    Name VARCHAR(150) NOT NULL,
    Unit VARCHAR(30) NOT NULL,
    Price DECIMAL(18, 2) NOT NULL,
    Stock INT NOT NULL DEFAULT 0
);

-- 5. Bảng Hóa đơn & Chi tiết đơn thuốc (Dùng cho ADO.NET Transaction)
CREATE TABLE IF NOT EXISTS Invoices (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    PatientId INT NOT NULL,
    AppointmentId INT NULL,
    TotalAmount DECIMAL(18, 2) NOT NULL,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (PatientId) REFERENCES Patients(Id),
    FOREIGN KEY (AppointmentId) REFERENCES Appointments(Id)
);

CREATE TABLE IF NOT EXISTS InvoiceDetails (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    InvoiceId INT NOT NULL,
    MedicineId INT NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(18, 2) NOT NULL,
    FOREIGN KEY (InvoiceId) REFERENCES Invoices(Id),
    FOREIGN KEY (MedicineId) REFERENCES Medicines(Id)
);

-- Dữ liệu mẫu ban đầu để test
INSERT IGNORE INTO Doctors (FullName, Specialty, Phone) VALUES
('BS. Nguyễn Văn An', 'Nội tổng quát', '0901112221'),
('BS. Trần Thị Bình', 'Nhi khoa', '0901112222');

INSERT IGNORE INTO Patients (FullName, Phone, DateOfBirth, Gender, Address) VALUES
('Lê Minh Tuấn', '0987654321', '1995-05-12', 'Nam', 'Hà Nội'),
('Phạm Thu Hà', '0912345678', '1998-10-20', 'Nữ', 'TP.HCM');

INSERT IGNORE INTO Medicines (Code, Name, Unit, Price, Stock) VALUES
('MED01', 'Paracetamol 500mg', 'Viên', 2000, 500),
('MED02', 'Amoxicillin 500mg', 'Viên', 5000, 300),
('MED03', 'Vitamin C 1000mg', 'Tuýp', 45000, 100);

DROP PROCEDURE IF EXISTS sp_GetRevenueReport;
DELIMITER //
CREATE PROCEDURE sp_GetRevenueReport(IN p_FromDate DATE, IN p_ToDate DATE)
BEGIN
    SELECT 
        DATE(i.CreatedAt) AS ReportDate,
        COUNT(DISTINCT i.Id) AS TotalInvoices,
        COALESCE(SUM(i.TotalAmount), 0) AS TotalRevenue
    FROM Invoices i
    WHERE i.CreatedAt >= p_FromDate 
      AND i.CreatedAt < DATE_ADD(p_ToDate, INTERVAL 1 DAY)
    GROUP BY DATE(i.CreatedAt)
    ORDER BY ReportDate DESC;
END