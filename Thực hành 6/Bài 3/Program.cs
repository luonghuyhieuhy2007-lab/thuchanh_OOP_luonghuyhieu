using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyLuongUTEHY
{
    public class CanBo
    {
        protected string hoTen = "";
        protected string queQuan = "";
        protected double heSoLuong;
        protected double luongCoBan;

        public string HoTen
        {
            get => hoTen;
            set => hoTen = value ?? "";
        }

        public string QueQuan
        {
            get => queQuan;
            set => queQuan = value ?? "";
        }

        public double HeSoLuong
        {
            get => heSoLuong;
            set => heSoLuong = value;
        }

        public double LuongCoBan
        {
            get => luongCoBan;
            set => luongCoBan = value;
        }

        public CanBo() { }

        public CanBo(string hoTen, string queQuan, double heSoLuong, double luongCoBan)
        {
            this.hoTen = hoTen;
            this.queQuan = queQuan;
            this.heSoLuong = heSoLuong;
            this.luongCoBan = luongCoBan;
        }

        public virtual void Nhap()
        {
            Console.Write("  Họ tên: ");
            hoTen = (Console.ReadLine() ?? "").Trim();

            Console.Write("  Quê quán: ");
            queQuan = (Console.ReadLine() ?? "").Trim();

            heSoLuong = DocSoThucKhongAm("  Hệ số lương: ");
            luongCoBan = DocSoThucKhongAm("  Lương cơ bản: ");
        }

        public virtual double TinhLuong()
        {
            return heSoLuong * luongCoBan;
        }

        public virtual string DinhDangTab()
        {
            return $"{hoTen}\t{queQuan}\t{heSoLuong:0.##}\t{luongCoBan:N0}\t{TinhLuong():N0}";
        }

        protected static double DocSoThucKhongAm(string loiNhac)
        {
            double val;
            Console.Write(loiNhac);
            while (!double.TryParse(Console.ReadLine(), out val) || val < 0)
            {
                Console.Write("  Không hợp lệ, nhập lại (>= 0): ");
            }
            return val;
        }
    }

    public class GiaoVien : CanBo
    {
        public GiaoVien() : base() { }

        public GiaoVien(string hoTen, string queQuan, double heSoLuong, double luongCoBan)
            : base(hoTen, queQuan, heSoLuong, luongCoBan) { }

        public override double TinhLuong()
        {
            return heSoLuong * luongCoBan * 1.4;
        }
    }

    public class NhanVienHanhChinh : CanBo
    {
        public NhanVienHanhChinh() : base() { }

        public NhanVienHanhChinh(string hoTen, string queQuan, double heSoLuong, double luongCoBan)
            : base(hoTen, queQuan, heSoLuong, luongCoBan) { }

        public override double TinhLuong()
        {
            return heSoLuong * luongCoBan + 300000.0;
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.Write("Nhập số lượng cán bộ: ");
            int n;
            while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
            {
                Console.Write("Nhập lại số lượng (> 0): ");
            }

            List<CanBo> danhSach = new List<CanBo>();

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\n--- Cán bộ thứ {i + 1} ---");
                Console.Write("Chọn loại (1: Giáo viên, 2: Nhân viên hành chính): ");
                int loai;
                while (!int.TryParse(Console.ReadLine(), out loai) || (loai != 1 && loai != 2))
                {
                    Console.Write("Chỉ chọn 1 hoặc 2: ");
                }

                CanBo cb = loai == 1 ? new GiaoVien() : new NhanVienHanhChinh();
                cb.Nhap();
                danhSach.Add(cb);
            }

            Console.WriteLine("\nHọ tên\tQuê quán\tHệ số lương\tLương cơ bản\tLương");
            foreach (CanBo cb in danhSach)
            {
                Console.WriteLine(cb.DinhDangTab());
            }
        }
    }
}