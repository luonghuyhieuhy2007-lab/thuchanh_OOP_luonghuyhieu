using System;
using System.Text;

namespace QuanLyDaThuc
{
    class PhanTu
    {
        private double heso; // Hệ số
        private int mu;     // Số mũ

        public double HeSo
        {
            get => heso;
            set => heso = value;
        }

        public int Mu
        {
            get => mu;
            set => mu = value;
        }

        // Khởi tạo không tham số: gán các thành phần số là 0
        public PhanTu()
        {
            heso = 0;
            mu = 0;
        }

        // Khởi tạo 2 tham số
        public PhanTu(double heso, int mu)
        {
            this.heso = heso;
            this.mu = mu;
        }

        public void Nhap()
        {
            double hs;
            Console.Write("  Nhập hệ số: ");
            while (!double.TryParse(Console.ReadLine(), out hs))
            {
                Console.Write("  Không hợp lệ, nhập lại hệ số: ");
            }
            heso = hs;

            int m;
            Console.Write("  Nhập số mũ: ");
            while (!int.TryParse(Console.ReadLine(), out m))
            {
                Console.Write("  Không hợp lệ, nhập lại số mũ: ");
            }
            mu = m;
        }

        public void HienThi()
        {
            if (mu == 0)
                Console.Write($"{heso:0.##}");
            else if (mu == 1)
                Console.Write($"{heso:0.##}x");
            else
                Console.Write($"{heso:0.##}x^{mu}");
        }

        public double GiaTriTai(double x)
        {
            return heso * Math.Pow(x, mu);
        }
    }

    class DaThuc
    {
        private int n;        // Bậc của đa thức
        private PhanTu[] p; // Mảng chứa các phần tử (n + 1 phần tử: từ bậc n đến 0)

        public int Bac => n;
        public PhanTu[] CacPhanTu => p;

        public DaThuc()
        {
            n = 0;
            p = new PhanTu[] { new PhanTu(0, 0) };
        }

        public DaThuc(int n, PhanTu[] p)
        {
            this.n = n;
            this.p = p;
        }

        // P(x) = a0*x^n + a1*x^(n-1) + ... + an-1*x + an
        public void Nhap()
        {
            int bac;
            Console.Write("Nhập bậc của đa thức (n >= 0): ");
            while (!int.TryParse(Console.ReadLine(), out bac) || bac < 0)
            {
                Console.Write("Bậc không hợp lệ, nhập lại (n >= 0): ");
            }
            n = bac;
            p = new PhanTu[n + 1];

            for (int i = 0; i <= n; i++)
            {
                int muHienTai = n - i;
                double hs;
                Console.Write($"  Nhập hệ số a{i} (ứng với x^{muHienTai}): ");
                while (!double.TryParse(Console.ReadLine(), out hs))
                {
                    Console.Write($"  Không hợp lệ, nhập lại a{i}: ");
                }
                p[i] = new PhanTu(hs, muHienTai);
            }
        }

        public void HienThi()
        {
            if (p == null || p.Length == 0)
            {
                Console.WriteLine("0");
                return;
            }

            for (int i = 0; i < p.Length; i++)
            {
                double hs = p[i].HeSo;
                int mu = p[i].Mu;

                if (i > 0)
                {
                    Console.Write(hs >= 0 ? " + " : " - ");
                }
                else if (hs < 0)
                {
                    Console.Write("-");
                }

                double absHs = Math.Abs(hs);
                if (mu == 0)
                    Console.Write($"{absHs:0.##}");
                else if (mu == 1)
                    Console.Write(Math.Abs(absHs - 1) < 1e-9 ? "x" : $"{absHs:0.##}x");
                else
                    Console.Write(Math.Abs(absHs - 1) < 1e-9 ? $"x^{mu}" : $"{absHs:0.##}x^{mu}");
            }
            Console.WriteLine();
        }

        public double Tinh(double x)
        {
            double tong = 0;
            foreach (var pt in p)
            {
                tong += pt.GiaTriTai(x);
            }
            return tong;
        }
    }

    class QLDT
    {
        private DaThuc[] ds;

        public QLDT(int soLuong)
        {
            ds = new DaThuc[soLuong];
        }

        public void NhapDanhSach()
        {
            for (int i = 0; i < ds.Length; i++)
            {
                Console.WriteLine($"\n--- Nhập đa thức thứ {i + 1} ---");
                ds[i] = new DaThuc();
                ds[i].Nhap();
            }
        }

        public void HienThiDanhSach()
        {
            Console.WriteLine("\n=== DANH SÁCH ĐA THỨC ===");
            for (int i = 0; i < ds.Length; i++)
            {
                Console.Write($"P{i + 1}(x) = ");
                ds[i].HienThi();
            }
        }

        public DaThuc TinhTongDayDaThuc()
        {
            int maxBac = 0;
            foreach (var dt in ds)
            {
                if (dt.Bac > maxBac) maxBac = dt.Bac;
            }

            double[] heSoTong = new double[maxBac + 1]; // chỉ số k lưu hệ số của x^k

            foreach (var dt in ds)
            {
                foreach (var pt in dt.CacPhanTu)
                {
                    if (pt.Mu >= 0 && pt.Mu <= maxBac)
                    {
                        heSoTong[pt.Mu] += pt.HeSo;
                    }
                }
            }

            PhanTu[] ketQua = new PhanTu[maxBac + 1];
            for (int i = 0; i <= maxBac; i++)
            {
                int mu = maxBac - i;
                ketQua[i] = new PhanTu(heSoTong[mu], mu);
            }

            return new DaThuc(maxBac, ketQua);
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            // Test nhanh 1 đa thức và tính P(x)
            DaThuc dt = new DaThuc();
            dt.Nhap();
            Console.Write("P(x) = ");
            dt.HienThi();

            double x;
            Console.Write("Nhập giá trị x để tính P(x): ");
            while (!double.TryParse(Console.ReadLine(), out x))
            {
                Console.Write("Không hợp lệ, nhập lại x: ");
            }
            Console.WriteLine($"P({x:0.##}) = {dt.Tinh(x):0.##}");

            // Test lớp QLDT: tổng dãy đa thức
            int m;
            Console.Write("\nNhập số lượng đa thức trong dãy cần tính tổng: ");
            while (!int.TryParse(Console.ReadLine(), out m) || m <= 0)
            {
                Console.Write("Không hợp lệ, nhập lại (> 0): ");
            }

            QLDT qldt = new QLDT(m);
            qldt.NhapDanhSach();
            qldt.HienThiDanhSach();

            DaThuc tong = qldt.TinhTongDayDaThuc();
            Console.Write("\nTổng dãy đa thức S(x) = ");
            tong.HienThi();
        }
    }
}