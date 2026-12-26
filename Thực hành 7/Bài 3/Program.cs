using System;

namespace Bài_3
{
    public abstract class Xe
    {
        public abstract void Nhap();
        public abstract void Hien();
        public abstract double TinhTien(double soGioThue);
    }

    public class XeKhach : Xe
    {
        public override void Nhap()
        {
            Console.WriteLine("Loai xe: Xe du lich (Xe khach) - Gia: 250.000d gio dau, 70.000d cac gio tiep theo.");
        }

        public override void Hien()
        {
            Console.Write("Xe du lich");
        }

        public override double TinhTien(double soGioThue)
        {
            if (soGioThue <= 0) return 0;
            if (soGioThue <= 1) return 250000;
            return 250000 + (soGioThue - 1) * 70000;
        }
    }

    public class XeTai : Xe
    {
        public override void Nhap()
        {
            Console.WriteLine("Loai xe: Xe tai - Gia: 220.000d gio dau, 85.000d cac gio tiep theo.");
        }

        public override void Hien()
        {
            Console.Write("Xe tai");
        }

        public override double TinhTien(double soGioThue)
        {
            if (soGioThue <= 0) return 0;
            if (soGioThue <= 1) return 220000;
            return 220000 + (soGioThue - 1) * 85000;
        }
    }

    public class Khach
    {
        private string hoTen;
        private double soGioThue;
        private Xe loaiXeThue;

        public string HoTen
        {
            get { return hoTen; }
            set { hoTen = value; }
        }

        public double SoGioThue
        {
            get { return soGioThue; }
            set { soGioThue = value >= 0 ? value : 0; }
        }

        public Xe LoaiXeThue
        {
            get { return loaiXeThue; }
            set { loaiXeThue = value; }
        }

        public Khach()
        {
            hoTen = "";
            soGioThue = 0;
            loaiXeThue = null;
        }

        public void NhapThongTin()
        {
            Console.Write("Nhap ho ten nguoi thue: ");
            hoTen = Console.ReadLine();

            double gio;
            do
            {
                Console.Write("Nhap so gio thue (> 0): ");
            } while (!double.TryParse(Console.ReadLine(), out gio) || gio <= 0);
            soGioThue = gio;

            int chon;
            do
            {
                Console.WriteLine("Chon loai xe thue: 1. Xe du lich | 2. Xe tai");
                Console.Write("Lua chon (1/2): ");
            } while (!int.TryParse(Console.ReadLine(), out chon) || (chon != 1 && chon != 2));

            if (chon == 1)
            {
                loaiXeThue = new XeKhach();
            }
            else
            {
                loaiXeThue = new XeTai();
            }

            loaiXeThue.Nhap();
        }

        public double TinhTienKhach()
        {
            if (loaiXeThue == null) return 0;
            return loaiXeThue.TinhTien(soGioThue);
        }

        public void HienThongTin()
        {
            Console.WriteLine($"{hoTen}\t{soGioThue}\t{TinhTienKhach():N0}d");
        }
    }

    public class QuanLy
    {
        private Khach[] dsKhach;

        public Khach[] DsKhach
        {
            get { return dsKhach; }
            set { dsKhach = value; }
        }

        public QuanLy()
        {
            dsKhach = new Khach[0];
        }

        public void Nhap()
        {
            int n;
            do
            {
                Console.Write("Nhap so luong khach hang thue xe: ");
            } while (!int.TryParse(Console.ReadLine(), out n) || n < 0);

            dsKhach = new Khach[n];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\n--- Nhap thong tin khach hang thu {i + 1} ---");
                dsKhach[i] = new Khach();
                dsKhach[i].NhapThongTin();
            }
        }

        public void Hien()
        {
            Console.WriteLine("\n=== DANH SACH THONG TIN THUE XE ===");
            Console.WriteLine("Ho ten\tSo gio thue\tThanh tien");
            if (dsKhach == null || dsKhach.Length == 0)
            {
                Console.WriteLine("Khong co du lieu.");
                return;
            }

            foreach (Khach k in dsKhach)
            {
                k.HienThongTin();
            }
        }

        public double TinhTongTien()
        {
            double tong = 0;
            if (dsKhach != null)
            {
                foreach (Khach k in dsKhach)
                {
                    tong += k.TinhTienKhach();
                }
            }
            return tong;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            QuanLy ql = new QuanLy();
            ql.Nhap();
            ql.Hien();

            Console.WriteLine($"\nTong doanh thu cho thue xe: {ql.TinhTongTien():N0}d");
            Console.ReadKey();
        }
    }
}