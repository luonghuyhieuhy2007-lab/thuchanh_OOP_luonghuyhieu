using System;

namespace Bài_1
{
    // Tạo lớp Diem
    class Diem
    {
        // Khai báo hoành độ
        private double x;

        // Khai báo tung độ
        private double y;

        // Khởi tạo không tham số
        public Diem()
        {
            this.x = 0;
            this.y = 0;
        }

        // Khởi tạo có 2 tham số
        public Diem(double x, double y)
        {
            this.x = x;
            this.y = y;
        }

        // Phương thức nhập tọa độ
        public void Nhap()
        {
            Console.Write("Nhap hoanh do x: ");
            this.x = double.Parse(Console.ReadLine());

            Console.Write("Nhap tung do y: ");
            this.y = double.Parse(Console.ReadLine());
        }

        // Phương thức hiển thị tọa độ
        public void HienThi()
        {
            Console.WriteLine("Toa do diem: ({0}, {1})", this.x, this.y);
        }

        // Phương thức tính khoảng cách giữa hai điểm
        public double KhoangCach(Diem d)
        {
            double dx = this.x - d.x;
            double dy = this.y - d.y;

            return Math.Sqrt(dx * dx + dy * dy);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // Tạo điểm thứ nhất
            Diem A = new Diem();

            Console.WriteLine("Nhap toa do diem A:");
            A.Nhap();

            // Tạo điểm thứ hai
            Diem B = new Diem();

            Console.WriteLine("\nNhap toa do diem B:");
            B.Nhap();

            // Hiển thị hai điểm
            Console.WriteLine("\nThong tin hai diem:");

            Console.Write("Diem A: ");
            A.HienThi();

            Console.Write("Diem B: ");
            B.HienThi();

            // Tính khoảng cách
            double kc = A.KhoangCach(B);

            Console.WriteLine("\nKhoang cach giua hai diem A va B: {0}", kc);

            Console.ReadKey();
        }
    }
}