using System;
using System.Collections.Generic;
using System.Text;

namespace Bài_5
{
    public abstract class NguoiLamViec
    {
        protected string hoTen;
        protected double luongCoBan;

        public string HoTen
        {
            get { return hoTen; }
            set { hoTen = value; }
        }

        public double LuongCoBan
        {
            get { return luongCoBan; }
            set { luongCoBan = value >= 0 ? value : 0; }
        }

        public NguoiLamViec()
        {
            hoTen = "";
            luongCoBan = 0;
        }

        public NguoiLamViec(string hoTen, double luongCoBan)
        {
            this.hoTen = hoTen;
            LuongCoBan = luongCoBan;
        }

        public virtual void Nhap()
        {
            Console.Write("Nhap ho ten: ");
            hoTen = Console.ReadLine();

            double lcb;
            do
            {
                Console.Write("Nhap luong co ban (>= 0): ");
            } while (!double.TryParse(Console.ReadLine(), out lcb) || lcb < 0);
            luongCoBan = lcb;
        }

        public abstract double TinhThuNhap();

        public virtual void Xuat()
        {
            Console.Write($"Ho ten: {hoTen} | Luong co ban: {luongCoBan:N0} | Thu nhap: {TinhThuNhap():N0}");
        }
    }

    public class NhanVien : NguoiLamViec
    {
        private string phongBan;

        public string PhongBan
        {
            get { return phongBan; }
            set { phongBan = value; }
        }

        public NhanVien() : base()
        {
            phongBan = "";
        }

        public NhanVien(string hoTen, string phongBan, double luongCoBan)
            : base(hoTen, luongCoBan)
        {
            this.phongBan = phongBan;
        }

        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Nhap phong ban: ");
            phongBan = Console.ReadLine();
        }

        public override double TinhThuNhap()
        {
            return luongCoBan * 500;
        }

        public override void Xuat()
        {
            Console.Write("[Nhan vien] ");
            base.Xuat();
            Console.WriteLine($" | Phong ban: {phongBan}");
        }
    }
    public class NguoiQuanLy : NguoiLamViec
    {
        private string chucDanh;
        private double phuCapTrachNhiem;

        public string ChucDanh
        {
            get { return chucDanh; }
            set { chucDanh = value; }
        }

        public double PhuCapTrachNhiem
        {
            get { return phuCapTrachNhiem; }
            set { phuCapTrachNhiem = value >= 0 ? value : 0; }
        }

        public NguoiQuanLy() : base()
        {
            chucDanh = "";
            phuCapTrachNhiem = 0;
        }

        public NguoiQuanLy(string hoTen, string chucDanh, double luongCoBan, double phuCapTrachNhiem)
            : base(hoTen, luongCoBan)
        {
            this.chucDanh = chucDanh;
            PhuCapTrachNhiem = phuCapTrachNhiem;
        }

        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Nhap chuc danh: ");
            chucDanh = Console.ReadLine();

            double pc;
            do
            {
                Console.Write("Nhap phu cap trach nhiem (>= 0): ");
            } while (!double.TryParse(Console.ReadLine(), out pc) || pc < 0);
            phuCapTrachNhiem = pc;
        }

        public override double TinhThuNhap()
        {
            return luongCoBan * 500 + phuCapTrachNhiem;
        }

        public override void Xuat()
        {
            Console.Write("[Quan ly]   ");
            base.Xuat();
            Console.WriteLine($" | Chuc danh: {chucDanh} | Phu cap: {phuCapTrachNhiem:N0}");
        }
    }

    public class QuanLyCongTy
    {
        private List<NguoiLamViec> danhSach;

        public QuanLyCongTy()
        {
            danhSach = new List<NguoiLamViec>();
        }

        public void NhapDanhSach()
        {
            int n;
            do
            {
                Console.Write("Nhap so luong nguoi lam viec can them: ");
            } while (!int.TryParse(Console.ReadLine(), out n) || n <= 0);

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\nNhap nguoi thu {i + 1}");
                int loai;
                do
                {
                    Console.WriteLine("Chon loai: 1. Nhan vien | 2. Nguoi quan ly");
                    Console.Write("Lua chon (1/2): ");
                } while (!int.TryParse(Console.ReadLine(), out loai) || (loai != 1 && loai != 2));

                NguoiLamViec nguoi;
                if (loai == 1)
                    nguoi = new NhanVien();
                else 
                    nguoi = new NguoiQuanLy();
               
                nguoi.Nhap();
                danhSach.Add(nguoi);
            }
        }

        public void XuatDanhSachVaThuNhap()
        {
            Console.WriteLine("\n=== DANH SACH NGUOI LAM VIEC VA THU NHAP ===");
            if (danhSach.Count == 0)
            {
                Console.WriteLine("Danh sach trong.");
                return;
            }

            foreach (NguoiLamViec nguoi in danhSach)
            {
                nguoi.Xuat();
            }
        }

        public double TinhThuNhapBinhQuan()
        {
            if (danhSach.Count == 0) return 0;

            double tongThuNhap = 0;
            foreach (NguoiLamViec nguoi in danhSach)
            {
                tongThuNhap += nguoi.TinhThuNhap();
            }

            return tongThuNhap / danhSach.Count;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            QuanLyCongTy congTy = new QuanLyCongTy();
            int chon;

            do
            {
                Console.WriteLine("\n================ MENU QUAN LY CONG TY ================");
                Console.WriteLine("1. Nhap du lieu");
                Console.WriteLine("2. Xuat danh sach toan bo nguoi lam viec va thu nhap");
                Console.WriteLine("3. Xuat thu nhap binh quan");
                Console.WriteLine("0. Thoat");
                Console.Write("Chon chuc nang: ");

                if (!int.TryParse(Console.ReadLine(), out chon))
                {
                    chon = -1;
                }

                switch (chon)
                {
                    case 1:
                        congTy.NhapDanhSach();
                        break;
                    case 2:
                        congTy.XuatDanhSachVaThuNhap();
                        break;
                    case 3:
                        Console.WriteLine($"\nThu nhap binh quan: {congTy.TinhThuNhapBinhQuan():N2}");
                        break;
                    case 0:
                        Console.WriteLine("Da thoat chuong trinh.");
                        break;
                    default:
                        Console.WriteLine("Lua chon khong hop le.");
                        break;
                }
            } while (chon != 0);
        }
    }
}