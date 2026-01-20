using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4.tests
{
    public class Bai5Tests
    {
        // TC01: Kiểm thử tính điểm trung bình
        [Fact]
        public void TinhDiemTrungBinh_WithValidScores_ReturnsCorrectAverage()
        {
            // Arrange
            var hocVien = new HocVien("HV001", "Nguyen Van A", "Ha Noi", 8, 9, 7);

            // Act
            double diemTB = hocVien.TinhDiemTrungBinh();

            // Assert
            Assert.Equal(8.0, diemTB, 2); // 2 chữ số thập phân
        }

        // TC02: Kiểm thử học viên đủ điều kiện nhận học bổng
        [Fact]
        public void DuDieuKienHocBong_WithQualifiedStudent_ReturnsTrue()
        {
            // Arrange: Điểm TB = 8.5, không có môn nào < 5
            var hocVien = new HocVien("HV001", "Nguyen Van A", "Ha Noi", 8, 9, 8.5);

            // Act
            bool result = hocVien.DuDieuKienHocBong();

            // Assert
            Assert.True(result);
        }

        // TC03: Kiểm thử học viên không đủ điều kiện (điểm TB < 8)
        [Fact]
        public void DuDieuKienHocBong_WithLowAverage_ReturnsFalse()
        {
            // Arrange: Điểm TB = 7.0 < 8.0
            var hocVien = new HocVien("HV002", "Tran Thi B", "HCM", 7, 8, 6);

            // Act
            bool result = hocVien.DuDieuKienHocBong();

            // Assert
            Assert.False(result);
        }

        // TC04: Kiểm thử học viên không đủ điều kiện (có môn < 5)
        [Fact]
        public void DuDieuKienHocBong_WithFailingScore_ReturnsFalse()
        {
            // Arrange: Có môn điểm 4 < 5
            var hocVien = new HocVien("HV003", "Le Van C", "Da Nang", 9, 9, 4);

            // Act
            bool result = hocVien.DuDieuKienHocBong();

            // Assert
            Assert.False(result);
        }

        // TC05: Kiểm thử lọc danh sách học viên nhận học bổng
        [Fact]
        public void LayDanhSachHocBong_WithMultipleStudents_ReturnsQualifiedStudents()
        {
            // Arrange: Tạo danh sách 5 học viên
            var quanLy = new QuanLyHocVien();

            // 2 học viên đủ điều kiện
            quanLy.ThemHocVien(new HocVien("HV001", "Nguyen Van A", "Ha Noi", 8, 9, 8.5));
            quanLy.ThemHocVien(new HocVien("HV002", "Tran Thi B", "HCM", 9, 8, 9));

            // 3 học viên không đủ điều kiện
            quanLy.ThemHocVien(new HocVien("HV003", "Le Van C", "Da Nang", 7, 8, 6));  // Điểm TB < 8
            quanLy.ThemHocVien(new HocVien("HV004", "Pham Thi D", "Hue", 9, 9, 4));    // Có môn < 5
            quanLy.ThemHocVien(new HocVien("HV005", "Hoang Van E", "Can Tho", 6, 7, 5)); // Điểm TB < 8

            // Act
            var danhSachHocBong = quanLy.LayDanhSachHocBong();

            // Assert
            Assert.Equal(2, danhSachHocBong.Count); // Chỉ có 2 học viên đủ điều kiện
            Assert.Contains(danhSachHocBong, hv => hv.MaSo == "HV001");
            Assert.Contains(danhSachHocBong, hv => hv.MaSo == "HV002");
        }

        
        
    }
}
