using System;
using Xunit; // Ensure Xunit is imported
using lab4;  // This points to your main logic namespace

namespace bai3.tests
{
    public class TestBai3
    {
        // TC01: Kiểm thử khởi tạo số âm
        [Fact]
        public void Constructor_WithNegativeNumber_ThrowsArgumentException()
        {
            // Use the full namespace to avoid CS0118
            var exception = Assert.Throws<ArgumentException>(() => new lab4.bai3(-5));
            Assert.Equal("Incorrect Value", exception.Message);
        }

        // TC02: Kiểm thử chuyển sang nhị phân
        [Fact]
        public void ConvertDecimalToAnother_ToBinary_ReturnsCorrectValue()
        {
            // Rename local variable from 'bai3' to 'converter'
            var converter = new lab4.bai3(10);

            string result = converter.ConvertDecimalToAnother(2);

            Assert.Equal("1010", result);
        }

        // TC03: Kiểm thử chuyển sang bát phân
        [Fact]
        public void ConvertDecimalToAnother_ToOctal_ReturnsCorrectValue()
        {
            var converter = new lab4.bai3(64);

            string result = converter.ConvertDecimalToAnother(8);

            Assert.Equal("100", result);
        }

        // TC04: Kiểm thử chuyển sang thập lục phân
        [Fact]
        public void ConvertDecimalToAnother_ToHexadecimal_ReturnsCorrectValue()
        {
            var converter = new lab4.bai3(255);

            string result = converter.ConvertDecimalToAnother(16);

            Assert.Equal("FF", result);
        }

        // TC05: Kiểm thử base không hợp lệ
        [Fact]
        public void ConvertDecimalToAnother_WithInvalidRadix_ThrowsArgumentException()
        {
            var converter = new lab4.bai3(10);

            // CS0619 Fix: Assert.Throws is fine here because the method is NOT async.
            // The error usually triggers if the compiler thinks you're passing a Task.
            var exception = Assert.Throws<ArgumentException>(() => converter.ConvertDecimalToAnother(17));
            Assert.Equal("Invalid bai3", exception.Message);
        }
    }
}