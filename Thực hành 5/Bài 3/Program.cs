using System;
using System.Text;

namespace ThucHanhMaTran
{
    class MaTran
    {
        protected int soDong;
        protected int soCot;
        protected double[,] data;

        public int SoDong => soDong;
        public int SoCot => soCot;

        public MaTran()
        {
            soDong = 0;
            soCot = 0;
            data = new double[0, 0];
        }

        public MaTran(int soDong, int soCot)
        {
            this.soDong = soDong;
            this.soCot = soCot;
            data = new double[soDong, soCot];
        }

        public virtual void Nhap()
        {
            soDong = DocSoNguyenDuong("Nhập số dòng: ");
            soCot = DocSoNguyenDuong("Nhập số cột: ");
            data = new double[soDong, soCot];
            NhapPhanTu();
        }

        protected void NhapPhanTu()
        {
            for (int i = 0; i < soDong; i++)
            {
                for (int j = 0; j < soCot; j++)
                {
                    double val;
                    Console.Write($"  a[{i},{j}] = ");
                    while (!double.TryParse(Console.ReadLine(), out val))
                    {
                        Console.Write($"  Không hợp lệ, nhập lại a[{i},{j}] = ");
                    }
                    data[i, j] = val;
                }
            }
        }

        public virtual void HienThi()
        {
            Console.WriteLine($"Ma trận ({soDong}x{soCot}):");
            for (int i = 0; i < soDong; i++)
            {
                for (int j = 0; j < soCot; j++)
                {
                    Console.Write($"{data[i, j],8:0.##}");
                }
                Console.WriteLine();
            }
        }

        protected static int DocSoNguyenDuong(string loiNhac)
        {
            int val;
            Console.Write(loiNhac);
            while (!int.TryParse(Console.ReadLine(), out val) || val <= 0)
            {
                Console.Write("Giá trị phải > 0, nhập lại: ");
            }
            return val;
        }
    }

    class MaTranVuong : MaTran
    {
        public int Cap => soDong;

        public MaTranVuong() : base() { }

        public MaTranVuong(int cap) : base(cap, cap) { }

        public MaTranVuong(double[,] maTran) : base(maTran.GetLength(0), maTran.GetLength(1))
        {
            if (soDong != soCot)
            {
                throw new ArgumentException("Ma trận phải là ma trận vuông.");
            }
            Array.Copy(maTran, data, maTran.Length);
        }

        public override void Nhap()
        {
            int cap = DocSoNguyenDuong("Nhập cấp của ma trận vuông (n): ");
            soDong = cap;
            soCot = cap;
            data = new double[cap, cap];
            NhapPhanTu();
        }

        public double getDeterminant()
        {
            int n = Cap;
            if (n == 0) return 0;

            double[,] temp = new double[n, n];
            Array.Copy(data, temp, data.Length);

            double det = 1;
            const double eps = 1e-12;

            for (int i = 0; i < n; i++)
            {
                int pivot = i;
                for (int r = i + 1; r < n; r++)
                {
                    if (Math.Abs(temp[r, i]) > Math.Abs(temp[pivot, i]))
                    {
                        pivot = r;
                    }
                }

                if (Math.Abs(temp[pivot, i]) < eps)
                {
                    return 0;
                }

                if (pivot != i)
                {
                    for (int c = i; c < n; c++)
                    {
                        (temp[i, c], temp[pivot, c]) = (temp[pivot, c], temp[i, c]);
                    }
                    det = -det;
                }

                double diag = temp[i, i];
                det *= diag;

                for (int r = i + 1; r < n; r++)
                {
                    double factor = temp[r, i] / diag;
                    for (int c = i + 1; c < n; c++)
                    {
                        temp[r, c] -= factor * temp[i, c];
                    }
                }
            }

            return det;
        }

        public double duongCheoChinh()
        {
            double tong = 0;
            for (int i = 0; i < Cap; i++)
            {
                tong += data[i, i];
            }
            return tong;
        }

        public double duongCheoPhu()
        {
            double tong = 0;
            for (int i = 0; i < Cap; i++)
            {
                tong += data[i, Cap - 1 - i];
            }
            return tong;
        }

        // k = 0 là đường chéo chính; k > 0 lệch lên trên/phải; k < 0 lệch xuống dưới/trái
        public double duongCheoChinhK(int k)
        {
            int n = Cap;
            if (Math.Abs(k) >= n) return 0;

            double tong = 0;
            if (k >= 0)
            {
                for (int i = 0; i < n - k; i++)
                {
                    tong += data[i, i + k];
                }
            }
            else
            {
                int offset = -k;
                for (int i = 0; i < n - offset; i++)
                {
                    tong += data[i + offset, i];
                }
            }
            return tong;
        }

        // k = 0 là đường chéo phụ; k > 0 lệch lên trên/trái; k < 0 lệch xuống dưới/phải
        public double duongCheoPhuK(int k)
        {
            int n = Cap;
            if (Math.Abs(k) >= n) return 0;

            double tong = 0;
            if (k >= 0)
            {
                for (int i = 0; i < n - k; i++)
                {
                    tong += data[i, n - 1 - i - k];
                }
            }
            else
            {
                int offset = -k;
                for (int i = offset; i < n; i++)
                {
                    tong += data[i, n - 1 - i + offset];
                }
            }
            return tong;
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            MaTranVuong mt = new MaTranVuong();
            mt.Nhap();
            mt.HienThi();

            Console.WriteLine($"\nĐịnh thức (getDeterminant): {mt.getDeterminant():0.##}");
            Console.WriteLine($"Tổng đường chéo chính: {mt.duongCheoChinh():0.##}");
            Console.WriteLine($"Tổng đường chéo phụ: {mt.duongCheoPhu():0.##}");

            Console.Write("\nNhập k để tính đường chéo chính thứ k (ví dụ -1, 0, 1): ");
            if (int.TryParse(Console.ReadLine(), out int kChinh))
            {
                Console.WriteLine($"Tổng đường chéo chính thứ {kChinh}: {mt.duongCheoChinhK(kChinh):0.##}");
            }

            Console.Write("Nhập k để tính đường chéo phụ thứ k (ví dụ -1, 0, 1): ");
            if (int.TryParse(Console.ReadLine(), out int kPhu))
            {
                Console.WriteLine($"Tổng đường chéo phụ thứ {kPhu}: {mt.duongCheoPhuK(kPhu):0.##}");
            }
        }
    }
}