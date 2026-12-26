using System;
using System.Text;

namespace ThucHanhDaHinh
{
    class Nhanvien
    {
        protected string hoTen = "";
        protected string ngaySinh = "";
        protected string diaChi = "";

        public string HoTen
        {
            get => hoTen;
            set => hoTen = value ?? "";
        }

        public string NgaySinh
        {
            get => ngaySinh;
            set => ngaySinh = value ?? "";
        }

        public string DiaChi
        {
            get => diaChi;
            set => diaChi = value ?? "";
        }

        public virtual void Nhap()
        {
            Console.Write("  Họ tên: ");
            hoTen = (Console.ReadLine() ?? "").Trim();

            Console.Write("  Ngày sinh: ");
            ngaySinh = (Console.ReadLine() ?? "").Trim();

            Console.Write("  Địa chỉ: ");
            diaChi = (Console.ReadLine() ?? "").Trim();
        }

        public virtual double tinhluong()
        {
            return 0;
        }

        public virtual void xuat()
        {
            Console.WriteLine($"Họ tên: {hoTen,-22} | Ngày sinh: {ngaySinh,-12} | Địa chỉ: {diaChi,-18}");
        }

        protected static int DocSoNguyenKhongAm(string loiNhac)
        {
            int val;
            Console.Write(loiNhac);
            while (!int.TryParse(Console.ReadLine(), out val) || val < 0)
            {
                Console.Write("  Giá trị không hợp lệ, nhập lại (>= 0): ");
            }
            return val;
        }

        protected static double DocSoThucKhongAm(string loiNhac)
        {
            double val;
            Console.Write(loiNhac);
            while (!double.TryParse(Console.ReadLine(), out val) || val < 0)
            {
                Console.Write("  Giá trị không hợp lệ, nhập lại (>= 0): ");
            }
            return val;
        }
    }

    class NVSX : Nhanvien
    {
        private int sosanpham;

        public int SoSanPham
        {
            get => sosanpham;
            set => sosanpham = value;
        }

        public override void Nhap()
        {
            base.Nhap();
            sosanpham = DocSoNguyenKhongAm("  Số sản phẩm: ");
        }

        public override double tinhluong()
        {
            return sosanpham * 20000.0;
        }

        public override void xuat()
        {
            base.xuat();
            Console.WriteLine($"  [NV Sản xuất] SP: {sosanpham} | Lương: {tinhluong():N0} đ");
        }
    }

    class NVCN : Nhanvien
    {
        private int songaycong;

        public int SoNgayCong
        {
            get => songaycong;
            set => songaycong = value;
        }

        public override void Nhap()
        {
            base.Nhap();
            songaycong = DocSoNguyenKhongAm("  Số ngày công: ");
        }

        public override double tinhluong()
        {
            return songaycong * 50000.0;
        }

        public override void xuat()
        {
            base.xuat();
            Console.WriteLine($"  [NV Công nhật] Ngày công: {songaycong} | Lương: {tinhluong():N0} đ");
        }
    }

    class NVQL : Nhanvien
    {
        private double hesoluong;
        private double luongcoban;

        public double HeSoLuong
        {
            get => hesoluong;
            set => hesoluong = value;
        }

        public double LuongCoBan
        {
            get => luongcoban;
            set => luongcoban = value;
        }

        public override void Nhap()
        {
            base.Nhap();
            hesoluong = DocSoThucKhongAm("  Hệ số lương: ");
            luongcoban = DocSoThucKhongAm("  Lương cơ bản: ");
        }

        public override double tinhluong()
        {
            return hesoluong * luongcoban;
        }

        public override void xuat()
        {
            base.xuat();
            Console.WriteLine($"  [NV Quản lý] HSL: {hesoluong:0.##} | LCB: {luongcoban:N0} đ | Lương: {tinhluong():N0} đ");
        }
    }

    class DSNV
    {
        private int soluongnv;
        private Nhanvien[] ds = Array.Empty<Nhanvien>();

        public void Nhap_ds()
        {
            soluongnv = DocSoLuongNV("Nhập số lượng nhân viên: ");
            ds = new Nhanvien[soluongnv];

            for (int i = 0; i < soluongnv; i++)
            {
                Console.WriteLine($"\n--- Nhân viên thứ {i + 1} ---");
                Console.WriteLine("1. Nhân viên sản xuất | 2. Nhân viên công nhật | 3. Nhân viên quản lý");
                int loai;
                Console.Write("Chọn loại: ");
                while (!int.TryParse(Console.ReadLine(), out loai) || loai < 1 || loai > 3)
                {
                    Console.Write("Chọn lại (1-3): ");
                }

                Nhanvien nv = loai switch
                {
                    1 => new NVSX(),
                    2 => new NVCN(),
                    _ => new NVQL()
                };

                nv.Nhap();
                ds[i] = nv;
            }
        }

        public void xuat_ds()
        {
            Console.WriteLine("\n=== DANH SÁCH NHÂN VIÊN ===");
            foreach (var nv in ds)
            {
                nv.xuat();
            }
        }

        public void xuatluong()
        {
            Console.WriteLine("\n=== BẢNG LƯƠNG NHÂN VIÊN ===");
            double tongLuong = 0;
            foreach (var nv in ds)
            {
                double luong = nv.tinhluong();
                tongLuong += luong;
                Console.WriteLine($"{nv.HoTen,-24} | Lương: {luong:N0} đ");
            }
            Console.WriteLine($"Tổng lương công ty: {tongLuong:N0} đ");
        }

        private static int DocSoLuongNV(string loiNhac)
        {
            int val;
            Console.Write(loiNhac);
            while (!int.TryParse(Console.ReadLine(), out val) || val <= 0)
            {
                Console.Write("Nhập lại số lượng (> 0): ");
            }
            return val;
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            DSNV dsnv = new DSNV();
            dsnv.Nhap_ds();
            dsnv.xuat_ds();
            dsnv.xuatluong();
        }
    }
}