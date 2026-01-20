using lab4;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bai3.tests
{
    public class Bai4Tests
    {
        // TC01: Kiểm thử tính diện tích hình chữ nhật
        [Fact]
        public void TinhDienTich_WithValidRectangle_ReturnsCorrectArea()
        {
            // Arrange: Tạo hình chữ nhật với điểm trên trái (0,4) và điểm dưới phải (3,0)
            // Width = 3, Height = 4, Area = 12
            var topLeft = new Diem(0, 4);
            var bottomRight = new Diem(3, 0);
            var hcn = new HinhChuNhat(topLeft, bottomRight);

            // Act
            double dienTich = hcn.TinhDienTich();

            // Assert
            Assert.Equal(12, dienTich);
        }

        // TC02: Kiểm thử hai hình chữ nhật giao nhau
        [Fact]
        public void KiemTraGiaoNhau_WithOverlappingRectangles_ReturnsTrue()
        {
            // Arrange
            // HCN1: (0,4) đến (3,0)
            var hcn1 = new HinhChuNhat(new Diem(0, 4), new Diem(3, 0));

            // HCN2: (2,3) đến (5,1) - giao với HCN1
            var hcn2 = new HinhChuNhat(new Diem(2, 3), new Diem(5, 1));

            // Act
            bool result = hcn1.KiemTraGiaoNhau(hcn2);

            // Assert
            Assert.True(result);
        }

        // TC03: Kiểm thử hai hình chữ nhật không giao nhau
        [Fact]
        public void KiemTraGiaoNhau_WithNonOverlappingRectangles_ReturnsFalse()
        {
            // Arrange
            // HCN1: (0,4) đến (2,2)
            var hcn1 = new HinhChuNhat(new Diem(0, 4), new Diem(2, 2));

            // HCN2: (3,3) đến (5,1) - không giao với HCN1
            var hcn2 = new HinhChuNhat(new Diem(3, 3), new Diem(5, 1));

            // Act
            bool result = hcn1.KiemTraGiaoNhau(hcn2);

            // Assert
            Assert.False(result);
        }

        // TC04: Kiểm thử hai hình chữ nhật chạm cạnh (không giao nhau)
        [Fact]
        public void KiemTraGiaoNhau_WithTouchingRectangles_ReturnsFalse()
        {
            // Arrange
            // HCN1: (0,4) đến (2,2)
            var hcn1 = new HinhChuNhat(new Diem(0, 4), new Diem(2, 2));

            // HCN2: (2,3) đến (4,1) - chạm cạnh với HCN1
            var hcn2 = new HinhChuNhat(new Diem(2, 3), new Diem(4, 1));

            // Act
            bool result = hcn1.KiemTraGiaoNhau(hcn2);

            // Assert
            Assert.False(result); // Chỉ chạm cạnh không tính là giao nhau
        }

        
    }
}
