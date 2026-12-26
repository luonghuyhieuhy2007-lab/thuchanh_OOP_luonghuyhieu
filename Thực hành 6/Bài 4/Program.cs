using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyHoaDonKhachSan
{
    public abstract class DichVu
    {
        public string TenDichVu { get; protected set; } = "";

        public abstract void Nhap();
        public abstract double TinhTien();
        public abstract void HienThi();

        protected static double DocSoThucKhongAm(string loiNhac)
        {
            double val;
            Console.Write(loiNhac);
            while (!double.TryParse(Console.ReadLine(), out val) || val < 0)
            {
                Console.Write("Giá trị không hợp lệ, nhập lại (>= 0): ");
            }
            return val;
        }
    }

    public class GiangTay : DichVu
    {
        public double SoKg { get; private set; }
        public double DonGiaKg { get; private set; }

        public GiangTay()
        {
            TenDichVu = "Giặt tẩy";
        }

        public override void Nhap()
        {
            SoKg = DocSoThucKhongAm("  Số kg quần áo: ");
            DonGiaKg = DocSoThucKhongAm("  Đơn giá / kg: ");
        }

        public override double TinhTien()
        {
            double thanhTien = SoKg * DonGiaKg;
            if (SoKg > 10)
            {
                thanhTien *= 0.95;
            }
            return thanhTien;
        }

        public override void HienThi()
        {
            Console.WriteLine(
                $"  - {TenDichVu}: {SoKg:0.##} kg x {DonGiaKg:N0} đ{(SoKg > 10 ? " (giảm 5%)" : "")} = {TinhTien():N0} đ"
            );
        }
    }

    public class ThueXe : DichVu
    {
        public double SoGio { get; private set; }
        public double DonGiaGio { get; private set; }

        public ThueXe()
        {
            TenDichVu = "Thuê xe";
        }

        public override void Nhap()
        {
            SoGio = DocSoThucKhongAm("  Số giờ thuê: ");
            DonGiaGio = DocSoThucKhongAm("  Đơn giá / giờ: ");
        }

        public override double TinhTien()
        {
            double thanhTien = SoGio * DonGiaGio;
            if (SoGio > 7)
            {
                thanhTien *= 0.90;
            }
            return thanhTien;
        }

        public override void HienThi()
        {
            Console.WriteLine(
                $"  - {TenDichVu}: {SoGio:0.##} giờ x {DonGiaGio:N0} đ{(SoGio > 7 ? " (giảm 10%)" : "")} = {TinhTien():N0} đ"
            );
        }
    }

    public class HoaDon
    {
        public string makh { get; set; } = "";
        public string tenkh { get; set; } = "";
        public List<DichVu> DichVus { get; } = new List<DichVu>();

        public double trigia
        {
            get
            {
                double tong = 0;
                foreach (var dv in DichVus)
                {
                    tong += dv.TinhTien();
                }
                return tong;
            }
        }

        public void Nhap()
        {
            Console.Write("Nhập mã khách hàng: ");
            makh = (Console.ReadLine() ?? "").Trim();

            Console.Write("Nhập họ tên khách hàng: ");
            tenkh = (Console.ReadLine() ?? "").Trim();

            int soLuong;
            Console.Write("Nhập số lượng dịch vụ đã sử dụng: ");
            while (!int.TryParse(Console.ReadLine(), out soLuong) || soLuong < 0)
            {
                Console.Write("Không hợp lệ, nhập lại (>= 0): ");
            }

            DichVus.Clear();
            for (int i = 0; i < soLuong; i++)
            {
                Console.WriteLine($"\n--- Dịch vụ thứ {i + 1} ---");
                Console.Write("Chọn loại (1: Giặt tẩy, 2: Thuê xe): ");
                int loai;
                while (!int.TryParse(Console.ReadLine(), out loai) || (loai != 1 && loai != 2))
                {
                    Console.Write("Chỉ chọn 1 hoặc 2: ");
                }

                DichVu dv = loai == 1 ? new GiangTay() : new ThueXe();
                dv.Nhap();
                DichVus.Add(dv);
            }
        }

        public void Xuat()
        {
            Console.WriteLine("\n================ HÓA ĐƠN KHÁCH SẠN ================");
            Console.WriteLine($"Mã KH: {makh} | Họ tên: {tenkh}");
            Console.WriteLine("Danh sách dịch vụ:");
            if (DichVus.Count == 0)
            {
                Console.WriteLine("  (Không sử dụng dịch vụ)");
            }
            else
            {
                foreach (var dv in DichVus)
                {
                    dv.HienThi();
                }
            }
            Console.WriteLine($"Trị giá hóa đơn: {trigia:N0} đ");
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            HoaDon hd = new HoaDon();
            hd.Nhap();
            hd.Xuat();
        }
    }
}