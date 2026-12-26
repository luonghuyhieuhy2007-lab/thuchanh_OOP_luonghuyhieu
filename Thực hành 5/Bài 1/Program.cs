using System;
using System.Text;

namespace ThucHanhKeThua
{
    class TienDien
    {
        protected string hoTenChuHo = "";
        protected string diaChi = "";
        protected int soCongToThangTruoc;
        protected int soCongToThangNay;

        public string HoTenChuHo
        {
            get => hoTenChuHo;
            set => hoTenChuHo = value ?? "";
        }

        public string DiaChi
        {
            get => diaChi;
            set => diaChi = value ?? "";
        }

        public int SoCongToThangTruoc
        {
            get => soCongToThangTruoc;
            set => soCongToThangTruoc = value;
        }

        public int SoCongToThangNay
        {
            get => soCongToThangNay;
            set => soCongToThangNay = value;
        }

        public int SoDienDaDung => Math.Max(0, soCongToThangNay - soCongToThangTruoc);

        public TienDien()
        {
            hoTenChuHo = "";
            diaChi = "";
            soCongToThangTruoc = 0;
            soCongToThangNay = 0;
        }

        public TienDien(string hoTenChuHo, string diaChi, int soCongToThangTruoc, int soCongToThangNay)
        {
            this.hoTenChuHo = hoTenChuHo;
            this.diaChi = diaChi;
            this.soCongToThangTruoc = soCongToThangTruoc;
            this.soCongToThangNay = soCongToThangNay;
        }

        public virtual void Nhap()
        {
            Console.Write("Nhập họ tên chủ hộ: ");
            hoTenChuHo = (Console.ReadLine() ?? "").Trim();

            Console.Write("Nhập địa chỉ: ");
            diaChi = (Console.ReadLine() ?? "").Trim();

            soCongToThangTruoc = DocSoNguyen("Nhập số công tơ tháng trước: ");

            do
            {
                soCongToThangNay = DocSoNguyen("Nhập số công tơ tháng này: ");
                if (soCongToThangNay < soCongToThangTruoc)
                    Console.WriteLine("Số công tơ tháng này phải >= tháng trước.");
            } while (soCongToThangNay < soCongToThangTruoc);
        }

        public virtual double TinhTienDien()
        {
            return SoDienDaDung * 500.0;
        }

        public virtual void HienThi()
        {
            Console.WriteLine($"Chủ hộ: {hoTenChuHo} | Địa chỉ: {diaChi}");
            Console.WriteLine($"Chỉ số: {soCongToThangTruoc} -> {soCongToThangNay} | Đã dùng: {SoDienDaDung} kWh");
            Console.WriteLine($"Tiền điện: {TinhTienDien():N0} VNĐ");
        }

        protected static int DocSoNguyen(string loiNhac)
        {
            int val;
            Console.Write(loiNhac);
            while (!int.TryParse(Console.ReadLine(), out val) || val < 0)
                Console.Write("Giá trị không hợp lệ, nhập lại (>= 0): ");
            return val;
        }
    }

    class TienDienMoi : TienDien
    {
        private int dinhMuc;

        public int DinhMuc
        {
            get => dinhMuc;
            set => dinhMuc = value;
        }

        public TienDienMoi() : base()
        {
            dinhMuc = 0;
        }

        public TienDienMoi(
            string hoTenChuHo,
            string diaChi,
            int soCongToThangTruoc,
            int soCongToThangNay,
            int dinhMuc
        ) : base(hoTenChuHo, diaChi, soCongToThangTruoc, soCongToThangNay)
        {
            this.dinhMuc = dinhMuc;
        }

        public override void Nhap()
        {
            base.Nhap();
            dinhMuc = DocSoNguyen("Nhập định mức (kWh): ");
        }

        public override double TinhTienDien()
        {
            int soDien = SoDienDaDung;
            if (soDien <= dinhMuc)
                return soDien * 500.0;

            return dinhMuc * 500.0 + (soDien - dinhMuc) * 600.0;
        }

        public override void HienThi()
        {
            base.HienThi();
            Console.WriteLine($"Định mức: {dinhMuc} kWh");
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine("=== NHẬP HÓA ĐƠN TIỀN ĐIỆN CŨ ===");
            TienDien hdCu = new TienDien();
            hdCu.Nhap();
            Console.WriteLine("\n--- Thông tin hóa đơn cũ ---");
            hdCu.HienThi();

            Console.WriteLine("\n=== NHẬP HÓA ĐƠN TIỀN ĐIỆN MỚI ===");
            TienDien hdMoi = new TienDienMoi();
            hdMoi.Nhap();
            Console.WriteLine("\n--- Thông tin hóa đơn mới ---");
            hdMoi.HienThi();
        }
    }
}