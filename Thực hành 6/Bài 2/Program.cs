using System;
using System.Text;

namespace QuanLySinhVien
{
    public class Person
    {
        protected string hoTen;
        protected string ngaySinh;
        protected string queQuan;

        public Person()
        {
            hoTen = "";
            ngaySinh = "";
            queQuan = "";
        }

        public Person(string hoTen, string ngaySinh, string queQuan)
        {
            this.hoTen = hoTen;
            this.ngaySinh = ngaySinh;
            this.queQuan = queQuan;
        }

        public string HoTen
        {
            get => hoTen;
            set => hoTen = value ?? "";
        }

        public string NgaySinh
        {
            get => ngaySinh;
            set => ngaySinh = value ?? "";
        }

        public string QueQuan
        {
            get => queQuan;
            set => queQuan = value ?? "";
        }

        public virtual void Nhap()
        {
            Console.Write("Nhập họ và tên: ");
            hoTen = (Console.ReadLine() ?? "").Trim();

            Console.Write("Nhập ngày tháng năm sinh: ");
            ngaySinh = (Console.ReadLine() ?? "").Trim();

            Console.Write("Nhập quê quán: ");
            queQuan = (Console.ReadLine() ?? "").Trim();
        }

        public virtual void HienThi()
        {
            Console.Write($"Họ tên: {hoTen}\tNgày sinh: {ngaySinh}\tQuê quán: {queQuan}");
        }
    }

    public class SinhVien : Person
    {
        private string maSV;
        private string Lop;

        public SinhVien() : base()
        {
            maSV = "";
            Lop = "";
        }

        public SinhVien(string ht, string ns, string qq, string maSV, string Lop)
            : base(ht, ns, qq)
        {
            this.maSV = maSV;
            this.Lop = Lop;
        }

        public string MaSV
        {
            get => maSV;
            set => maSV = value ?? "";
        }

        public string TenLop
        {
            get => Lop;
            set => Lop = value ?? "";
        }

        public override void Nhap()
        {
            base.Nhap();

            Console.Write("Nhập mã sinh viên: ");
            maSV = (Console.ReadLine() ?? "").Trim();

            Console.Write("Nhập lớp: ");
            Lop = (Console.ReadLine() ?? "").Trim();
        }

        public override void HienThi()
        {
            base.HienThi();
            Console.Write("\t" + maSV + "\t" + Lop);
            Console.WriteLine();
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine("=== NHẬP THÔNG TIN NGƯỜI ===");
            Person p = new Person();
            p.Nhap();
            Console.WriteLine("\n--- Thông tin người ---");
            p.HienThi();
            Console.WriteLine();

            Console.WriteLine("\n=== NHẬP THÔNG TIN SINH VIÊN ===");
            SinhVien sv = new SinhVien();
            sv.Nhap();
            Console.WriteLine("\n--- Thông tin sinh viên ---");
            sv.HienThi();

            Console.WriteLine("\n=== KIỂM TRA KHỞI TẠO CÓ THAM SỐ ===");
            SinhVien svMau = new SinhVien("Nguyễn Văn An", "15/08/2005", "Hưng Yên", "SV001", "CNTT1");
            svMau.HienThi();
        }
    }
}