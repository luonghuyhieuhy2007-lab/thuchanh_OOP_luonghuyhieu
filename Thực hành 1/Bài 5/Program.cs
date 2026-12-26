using System;

namespace Bài_5
{
    // Tạo lớp MaTran
    class MaTran
    {
        // Khai báo số hàng
        private int sh;

        // Khai báo số cột
        private int sc;

        // Khai báo mảng hai chiều
        private double[,] a;

        // Khởi tạo ma trận có số hàng và số cột
        public MaTran(int sh, int sc)
        {
            if (sh <= 0 || sc <= 0)
            {
                throw new ArgumentException("So hang va so cot phai lon hon 0!");
            }

            this.sh = sh;
            this.sc = sc;
            this.a = new double[sh, sc];
        }

        // Phương thức nhập ma trận
        public void nhap()
        {
            for (int i = 0; i < this.sh; i++)
            {
                for (int j = 0; j < this.sc; j++)
                {
                    Console.Write("a[{0},{1}] = ", i, j);
                    this.a[i, j] = double.Parse(Console.ReadLine());
                }
            }
        }

        // Phương thức in ma trận
        public void print()
        {
            for (int i = 0; i < this.sh; i++)
            {
                for (int j = 0; j < this.sc; j++)
                {
                    Console.Write(this.a[i, j] + "\t");
                }

                Console.WriteLine();
            }
        }

        // Phương thức kiểm tra hai ma trận tương thích
        public bool tuongThich(MaTran t2)
        {
            return this.sh == t2.sh && this.sc == t2.sc;
        }

        // Phương thức cộng hai ma trận
        public MaTran cong(MaTran t2)
        {
            if (!tuongThich(t2))
            {
                throw new InvalidOperationException("Hai ma tran khong tuong thich!");
            }

            MaTran kq = new MaTran(this.sh, this.sc);

            for (int i = 0; i < this.sh; i++)
            {
                for (int j = 0; j < this.sc; j++)
                {
                    kq.a[i, j] = this.a[i, j] + t2.a[i, j];
                }
            }

            return kq;
        }

        // Phương thức trừ hai ma trận
        public MaTran hieu(MaTran t2)
        {
            if (!tuongThich(t2))
            {
                throw new InvalidOperationException("Hai ma tran khong tuong thich!");
            }

            MaTran kq = new MaTran(this.sh, this.sc);

            for (int i = 0; i < this.sh; i++)
            {
                for (int j = 0; j < this.sc; j++)
                {
                    kq.a[i, j] = this.a[i, j] - t2.a[i, j];
                }
            }

            return kq;
        }

        // Phương thức đổi dấu các phần tử
        public void doiDau()
        {
            for (int i = 0; i < this.sh; i++)
            {
                for (int j = 0; j < this.sc; j++)
                {
                    this.a[i, j] = -this.a[i, j];
                }
            }
        }

        // Phương thức chuyển vị ma trận
        public MaTran chuyenVi()
        {
            MaTran kq = new MaTran(this.sc, this.sh);

            for (int i = 0; i < this.sh; i++)
            {
                for (int j = 0; j < this.sc; j++)
                {
                    kq.a[j, i] = this.a[i, j];
                }
            }

            return kq;
        }

        // Phương thức nhân hai ma trận
        public MaTran tich(MaTran t2)
        {
            if (this.sc != t2.sh)
            {
                throw new InvalidOperationException("Khong the nhan hai ma tran!");
            }

            MaTran kq = new MaTran(this.sh, t2.sc);

            for (int i = 0; i < this.sh; i++)
            {
                for (int j = 0; j < t2.sc; j++)
                {
                    for (int k = 0; k < this.sc; k++)
                    {
                        kq.a[i, j] += this.a[i, k] * t2.a[k, j];
                    }
                }
            }

            return kq;
        }

        // Phương thức kiểm tra ma trận vuông
        public bool maTranVuong()
        {
            return this.sh == this.sc;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // Tạo ma trận thứ nhất
            MaTran A = new MaTran(2, 2);

            Console.WriteLine("Nhap ma tran A:");
            A.nhap();

            // Tạo ma trận thứ hai
            MaTran B = new MaTran(2, 2);

            Console.WriteLine("\nNhap ma tran B:");
            B.nhap();

            // In hai ma trận
            Console.WriteLine("\nMa tran A:");
            A.print();

            Console.WriteLine("\nMa tran B:");
            B.print();

            // Kiểm tra tương thích
            Console.WriteLine("\nKiem tra tuong thich:");

            if (A.tuongThich(B))
            {
                Console.WriteLine("Hai ma tran tuong thich!");
            }
            else
            {
                Console.WriteLine("Hai ma tran khong tuong thich!");
            }

            // Cộng hai ma trận
            Console.WriteLine("\nTong hai ma tran:");
            MaTran tong = A.cong(B);
            tong.print();

            // Trừ hai ma trận
            Console.WriteLine("\nHieu hai ma tran:");
            MaTran hieu = A.hieu(B);
            hieu.print();

            // Đổi dấu ma trận A
            Console.WriteLine("\nMa tran A sau khi doi dau:");
            A.doiDau();
            A.print();

            // Chuyển vị ma trận B
            Console.WriteLine("\nMa tran B sau khi chuyen vi:");
            MaTran cv = B.chuyenVi();
            cv.print();

            // Nhân hai ma trận
            Console.WriteLine("\nTich hai ma tran:");
            MaTran tich = A.tich(B);
            tich.print();

            // Kiểm tra ma trận vuông
            Console.WriteLine("\nKiem tra ma tran A co vuong khong:");

            if (A.maTranVuong())
            {
                Console.WriteLine("A la ma tran vuong!");
            }
            else
            {
                Console.WriteLine("A khong phai ma tran vuong!");
            }

            Console.ReadKey();
        }
    }
}