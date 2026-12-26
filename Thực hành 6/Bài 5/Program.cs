using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyKhachSan5Sao
{
    public abstract class Phong
    {
        public string LoaiPhong { get; protected set; } = "";
        public double DonGia { get; protected set; }
        public int SoNgayThue { get; protected set; }

        public virtual void Nhap()
        {
            SoNgayThue = DocSoNguyenDuong("  Nhập số ngày thuê: ");
        }

        public virtual double TinhTienPhong()
        {
            double tien = DonGia * SoNgayThue;
            if ((LoaiPhong == "A" || LoaiPhong == "B") && SoNgayThue >= 5)
            {
                tien *= 0.90;
            }
            return tien;
        }

        public virtual double TinhTienThanhToan()
        {
            return TinhTienPhong();
        }

        public virtual void HienThi()
        {
            bool duocGiam = (LoaiPhong == "A" || LoaiPhong == "B") && SoNgayThue >= 5;
            Console.WriteLine(
                $"Phòng loại {LoaiPhong} | Đơn giá: {DonGia:0.##} USD/ngày | Số ngày: {SoNgayThue} | Tiền phòng: {TinhTienPhong():0.##} USD{(duocGiam ? " (giảm 10%)" : "")}"
            );
        }

        protected static int DocSoNguyenDuong(string loiNhac)
        {
            int val;
            Console.Write(loiNhac);
            while (!int.TryParse(Console.ReadLine(), out val) || val <= 0)
            {
                Console.Write("  Giá trị phải > 0, nhập lại: ");
            }
            return val;
        }

        protected static double DocSoThucKhongAm(string loiNhac)
        {
            double val;
            Console.Write(loiNhac);
            while (!double.TryParse(Console.ReadLine(), out val) || val < 0)
            {
                Console.Write("  Giá trị phải >= 0, nhập lại: ");
            }
            return val;
        }
    }

    public class PhongLoaiA : Phong
    {
        public double TienDichVu { get; private set; }

        public PhongLoaiA()
        {
            LoaiPhong = "A";
            DonGia = 80;
        }

        public override void Nhap()
        {
            base.Nhap();
            TienDichVu = DocSoThucKhongAm("  Nhập tiền dịch vụ (USD): ");
        }

        public override double TinhTienThanhToan()
        {
            return TinhTienPhong() + TienDichVu;
        }

        public override void HienThi()
        {
            base.HienThi();
            Console.WriteLine($"  Tiền dịch vụ: {TienDichVu:0.##} USD | Tổng thanh toán: {TinhTienThanhToan():0.##} USD");
        }
    }

    public class PhongLoaiB : Phong
    {
        public PhongLoaiB()
        {
            LoaiPhong = "B";
            DonGia = 60;
        }

        public override void HienThi()
        {
            base.HienThi();
            Console.WriteLine($"  Tổng thanh toán: {TinhTienThanhToan():0.##} USD");
        }
    }

    public class PhongLoaiC : Phong
    {
        public PhongLoaiC()
        {
            LoaiPhong = "C";
            DonGia = 40;
        }

        public override void HienThi()
        {
            base.HienThi();
            Console.WriteLine($"  Tổng thanh toán: {TinhTienThanhToan():0.##} USD");
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            int soKhach = DocSoLuongKhach("Nhập số lượng khách thuê: ");
            List<Phong> danhSach = new List<Phong>();

            for (int i = 0; i < soKhach; i++)
            {
                Console.WriteLine($"\n--- Khách hàng thứ {i + 1} ---");
                Console.Write("Chọn loại phòng (A, B, C): ");
                string loai = (Console.ReadLine() ?? "").Trim().ToUpper();
                while (loai != "A" && loai != "B" && loai != "C")
                {
                    Console.Write("Chỉ chọn A, B hoặc C: ");
                    loai = (Console.ReadLine() ?? "").Trim().ToUpper();
                }

                Phong phong = loai switch
                {
                    "A" => new PhongLoaiA(),
                    "B" => new PhongLoaiB(),
                    _ => new PhongLoaiC()
                };

                phong.Nhap();
                danhSach.Add(phong);
            }

            Console.WriteLine("\n=== DANH SÁCH THANH TOÁN ===");
            double tongDoanhThu = 0;
            foreach (var p in danhSach)
            {
                p.HienThi();
                tongDoanhThu += p.TinhTienThanhToan();
            }
            Console.WriteLine($"\nTổng tiền thu được: {tongDoanhThu:0.##} USD");
        }

        private static int DocSoLuongKhach(string loiNhac)
        {
            int val;
            Console.Write(loiNhac);
            while (!int.TryParse(Console.ReadLine(), out val) || val <= 0)
            {
                Console.Write("Nhập lại số lượng (> 0): ");
            }
            return val;
        }
    }
}