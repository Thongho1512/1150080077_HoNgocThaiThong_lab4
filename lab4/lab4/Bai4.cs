using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4
{
    // Lớp Điểm trong không gian 2D
    public class Diem
    {
        public double X { get; set; }
        public double Y { get; set; }

        public Diem(double x, double y)
        {
            X = x;
            Y = y;
        }
    }

    // Lớp Hình Chữ Nhật
    public class HinhChuNhat
    {
        private Diem topLeft;      // Điểm trên bên trái
        private Diem bottomRight;  // Điểm dưới bên phải

        public HinhChuNhat(Diem topLeft, Diem bottomRight)
        {
            this.topLeft = topLeft;
            this.bottomRight = bottomRight;
        }

        // Tính diện tích hình chữ nhật
        public double TinhDienTich()
        {
            double width = Math.Abs(bottomRight.X - topLeft.X);
            double height = Math.Abs(topLeft.Y - bottomRight.Y);
            return width * height;
        }

        // Kiểm tra hai hình chữ nhật có giao nhau không
        public bool KiemTraGiaoNhau(HinhChuNhat other)
        {
            // Hai hình chữ nhật KHÔNG giao nhau khi:
            // - HCN1 nằm hoàn toàn bên trái HCN2
            // - HCN1 nằm hoàn toàn bên phải HCN2
            // - HCN1 nằm hoàn toàn phía trên HCN2
            // - HCN1 nằm hoàn toàn phía dưới HCN2

            if (this.bottomRight.X <= other.topLeft.X ||      // HCN1 nằm bên trái HCN2
                this.topLeft.X >= other.bottomRight.X ||      // HCN1 nằm bên phải HCN2
                this.bottomRight.Y >= other.topLeft.Y ||      // HCN1 nằm phía dưới HCN2
                this.topLeft.Y <= other.bottomRight.Y)        // HCN1 nằm phía trên HCN2
            {
                return false;
            }

            return true; // Ngược lại thì giao nhau
        }
    }
}
