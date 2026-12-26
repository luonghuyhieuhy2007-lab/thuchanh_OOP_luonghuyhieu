using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QuanLyCanBoDaiHoc
{
    public abstract class CanBo
    {
        public string HoTen { get; set; } = "";
        public double HeSoLuong { get; set; }
        public double PhuCap { get; protected set; }

        public virtual void Nhap()
        {
            Console.Write("  Họ tên: ");
            HoTen = (Console.ReadLine() ?? "").Trim();

            HeSoLuong = DocSoThucKhongAm("  Hệ số lương: ");
        }

        public abstract double TinhLuong();
        public abstract void HienThi();

        protected static double DocSoThucKhongAm(string loiNhac)
        {
            double val;
            Console.Write(loiNhac);
            while (!double.TryParse(Console.ReadLine(), out val) || val < 0)
            {
                Console.Write("  Giá trị phải >= 0, nhập lại: ");
            }
            return val;
        }

        protected static int DocSoNguyenKhongAm(string loiNhac)
        {
            int val;
            Console.Write(loiNhac);
            while (!int.TryParse(Console.ReadLine(), out val) || val < 0)
            {
                Console.Write("  Giá trị phải >= 0, nhập lại: ");
            }
            return val;
        }
    }

    public sealed class GiangVien : CanBo
    {
        public string Khoa { get; set; } = "";
        public string TrinhDo { get; set; } = "";
        public int SoTietDay { get; set; }

        public override void Nhap()
        {
            base.Nhap();

            Console.Write("  Khoa: ");
            Khoa = (Console.ReadLine() ?? "").Trim();

            Console.Write("  Trình độ (1: Cử nhân, 2: Thạc sĩ, 3: Tiến sĩ): ");
            int chon;
            while (!int.TryParse(Console.ReadLine(), out chon) || chon < 1 || chon > 3)
            {
                Console.Write("  Chỉ chọn 1, 2 hoặc 3: ");
            }

            (TrinhDo, PhuCap) = chon switch
            {
                1 => ("Cử nhân", 300.0),
                2 => ("Thạc sĩ", 500.0),
                _ => ("Tiến sĩ", 1000.0)
            };

            SoTietDay = DocSoNguyenKhongAm("  Số tiết dạy: ");
        }

        public override double TinhLuong()
        {
            return HeSoLuong * 600.0 + PhuCap + SoTietDay * 30.0;
        }

        public override void HienThi()
        {
            Console.WriteLine(
                $"[Giảng viên] {HoTen,-18} | Khoa: {Khoa,-14} | Trình độ: {TrinhDo,-8} | HSL: {HeSoLuong,4:0.##} | PC: {PhuCap,4:0.##} | Tiết: {SoTietDay,3} | Lương: {TinhLuong(),8:0.##}"
            );
        }
    }

    public sealed class NhanVienHanhChinh : CanBo
    {
        public string PhongBan { get; set; } = "";
        public string ChucVu { get; set; } = "";
        public int SoNgayCong { get; set; }

        public override void Nhap()
        {
            base.Nhap();

            Console.Write("  Phòng ban: ");
            PhongBan = (Console.ReadLine() ?? "").Trim();

            Console.Write("  Chức vụ (1: Trưởng phòng, 2: Phó phòng, 3: Nhân viên): ");
            int chon;
            while (!int.TryParse(Console.ReadLine(), out chon) || chon < 1 || chon > 3)
            {
                Console.Write("  Chỉ chọn 1, 2 hoặc 3: ");
            }

            (ChucVu, PhuCap) = chon switch
            {
                1 => ("Trưởng phòng", 2000.0),
                2 => ("Phó phòng", 1000.0),
                _ => ("Nhân viên", 500.0)
            };

            SoNgayCong = DocSoNguyenKhongAm("  Số ngày công: ");
        }

        public override double TinhLuong()
        {
            return HeSoLuong * 600.0 + PhuCap + SoNgayCong * 50.0;
        }

        public override void HienThi()
        {
            Console.WriteLine(
                $"[NVHC      ] {HoTen,-18} | Phòng: {PhongBan,-13} | Chức vụ: {ChucVu,-12} | HSL: {HeSoLuong,4:0.##} | PC: {PhuCap,4:0.##} | Công: {SoNgayCong,2} | Lương: {TinhLuong(),8:0.##}"
            );
        }
    }

    public class QuanLyTruong
    {
        private readonly List<CanBo> _danhSach = new List<CanBo>();

        public void NhapDanhSach()
        {
            Console.Write("Nhập số lượng cán bộ: ");
            int n;
            while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
            {
                Console.Write("Nhập lại số lượng (> 0): ");
            }

            _danhSach.Clear();
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\n--- Cán bộ thứ {i + 1} ---");
                ThemCanBo();
            }
        }

        public void ThemCanBo()
        {
            Console.Write("Chọn loại (1: Giảng viên, 2: Nhân viên hành chính): ");
            int loai;
            while (!int.TryParse(Console.ReadLine(), out loai) || (loai != 1 && loai != 2))
            {
                Console.Write("Chỉ chọn 1 hoặc 2: ");
            }

            CanBo cb = loai == 1 ? new GiangVien() : new NhanVienHanhChinh();
            cb.Nhap();
            _danhSach.Add(cb);
        }

        public void XuatDanhSach(string tieuDe = "DANH SÁCH CÁN BỘ")
        {
            Console.WriteLine($"\n=== {tieuDe} ===");
            if (_danhSach.Count == 0)
            {
                Console.WriteLine("(Danh sách rỗng)");
                return;
            }
            foreach (var cb in _danhSach)
            {
                cb.HienThi();
            }
        }

        public void XuatGiangVienTheoKhoa(string tenKhoa)
        {
            Console.WriteLine($"\n=== GIẢNG VIÊN KHOA '{tenKhoa}' ===");
            var ds = _danhSach
                .OfType<GiangVien>()
                .Where(gv => string.Equals(gv.Khoa, tenKhoa, StringComparison.CurrentCultureIgnoreCase))
                .ToList();

            if (ds.Count == 0)
            {
                Console.WriteLine("(Không có giảng viên nào thuộc khoa này)");
                return;
            }
            foreach (var gv in ds)
            {
                gv.HienThi();
            }
        }

        public double TongLuongPhaiTra()
        {
            return _danhSach.Sum(cb => cb.TinhLuong());
        }

        public void SapXepTheoLuongVaTen()
        {
            _danhSach.Sort((a, b) =>
            {
                int cmpLuong = a.TinhLuong().CompareTo(b.TinhLuong());
                if (cmpLuong != 0) return cmpLuong;
                return string.Compare(a.HoTen, b.HoTen, StringComparison.CurrentCultureIgnoreCase);
            });
        }

        public void TangHeSoLuong(double mucTang = 0.1)
        {
            foreach (var cb in _danhSach)
            {
                cb.HeSoLuong += mucTang;
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            var ql = new QuanLyTruong();
            ql.NhapDanhSach();

            while (true)
            {
                Console.WriteLine("\n--- MENU QUẢN LÝ CÁN BỘ ---");
                Console.WriteLine("1. Xuất danh sách cán bộ");
                Console.WriteLine("2. Xuất danh sách giảng viên khoa X");
                Console.WriteLine("3. Tổng số lương trường phải trả");
                Console.WriteLine("4. Sắp xếp theo lương (bằng lương thì theo tên)");
                Console.WriteLine("5. Tăng hệ số lương cho cán bộ thêm 0.1");
                Console.WriteLine("6. Thêm 1 cán bộ");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn: ");
                string? chon = Console.ReadLine();

                switch (chon)
                {
                    case "1":
                        ql.XuatDanhSach();
                        break;
                    case "2":
                        Console.Write("Nhập tên khoa X: ");
                        ql.XuatGiangVienTheoKhoa((Console.ReadLine() ?? "").Trim());
                        break;
                    case "3":
                        Console.WriteLine($"Tổng lương phải trả: {ql.TongLuongPhaiTra():0.##}");
                        break;
                    case "4":
                        ql.SapXepTheoLuongVaTen();
                        ql.XuatDanhSach("DANH SÁCH SAU KHI SẮP XẾP");
                        break;
                    case "5":
                        ql.TangHeSoLuong(0.1);
                        Console.WriteLine("Đã tăng hệ số lương thêm 0.1 cho toàn bộ cán bộ.");
                        break;
                    case "6":
                        ql.ThemCanBo();
                        Console.WriteLine("Đã thêm 1 cán bộ.");
                        break;
                    case "0":
                        return;
                }
            }
        }
    }
}