using System;
using System.Collections.Generic;
using System.Text;

namespace Bài_4
{
    public abstract class ThietBi
    {
        protected string nhaSanXuat;
        protected string model;
        protected double giaThanh;

        public string NhaSanXuat
        {
            get { return nhaSanXuat; }
            set { nhaSanXuat = value; }
        }

        public string Model
        {
            get { return model; }
            set { model = value; }
        }

        public double GiaThanh
        {
            get { return giaThanh; }
            set { giaThanh = value >= 0 ? value : 0; }
        }

        public ThietBi()
        {
            nhaSanXuat = "";
            model = "";
            giaThanh = 0;
        }

        public ThietBi(string nhaSanXuat, string model, double giaThanh)
        {
            this.nhaSanXuat = nhaSanXuat;
            this.model = model;
            GiaThanh = giaThanh;
        }

        public virtual void Nhap()
        {
            Console.Write("Nhap nha san xuat: ");
            nhaSanXuat = Console.ReadLine();

            Console.Write("Nhap model: ");
            model = Console.ReadLine();

            double gia;
            do
            {
                Console.Write("Nhap gia thanh (VND): ");
            } while (!double.TryParse(Console.ReadLine(), out gia) || gia < 0);
            giaThanh = gia;
        }

        public virtual void Xuat()
        {
            Console.Write($"NSX: {nhaSanXuat} | Model: {model} | Gia: {giaThanh:N0} VND");
        }
    }

    public class MayLanh : ThietBi
    {
        private double maLuc;

        public double MaLuc
        {
            get { return maLuc; }
            set { maLuc = value > 0 ? value : 0; }
        }

        public MayLanh() : base()
        {
            maLuc = 0;
        }

        public MayLanh(string nhaSanXuat, string model, double giaThanh, double maLuc)
            : base(nhaSanXuat, model, giaThanh)
        {
            MaLuc = maLuc;
        }

        public override void Nhap()
        {
            base.Nhap();
            double hp;
            do
            {
                Console.Write("Nhap ma luc (HP): ");
            } while (!double.TryParse(Console.ReadLine(), out hp) || hp <= 0);
            maLuc = hp;
        }

        public override void Xuat()
        {
            Console.Write("[May lanh] ");
            base.Xuat();
            Console.WriteLine($" | Ma luc: {maLuc} HP");
        }
    }

    public class MayGiat : ThietBi
    {
        private double trongLuongGiat;

        public double TrongLuongGiat
        {
            get { return trongLuongGiat; }
            set { trongLuongGiat = value > 0 ? value : 0; }
        }

        public MayGiat() : base()
        {
            trongLuongGiat = 0;
        }

        public MayGiat(string nhaSanXuat, string model, double giaThanh, double trongLuongGiat)
            : base(nhaSanXuat, model, giaThanh)
        {
            TrongLuongGiat = trongLuongGiat;
        }

        public override void Nhap()
        {
            base.Nhap();
            double kg;
            do
            {
                Console.Write("Nhap trong luong giat toi da (kg): ");
            } while (!double.TryParse(Console.ReadLine(), out kg) || kg <= 0);
            trongLuongGiat = kg;
        }

        public override void Xuat()
        {
            Console.Write("[May giat] ");
            base.Xuat();
            Console.WriteLine($" | Trong luong giat toi da: {trongLuongGiat} kg");
        }
    }

    public class Tivi : ThietBi
    {
        private double kichCoManHinh;

        public double KichCoManHinh
        {
            get { return kichCoManHinh; }
            set { kichCoManHinh = value > 0 ? value : 0; }
        }

        public Tivi() : base()
        {
            kichCoManHinh = 0;
        }

        public Tivi(string nhaSanXuat, string model, double giaThanh, double kichCoManHinh)
            : base(nhaSanXuat, model, giaThanh)
        {
            KichCoManHinh = kichCoManHinh;
        }

        public override void Nhap()
        {
            base.Nhap();
            double inch;
            do
            {
                Console.Write("Nhap kich co man hinh (inch): ");
            } while (!double.TryParse(Console.ReadLine(), out inch) || inch <= 0);
            kichCoManHinh = inch;
        }

        public override void Xuat()
        {
            Console.Write("[Tivi]     ");
            base.Xuat();
            Console.WriteLine($" | Kich co man hinh: {kichCoManHinh} inch");
        }
    }

    public class QuanLyCuaHang
    {
        private List<ThietBi> danhSachThietBi;

        public QuanLyCuaHang()
        {
            danhSachThietBi = new List<ThietBi>();
        }

