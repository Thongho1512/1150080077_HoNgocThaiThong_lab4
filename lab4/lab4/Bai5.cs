using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4
{
    // Lớp Học viên
    public class HocVien
    {
        public string MaSo { get; set; }
        public string HoTen { get; set; }
        public string QueQuan { get; set; }
        public double DiemMon1 { get; set; }
        public double DiemMon2 { get; set; }
        public double DiemMon3 { get; set; }

        public HocVien(string maSo, string hoTen, string queQuan,
                       double diemMon1, double diemMon2, double diemMon3)
        {
            MaSo = maSo;
            HoTen = hoTen;
            QueQuan = queQuan;
            DiemMon1 = diemMon1;
            DiemMon2 = diemMon2;
            DiemMon3 = diemMon3;
        }

        // Tính điểm trung bình 3 môn
        public double TinhDiemTrungBinh()
        {
            return (DiemMon1 + DiemMon2 + DiemMon3) / 3.0;
        }

        // Kiểm tra đủ điều kiện nhận học bổng
        // Điều kiện: Điểm TB >= 8.0 và không có môn nào < 5
        public bool DuDieuKienHocBong()
        {
            double diemTB = TinhDiemTrungBinh();

            // Kiểm tra điểm trung bình >= 8.0
            if (diemTB < 8.0)
                return false;

            // Kiểm tra không có môn nào < 5
            if (DiemMon1 < 5 || DiemMon2 < 5 || DiemMon3 < 5)
                return false;

            return true;
        }
    }

    // Lớp quản lý danh sách học viên
    public class QuanLyHocVien
    {
        private List<HocVien> danhSachHocVien;

        public QuanLyHocVien()
        {
            danhSachHocVien = new List<HocVien>();
        }

        // Thêm học viên vào danh sách
        public void ThemHocVien(HocVien hv)
        {
            danhSachHocVien.Add(hv);
        }

        // Lấy danh sách học viên đủ điều kiện nhận học bổng
        public List<HocVien> LayDanhSachHocBong()
        {
            return danhSachHocVien.Where(hv => hv.DuDieuKienHocBong()).ToList();
        }

        // Lấy tổng số học viên
        public int DemSoLuongHocVien()
        {
            return danhSachHocVien.Count;
        }
    }
}
