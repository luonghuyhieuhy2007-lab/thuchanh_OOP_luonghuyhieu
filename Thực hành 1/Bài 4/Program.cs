using System;

namespace Bài_4
{
    // Tạo lớp ComplexNumber
    class ComplexNumber
    {
        // Khai báo phần thực
        private double phanThuc;

        // Khai báo phần ảo
        private double phanAo;

        // Khởi tạo có 2 tham số
        public ComplexNumber(double a, double b)
        {
            this.phanThuc = a;
            this.phanAo = b;
        }

        // Phương thức hiển thị số phức
        public void HienThi()
        {
            if (this.phanAo >= 0)
            {
                Console.WriteLine("{0} + {1}i", this.phanThuc, this.phanAo);
            }
            else
            {
                Console.WriteLine("{0} - {1}i", this.phanThuc, Math.Abs(this.phanAo));
            }
        }

        // Phương thức cộng hai số phức
        public ComplexNumber Tong(ComplexNumber t2)
        {
            double a = this.phanThuc + t2.phanThuc;
            double b = this.phanAo + t2.phanAo;

            return new ComplexNumber(a, b);
        }

        // Phương thức trừ hai số phức
        public ComplexNumber Hieu(ComplexNumber t2)
        {
            double a = this.phanThuc - t2.phanThuc;
            double b = this.phanAo - t2.phanAo;

            return new ComplexNumber(a, b);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // Tạo số phức thứ nhất
            ComplexNumber z1 = new ComplexNumber(3, 4);

            // Tạo số phức thứ hai
            ComplexNumber z2 = new ComplexNumber(2, 5);

            // Hiển thị hai số phức
            Console.Write("So phuc z1: ");
            z1.HienThi();

            Console.Write("So phuc z2: ");
            z2.HienThi();

            // Thực hiện phép cộng
            ComplexNumber tong = z1.Tong(z2);

            Console.Write("\nTong hai so phuc: ");
            tong.HienThi();

            // Thực hiện phép trừ
            ComplexNumber hieu = z1.Hieu(z2);

            Console.Write("Hieu hai so phuc: ");
            hieu.HienThi();

            Console.ReadKey();
        }
    }
}