        public void NhapDanhSach()
        {
            int n;
            do
            {
                Console.Write("Nhap so luong thiet bi can them: ");
            } while (!int.TryParse(Console.ReadLine(), out n) || n <= 0);

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\n--- Nhap thiet bi thu {i + 1} ---");
                int loai;
                do
                {
                    Console.WriteLine("Chon loai thiet bi: 1. May lanh | 2. May giat | 3. Tivi");
                    Console.Write("Lua chon (1-3): ");
                } while (!int.TryParse(Console.ReadLine(), out loai) || loai < 1 || loai > 3);

                ThietBi tb = null;
                switch (loai)
                {
                    case 1:
                        tb = new MayLanh();
                        break;
                    case 2:
                        tb = new MayGiat();
                        break;
                    case 3:
                        tb = new Tivi();
                        break;
                }

                tb.Nhap();
                danhSachThietBi.Add(tb);
            }
        }

        public void XuatToanBo()
        {
            Console.WriteLine("\n=== DANH SACH TOAN BO THIET BI ===");
            if (danhSachThietBi.Count == 0)
            {
                Console.WriteLine("Danh sach trong.");
                return;
            }

            foreach (ThietBi tb in danhSachThietBi)
            {
                tb.Xuat();
            }
        }

        public void XuatTheoTungLoai()
        {
            Console.WriteLine("\n=== DANH SACH THEO TUNG LOAI THIET BI ===");
            if (danhSachThietBi.Count == 0)
            {
                Console.WriteLine("Danh sach trong.");
                return;
            }

            Console.WriteLine("\n1. Danh sach May lanh:");
            bool coMayLanh = false;
            foreach (ThietBi tb in danhSachThietBi)
            {
                if (tb is MayLanh)
                {
                    tb.Xuat();
                    coMayLanh = true;
                }
            }
            if (!coMayLanh) Console.WriteLine("   (Khong co may lanh nao)");

            Console.WriteLine("\n2. Danh sach May giat:");
            bool coMayGiat = false;
            foreach (ThietBi tb in danhSachThietBi)
            {
                if (tb is MayGiat)
                {
                    tb.Xuat();
                    coMayGiat = true;
                }
            }
            if (!coMayGiat) Console.WriteLine("   (Khong co may giat nao)");

            Console.WriteLine("\n3. Danh sach Tivi:");
            bool coTivi = false;
            foreach (ThietBi tb in danhSachThietBi)
            {
                if (tb is Tivi)
                {
                    tb.Xuat();
                    coTivi = true;
                }
            }
            if (!coTivi) Console.WriteLine("   (Khong co tivi nao)");
        }

        public void XuatTheoNhaSanXuat()
        {
            Console.Write("\nNhap ten nha san xuat can tim: ");
            string nsx = Console.ReadLine()?.Trim();

            Console.WriteLine($"\n=== DANH SACH THIET BI CUA NHA SAN XUAT: {nsx} ===");
            bool timThay = false;
            foreach (ThietBi tb in danhSachThietBi)
            {
                if (string.Equals(tb.NhaSanXuat?.Trim(), nsx, StringComparison.OrdinalIgnoreCase))
                {
                    tb.Xuat();
                    timThay = true;
                }
            }

            if (!timThay)
            {
                Console.WriteLine("Khong tim thay thiet bi nao thuoc nha san xuat nay.");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            QuanLyCuaHang ql = new QuanLyCuaHang();
            int chon;

            do
            {
                Console.WriteLine("\n================ MENU QUAN LY THIET BI ================");
                Console.WriteLine("1. Nhap du lieu thiet bi");
                Console.WriteLine("2. Xuat danh sach toan bo thiet bi");
                Console.WriteLine("3. Xuat danh sach theo tung loai thiet bi");
                Console.WriteLine("4. Xuat danh sach thiet bi theo nha san xuat");
                Console.WriteLine("0. Thoat chuong trinh");
                Console.Write("Chon chuc nang: ");

                if (!int.TryParse(Console.ReadLine(), out chon))
                {
                    chon = -1;
                }

                switch (chon)
                {
                    case 1:
                        ql.NhapDanhSach();
                        break;
                    case 2:
                        ql.XuatToanBo();
                        break;
                    case 3:
                        ql.XuatTheoTungLoai();
                        break;
                    case 4:
                        ql.XuatTheoNhaSanXuat();
                        break;
                    case 0:
                        Console.WriteLine("Da thoat chuong trinh.");
                        break;
                    default:
                        Console.WriteLine("Lua chon khong hop le, vui long chon lai.");
                        break;
                }
            } while (chon != 0);
        }
    }
}