using System;
using System.Text;

namespace QuanLyLuongABC
{
    class NhanVien
    {
        // Dữ liệu tĩnh dùng chung cho mọi nhân viên
        public static double LuongCoBan { get; set; } = 1800000;

        public string HoTen { get; set; } = "";
        public string QueQuan { get; set; } = "";
        public double HeSoLuong { get; set; }

        public NhanVien() { }

        public NhanVien(string hoTen, string queQuan, double heSoLuong)
        {
            HoTen = hoTen;
            QueQuan = queQuan;
            HeSoLuong = heSoLuong;
        }

        public void Nhap()
        {
            Console.Write("  Họ tên: ");
            HoTen = (Console.ReadLine() ?? "").Trim();

            Console.Write("  Quê quán: ");
            QueQuan = (Console.ReadLine() ?? "").Trim();

            Console.Write("  Hệ số lương: ");
            while (!double.TryParse(Console.ReadLine(), out double hsl) || hsl < 0)
            {
                Console.Write("  Hệ số lương không hợp lệ, nhập lại: ");
            }
            // Gán lại qua vòng lặp để đảm bảo giá trị hợp lệ
            Console.SetCursorPosition(0, Console.CursorTop);
        }

        public void NhapThongTin(int index)
        {
            Console.WriteLine($"--- Nhập nhân viên thứ {index + 1} ---");
            Console.Write("  Họ tên: ");
            HoTen = (Console.ReadLine() ?? "").Trim();

            Console.Write("  Quê quán: ");
            QueQuan = (Console.ReadLine() ?? "").Trim();

            double hsl;
            Console.Write("  Hệ số lương: ");
            while (!double.TryParse(Console.ReadLine(), out hsl) || hsl < 0)
            {
                Console.Write("  Nhập lại hệ số lương (>= 0): ");
            }
            HeSoLuong = hsl;
        }

        public double TinhLuong()
        {
            return HeSoLuong * LuongCoBan;
        }

        public void HienThi()
        {
            Console.WriteLine(
                $"Họ tên: {HoTen,-25} | Quê quán: {QueQuan,-18} | HSL: {HeSoLuong,5:0.##} | Lương: {TinhLuong(),14:N0} VNĐ"
            );
        }
    }

    class QuanLy
    {
        private NhanVien[] ds = Array.Empty<NhanVien>();

        public void NhapDanhSach()
        {
            Console.Write("Nhập lương cơ bản chung của công ty (VNĐ): ");
            double lcb;
            while (!double.TryParse(Console.ReadLine(), out lcb) || lcb < 0)
            {
                Console.Write("Nhập lại lương cơ bản (>= 0): ");
            }
            NhanVien.LuongCoBan = lcb;

            Console.Write("Nhập số lượng nhân viên: ");
            int n;
            while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
            {
                Console.Write("Nhập lại số lượng (> 0): ");
            }

            ds = new NhanVien[n];
            for (int i = 0; i < n; i++)
            {
                ds[i] = new NhanVien();
                ds[i].NhapThongTin(i);
            }
        }

        public void HienThiVaTinhLuong()
        {
            if (ds.Length == 0)
            {
                Console.WriteLine("Danh sách rỗng.");
                return;
            }

            Console.WriteLine("\n=== DANH SÁCH LƯƠNG NHÂN VIÊN ===");
            foreach (var nv in ds)
            {
                nv.HienThi();
            }
        }

        public void LietKeHeSoLuongCaoNhat()
        {
            if (ds.Length == 0)
            {
                Console.WriteLine("Danh sách rỗng.");
                return;
            }

            double maxHsl = ds[0].HeSoLuong;
            for (int i = 1; i < ds.Length; i++)
            {
                if (ds[i].HeSoLuong > maxHsl)
                {
                    maxHsl = ds[i].HeSoLuong;
                }
            }

            Console.WriteLine($"\n=== NHÂN VIÊN CÓ HỆ SỐ LƯƠNG CAO NHẤT ({maxHsl:0.##}) ===");
            foreach (var nv in ds)
            {
                if (Math.Abs(nv.HeSoLuong - maxHsl) < 1e-9)
                {
                    nv.HienThi();
                }
            }
        }

        public void SapXepTangDanTheoHoTen()
        {
            if (ds.Length == 0)
            {
                Console.WriteLine("Danh sách rỗng.");
                return;
            }

            // Bubble sort trên mảng ds để giữ đúng cấu trúc mảng theo hướng dẫn
            for (int i = 0; i < ds.Length - 1; i++)
            {
                for (int j = i + 1; j < ds.Length; j++)
                {
                    if (string.Compare(ds[i].HoTen, ds[j].HoTen, StringComparison.CurrentCultureIgnoreCase) > 0)
                    {
                        (ds[i], ds[j]) = (ds[j], ds[i]);
                    }
                }
            }

            Console.WriteLine("\n=== DANH SÁCH SAU KHI SẮP XẾP TĂNG DẦN THEO HỌ TÊN ===");
            foreach (var nv in ds)
            {
                nv.HienThi();
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            QuanLy ql = new QuanLy();
            ql.NhapDanhSach();
            ql.HienThiVaTinhLuong();
            ql.LietKeHeSoLuongCaoNhat();
            ql.SapXepTangDanTheoHoTen();
        }
    }
}