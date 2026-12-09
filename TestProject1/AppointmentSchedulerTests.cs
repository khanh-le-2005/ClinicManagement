using ClinicManagement.Core.Entities;
using ClinicManagement.Core.Services;
namespace ClinicManagement.Tests
{
    public class AppointmentSchedulerTests
    {
        private readonly AppointmentScheduler _scheduler = new();

        [Fact]
        public void HasConflict_WhenOverlappingTime_ReturnsTrue()
        {
            // Arrange: Bác sĩ đã có lịch từ 09:00 - 09:30
            var day = new DateTime(2026, 12, 10);
            var existing = new List<Appointment>
            {
                new() { StartTime = day.AddHours(9), EndTime = day.AddHours(9.5), Status = "Scheduled" }
            };

            // Act: Thử đặt lịch mới từ 09:15 - 09:45 (bị đè vào lịch cũ)
            bool result = _scheduler.HasConflict(day.AddHours(9.25), day.AddHours(9.75), existing);

            // Assert: Phải báo trùng (true)
            Assert.True(result);
        }

        [Fact]
        public void HasConflict_WhenBackToBackOrCancelled_ReturnsFalse()
        {
            // Arrange: Có lịch 09:00 - 09:30 và 1 lịch 10:00 - 10:30 nhưng đã Cancelled
            var day = new DateTime(2026, 12, 10);
            var existing = new List<Appointment>
            {
                new() { StartTime = day.AddHours(9), EndTime = day.AddHours(9.5), Status = "Scheduled" },
                new() { StartTime = day.AddHours(10), EndTime = day.AddHours(10.5), Status = "Cancelled" }
            };

            // Act: Đặt sát giờ 09:30 - 10:00, hoặc đặt đè vào lịch đã hủy 10:00 - 10:30
            bool backToBack = _scheduler.HasConflict(day.AddHours(9.5), day.AddHours(10), existing);
            bool onCancelled = _scheduler.HasConflict(day.AddHours(10), day.AddHours(10.5), existing);

            // Assert: Không được tính là trùng (false)
            Assert.False(backToBack);
            Assert.False(onCancelled);
        }

        [Fact]
        public void SuggestNextAvailableSlot_WhenBusyMorning_ReturnsFirstFreeGap()
        {
            // Arrange: Kẹt 2 ca liên tiếp 09:00-09:30 và 09:30-10:00
            var day = new DateTime(2026, 12, 10);
            var existing = new List<Appointment>
            {
                new() { StartTime = day.AddHours(9), EndTime = day.AddHours(9.5), Status = "Scheduled" },
                new() { StartTime = day.AddHours(9.5), EndTime = day.AddHours(10), Status = "Scheduled" }
            };

            // Act: Muốn đặt 30 phút lúc 09:00
            DateTime? suggested = _scheduler.SuggestNextAvailableSlot(day.AddHours(9), TimeSpan.FromMinutes(30), existing);

            // Assert: Phải gợi ý đúng 10:00
            Assert.Equal(day.AddHours(10), suggested);
        }

        [Fact]
        public void SuggestNextAvailableSlot_WhenFullDay_ReturnsNull()
        {
            // Arrange: Kín lịch từ 08:00 đến 17:00
            var day = new DateTime(2026, 12, 10);
            var existing = new List<Appointment>
            {
                new() { StartTime = day.AddHours(8), EndTime = day.AddHours(17), Status = "Scheduled" }
            };

            // Act
            DateTime? suggested = _scheduler.SuggestNextAvailableSlot(day.AddHours(9), TimeSpan.FromMinutes(30), existing);

            // Assert: Không còn chỗ trống -> trả về null
            Assert.Null(suggested);
        }
    }
}