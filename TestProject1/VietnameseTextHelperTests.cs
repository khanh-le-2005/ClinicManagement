using ClinicManagement.Core.Helpers;

namespace ClinicManagement.Tests
{
    public class VietnameseTextHelperTests
    {
        [Theory]
        [InlineData("Lê Minh Tuấn", "le minh tuan")]
        [InlineData("Nguyễn Thị Đẹp", "nguyen thi dep")]
        [InlineData("ĐẶNG VĂN BÌNH", "dang van binh")]
        [InlineData("", "")]
        public void RemoveDiacritics_ShouldNormalizeVietnameseTextCorrectly(string input, string expected)
        {
            // Act
            string actual = VietnameseTextHelper.RemoveDiacritics(input);

            // Assert
            Assert.Equal(expected, actual);
        }
    }
}