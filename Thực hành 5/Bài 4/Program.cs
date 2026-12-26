using System;
using System.Collections.Generic;
using System.Text;

namespace ThucHanhPhuongTrinh
{
    class PTBH
    {
        protected double a;
        protected double b;
        protected double c;

        public PTBH()
        {
            a = 1;
            b = 0;
            c = 0;
        }

        public PTBH(double a, double b, double c)
        {
            this.a = a;
            this.b = b;
            this.c = c;
        }

        public virtual void Nhap()
        {
            do
            {
                a = DocSoThuc("Nhập hệ số a (a != 0): ");
                if (Math.Abs(a) < 1e-12)
                    Console.WriteLine("Hệ số a phải khác 0, vui lòng nhập lại.");
            } while (Math.Abs(a) < 1e-12);

            b = DocSoThuc("Nhập hệ số b: ");
            c = DocSoThuc("Nhập hệ số c: ");
        }

        public virtual void Giai()
        {
            double delta = b * b - 4 * a * c;
            Console.WriteLine($"Phương trình: {a:0.##}x^2 + {b:0.##}x + {c:0.##} = 0");

            if (delta < 0)
            {
                Console.WriteLine("Phương trình vô nghiệm thực.");
            }
            else if (Math.Abs(delta) < 1e-12)
            {
                double x = -b / (2 * a);
                Console.WriteLine($"Phương trình có nghiệm kép: x1 = x2 = {x:0.####}");
            }
            else
            {
                double canDelta = Math.Sqrt(delta);
                double x1 = (-b - canDelta) / (2 * a);
                double x2 = (-b + canDelta) / (2 * a);
                Console.WriteLine($"Phương trình có 2 nghiệm phân biệt: x1 = {x1:0.####}, x2 = {x2:0.####}");
            }
        }

        protected List<double> LayNghiemThucPTBH()
        {
            var nghiem = new List<double>();
            double delta = b * b - 4 * a * c;

            if (Math.Abs(delta) < 1e-12)
            {
                nghiem.Add(-b / (2 * a));
            }
            else if (delta > 0)
            {
                double canDelta = Math.Sqrt(delta);
                nghiem.Add((-b - canDelta) / (2 * a));
                nghiem.Add((-b + canDelta) / (2 * a));
            }

            return nghiem;
        }

        protected static double DocSoThuc(string loiNhac)
        {
            double val;
            Console.Write(loiNhac);
            while (!double.TryParse(Console.ReadLine(), out val))
                Console.Write("Giá trị không hợp lệ, nhập lại: ");
            return val;
        }
    }

    class PTTP : PTBH
    {
        public PTTP() : base() { }

        public PTTP(double a, double b, double c) : base(a, b, c) { }

        public override void Giai()
        {
            Console.WriteLine($"Phương trình trùng phương: {a:0.##}x^4 + {b:0.##}x^2 + {c:0.##} = 0");

            List<double> nghiemT = LayNghiemThucPTBH();
            if (nghiemT.Count == 0)
            {
                Console.WriteLine("Phương trình vô nghiệm thực.");
                return;
            }

            var nghiemX = new List<double>();
            foreach (double t in nghiemT)
            {
                if (Math.Abs(t) < 1e-12)
                {
                    nghiemX.Add(0);
                }
                else if (t > 0)
                {
                    double canT = Math.Sqrt(t);
                    nghiemX.Add(-canT);
                    nghiemX.Add(canT);
                }
            }

            if (nghiemX.Count == 0)
            {
                Console.WriteLine("Phương trình vô nghiệm thực (không có nghiệm t >= 0).");
                return;
            }

            nghiemX.Sort();
            Console.WriteLine($"Phương trình có {nghiemX.Count} nghiệm thực:");
            for (int i = 0; i < nghiemX.Count; i++)
            {
                Console.WriteLine($"  x{i + 1} = {nghiemX[i]:0.####}");
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine("=== GIẢI PHƯƠNG TRÌNH BẬC HAI ===");
            PTBH ptbh = new PTBH();
            ptbh.Nhap();
            ptbh.Giai();

            Console.WriteLine("\n=== GIẢI PHƯƠNG TRÌNH TRÙNG PHƯƠNG ===");
            PTBH pttp = new PTTP();
            pttp.Nhap();
            pttp.Giai();
        }
    }
}