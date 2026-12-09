# Clinic Management System (WinForms + MySQL + Docker)

Ứng dụng Desktop quản lý phòng khám xây dựng bằng **C# WinForms (.NET)** theo kiến trúc phân lớp (**Core – Data – UI – Tests**), kết hợp **Dapper**, **ADO.NET thuần**, **Docker MySQL** và các cấu trúc dữ liệu – thuật toán thực tế.



## Công nghệ & Kỹ thuật sử dụng

Framework & UI:** C# (.NET 10 / .NET 8 LTS), Windows Forms, Dependency Injection (`Microsoft.Extensions.DependencyInjection`), `async/await` tránh đơ giao diện.
   Database & Data Access:** MySQL 8.4 (chạy qua Docker), **Dapper** (CRUD & JOIN tối ưu Index), **ADO.NET thuần** (`DbTransaction`, `DbCommand`, `DbDataReader`) cho nghiệp vụ Transaction và Stored Procedure.
   Testing:** xUnit (`ClinicManagement.Tests`).


## Điểm nhấn kỹ thuật (Architecture & DSA)

1.   ADO.NET thuần & ACID Transaction:**
     Quy trình **Kê đơn & Thanh toán (`BillingRepository`)** sử dụng `DbTransaction` để tạo hóa đơn, lưu chi tiết đơn thuốc và trừ tồn kho thuốc (`WHERE Id = @MedicineId AND Stock >= @Qty`). Nếu có bất kỳ thuốc nào hết hàng, toàn bộ giao dịch sẽ tự động `Rollback`.
     Thống kê doanh thu gọi Stored Procedure `sp_GetRevenueReport` và đọc dữ liệu qua `DbDataReader`.
2.   Tối ưu truy vấn SQL:**
     Đánh `UNIQUE` và `INDEX` trên cột `Phone` và cặp `(DoctorId, StartTime, EndTime)` giúp truy vấn lịch khám theo bác sĩ và ngày đạt hiệu suất cao.
3.   Data Structures & Algorithms (DSA):**
     `HashSet<string>`: Kiểm tra trùng số điện thoại bệnh nhân với độ phức tạp $O(1)$.
     `Dictionary<int, Medicine>`: Cache danh mục thuốc trên RAM giúp tra cứu giá và tồn kho $O(1)$ khi kê đơn.
     `PriorityQueue`: Hàng đợi khám bệnh theo thứ tự ưu tiên (`1 - Cấp cứu` $\rightarrow$ `2 - Ưu tiên` $\rightarrow$ `3 - Thường`, cùng mức ưu tiên sẽ xét giờ hẹn sớm hơn).
      Interval Overlap Detection & Gap Finding (`AppointmentScheduler`):** Tự động phát hiện lịch hẹn trùng bác sĩ và duyệt khoảng trống trong ngày (08:00–17:00) để gợi ý khung giờ trống gần nhất.
      Vietnamese Text Normalization:** Chuẩn hóa chuỗi tiếng Việt không dấu hỗ trợ tìm kiếm nhanh bệnh nhân trên RAM.


## cách chạy ứng dụng

### Yêu cầu môi trường
  [.NET SDK (8.0 hoặc 10.0)](https://dotnet.microsoft.com/download)
  [Docker Desktop](https://www.docker.com/products/docker-desktop/) *(không cần cài MySQL trực tiếp lên máy)*

### Bước 1: Clone repository
```bash
git clone https://github.com/<ten-github-cua-ban>/ClinicManagement.git
cd ClinicManagement

### Khởi động Database MySQL bằng Docker Compose
chạy lệnh: 
    docker compose up -d

### chạy unit test và chạy ứng dụng

# Chạy kiểm thử tự động các thuật toán xếp
    dotnet test

# Chạy ứng dụng WinForms
     dotnet run --project ClinicManagement.UI