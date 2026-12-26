using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyDoiXe
{
    public abstract class PhuongTien
    {
        public string MaSo { get; protected set; } = "";
        public bool DangVanChuyen { get; protected set; }

        public string TrangThaiText => DangVanChuyen ? "Đang vận chuyển" : "Đang rảnh";

        public virtual void Nhap()
        {
            Console.Write("  Mã số: ");
            MaSo = (Console.ReadLine() ?? "").Trim();

            Console.Write("  Trạng thái (1: Đang vận chuyển/bận, 0: Đang rảnh): ");
            int tt;
            while (!int.TryParse(Console.ReadLine(), out tt) || (tt != 0 && tt != 1))
            {
                Console.Write("  Chỉ nhập 0 hoặc 1: ");
            }
            DangVanChuyen = tt == 1;
        }

        public abstract void HienThi();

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

        protected static int DocSoNguyenKhongAm(string loiNhac)
        {
            int val;
            Console.Write(loiNhac);
            while (!int.TryParse(Console.ReadLine(), out val) || val < 0)
            {
                Console.Write("  Giá trị phải >= 0, nhập lại: ");
            }
            return val;
        }
    }

    public sealed class XeTai : PhuongTien
    {
        public double TrongTai { get; private set; }

        public override void Nhap()
        {
            base.Nhap();
            TrongTai = DocSoThucKhongAm("  Trọng tải (tấn/kg): ");
        }

        public override void HienThi()
        {
            Console.WriteLine($"  [Xe tải]   Mã: {MaSo,-10} | Trạng thái: {TrangThaiText,-16} | Trọng tải: {TrongTai:0.##}");
        }
    }

    public sealed class XeKhach : PhuongTien
    {
        public int SoChoNgoi { get; private set; }

        public override void Nhap()
        {
            base.Nhap();
            SoChoNgoi = DocSoNguyenKhongAm("  Số chỗ ngồi: ");
        }

        public override void HienThi()
        {
            Console.WriteLine($"  [Xe khách] Mã: {MaSo,-10} | Trạng thái: {TrangThaiText,-16} | Số chỗ ngồi: {SoChoNgoi}");
        }
    }

    public class DoiXe
    {
        private readonly List<PhuongTien> _danhSach = new List<PhuongTien>();

        public void NhapDanhSach()
        {
            Console.Write("Nhập số lượng phương tiện: ");
            int n;
            while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
            {
                Console.Write("Nhập lại số lượng (> 0): ");
            }

            _danhSach.Clear();
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\n--- Phương tiện thứ {i + 1} ---");
                Console.Write("Chọn loại (1: Xe tải, 2: Xe khách): ");
                int loai;
                while (!int.TryParse(Console.ReadLine(), out loai) || (loai != 1 && loai != 2))
                {
                    Console.Write("Chỉ chọn 1 hoặc 2: ");
                }

                PhuongTien pt = loai == 1 ? new XeTai() : new XeKhach();
                pt.Nhap();
                _danhSach.Add(pt);
            }
        }

        public void XuatTheoPhanLoai()
        {
            Console.WriteLine("\n=== DANH SÁCH XE TẢI ===");
            bool coXeTai = false;
            foreach (var pt in _danhSach)
            {
                if (pt is XeTai)
                {
                    pt.HienThi();
                    coXeTai = true;
                }
            }
            if (!coXeTai) Console.WriteLine("  (Không có xe tải)");

            Console.WriteLine("\n=== DANH SÁCH XE KHÁCH ===");
            bool coXeKhach = false;
            foreach (var pt in _danhSach)
            {
                if (pt is XeKhach)
                {
                    pt.HienThi();
                    coXeKhach = true;
                }
            }
            if (!coXeKhach) Console.WriteLine("  (Không có xe khách)");
        }

        public void XuatKhaNangVanChuyen()
        {
            int tongChoNgoiRanh = 0;
            double tongTrongTaiRanh = 0;

            foreach (var pt in _danhSach)
            {
                if (!pt.DangVanChuyen)
                {
                    if (pt is XeKhach xk) tongChoNgoiRanh += xk.SoChoNgoi;
                    else if (pt is XeTai xt) tongTrongTaiRanh += xt.TrongTai;
                }
            }

            Console.WriteLine("\n=== KHẢ NĂNG ĐÁP ỨNG VẬN CHUYỂN HIỆN TẠI (XE RẢNH) ===");
            Console.WriteLine($"- Vận chuyển hành khách: {tongChoNgoiRanh} chỗ ngồi");
            Console.WriteLine($"- Vận chuyển hàng hóa:   {tongTrongTaiRanh:0.##}");
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            DoiXe doiXe = new DoiXe();
            doiXe.NhapDanhSach();
            doiXe.XuatTheoPhanLoai();
            doiXe.XuatKhaNangVanChuyen();
        }
    }
}