using System;
using System.Text;

namespace ThucHanhKeThuaTamGiac
{
    class TamGiac
    {
        protected double a;
        protected double b;
        protected double c;

        public double CanhA => a;
        public double CanhB => b;
        public double CanhC => c;

        public TamGiac()
        {
            a = 0;
            b = 0;
            c = 0;
        }

        public TamGiac(double a, double b, double c)
        {
            this.a = a;
            this.b = b;
            this.c = c;
        }

        public bool LaTamGiacHopLe()
        {
            return a > 0 && b > 0 && c > 0 &&
                   a + b > c && a + c > b && b + c > a;
        }

        public virtual void Nhap()
        {
            do
            {
                a = DocSoDuong("Nhập cạnh a: ");
                b = DocSoDuong("Nhập cạnh b: ");
                c = DocSoDuong("Nhập cạnh c: ");

                if (!LaTamGiacHopLe())
                    Console.WriteLine("Ba cạnh không tạo thành tam giác hợp lệ, vui lòng nhập lại.");
            } while (!LaTamGiacHopLe());
        }

        public double TinhDienTich()
        {
            if (!LaTamGiacHopLe()) return 0;
            double p = (a + b + c) / 2.0;
            double dienTich = Math.Sqrt(Math.Max(0, p * (p - a) * (p - b) * (p - c)));
            return dienTich;
        }

        public virtual void HienThi()
        {
            Console.WriteLine($"Tam giác có 3 cạnh: a = {a:0.##}, b = {b:0.##}, c = {c:0.##}");
            Console.WriteLine($"Diện tích đáy S = {TinhDienTich():0.##}");
        }

        protected static double DocSoDuong(string loiNhac)
        {
            double val;
            Console.Write(loiNhac);
            while (!double.TryParse(Console.ReadLine(), out val) || val <= 0)
                Console.Write("Giá trị phải > 0, nhập lại: ");
            return val;
        }
    }

    class TuDien : TamGiac
    {
        private double chieuCao;

        public double ChieuCao => chieuCao;

        public TuDien() : base()
        {
            chieuCao = 0;
        }

        public TuDien(double a, double b, double c, double chieuCao) : base(a, b, c)
        {
            this.chieuCao = chieuCao;
        }

        public override void Nhap()
        {
            Console.WriteLine("--- Nhập thông tin đáy tam giác ---");
            base.Nhap();
            chieuCao = DocSoDuong("Nhập chiều cao h: ");
        }

        public double TinhTheTich()
        {
            return (1.0 / 3.0) * chieuCao * TinhDienTich();
        }

        public override void HienThi()
        {
            base.HienThi();
            Console.WriteLine($"Chiều cao h = {chieuCao:0.##}");
            Console.WriteLine($"Thể tích tứ diện V = {TinhTheTich():0.##}");
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine("=== KIỂM THỬ LỚP TAM GIÁC ===");
            TamGiac tg = new TamGiac();
            tg.Nhap();
            tg.HienThi();

            Console.WriteLine("\n=== KIỂM THỬ LỚP TỨ DIỆN ===");
            TuDien td = new TuDien();
            td.Nhap();
            td.HienThi();
        }
    }
}