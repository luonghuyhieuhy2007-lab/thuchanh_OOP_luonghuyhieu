using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QuanLyBaoHiem
{
    public abstract class BaoHiem
    {
        public string TenNguoiMua { get; set; } = "";
        public int ThoiHanThang { get; set; }
        public double SoTienPhaiDong { get; set; }

        public virtual void Nhap()
        {
            Console.Write("    Tên người mua: ");
            TenNguoiMua = (Console.ReadLine() ?? "").Trim();

            ThoiHanThang = DocSoNguyenDuong("    Thời hạn (tháng): ");
            SoTienPhaiDong = DocSoThucKhongAm("    Số tiền phải đóng (USD): ");
        }

        public abstract double TinhHoaHong();
        public abstract void HienThi();

        protected static int DocSoNguyenDuong(string loiNhac)
        {
            int val;
            Console.Write(loiNhac);
            while (!int.TryParse(Console.ReadLine(), out val) || val <= 0)
            {
                Console.Write("    Giá trị phải > 0, nhập lại: ");
            }
            return val;
        }

        protected static double DocSoThucKhongAm(string loiNhac)
        {
            double val;
            Console.Write(loiNhac);
            while (!double.TryParse(Console.ReadLine(), out val) || val < 0)
            {
                Console.Write("    Giá trị phải >= 0, nhập lại: ");
            }
            return val;
        }
    }

    public sealed class BaoHiemNganHan : BaoHiem
    {
        public override double TinhHoaHong()
        {
            return SoTienPhaiDong * 0.05;
        }

        public override void HienThi()
        {
            Console.WriteLine(
                $"      [Ngắn hạn] Người mua: {TenNguoiMua,-18} | {ThoiHanThang,2} tháng | Tiền: {SoTienPhaiDong,8:0.##} USD | Hoa hồng: {TinhHoaHong(),7:0.##} USD"
            );
        }
    }

    public sealed class BaoHiemDaiHan : BaoHiem
    {
        public double SoTienDongHangThang { get; set; }

        public override void Nhap()
        {
            base.Nhap();
            while (ThoiHanThang <= 12)
            {
                Console.WriteLine("    Bảo hiểm dài hạn phải có thời hạn trên 12 tháng.");
                ThoiHanThang = DocSoNguyenDuong("    Nhập lại thời hạn (> 12 tháng): ");
            }
            SoTienDongHangThang = DocSoThucKhongAm("    Số tiền đóng hàng tháng (USD): ");
        }

        public override double TinhHoaHong()
        {
            return SoTienDongHangThang * 0.5;
        }

        public override void HienThi()
        {
            Console.WriteLine(
                $"      [Dài hạn ] Người mua: {TenNguoiMua,-18} | {ThoiHanThang,2} tháng | Tiền: {SoTienPhaiDong,8:0.##} USD | Tháng: {SoTienDongHangThang,7:0.##} | Hoa hồng: {TinhHoaHong(),7:0.##} USD"
            );
        }
    }

    public class NhanVienBaoHiem
    {
        public string Ten { get; set; } = "";
        public double HeSoLuong { get; set; }
        public List<BaoHiem> DanhSachBaoHiem { get; } = new List<BaoHiem>();

        public double TongTienBan => DanhSachBaoHiem.Sum(bh => bh.SoTienPhaiDong);
        public double TongHoaHong => DanhSachBaoHiem.Sum(bh => bh.TinhHoaHong());
        public bool DuocThuong100 => DanhSachBaoHiem.Any(bh => bh.SoTienPhaiDong > 10000.0);
        public bool BiPhat30 => TongTienBan < 10000.0;

        public double TinhThuongPhat()
        {
            double dieuChinh = 0;
            if (DuocThuong100) dieuChinh += 100.0;
            if (BiPhat30) dieuChinh -= 30.0;
            return dieuChinh;
        }

        public double TinhLuong()
        {
            double luongCoBanVaHoaHong = 40.0 * HeSoLuong + 0.01 * (TongTienBan - TongHoaHong);
            return luongCoBanVaHoaHong + TinhThuongPhat();
        }

        public void Nhap()
        {
            Console.Write("  Tên nhân viên: ");
            Ten = (Console.ReadLine() ?? "").Trim();

            double hsl;
            Console.Write("  Hệ số lương: ");
            while (!double.TryParse(Console.ReadLine(), out hsl) || hsl < 0)
            {
                Console.Write("  Không hợp lệ, nhập lại (>= 0): ");
            }
            HeSoLuong = hsl;

            int soBh;
            Console.Write("  Số bảo hiểm bán được: ");
            while (!int.TryParse(Console.ReadLine(), out soBh) || soBh < 0)
            {
                Console.Write("  Không hợp lệ, nhập lại (>= 0): ");
            }

            DanhSachBaoHiem.Clear();
            for (int i = 0; i < soBh; i++)
            {
                Console.WriteLine($"  --- Bảo hiểm thứ {i + 1} ---");
                Console.Write("    Chọn loại (1: Ngắn hạn, 2: Dài hạn): ");
                int loai;
                while (!int.TryParse(Console.ReadLine(), out loai) || (loai != 1 && loai != 2))
                {
                    Console.Write("    Chỉ chọn 1 hoặc 2: ");
                }

                BaoHiem bh = loai == 1 ? new BaoHiemNganHan() : new BaoHiemDaiHan();
                bh.Nhap();
                DanhSachBaoHiem.Add(bh);
            }
        }

        public void HienThi()
        {
            Console.WriteLine(
                $"\nNhân viên: {Ten} | HSL: {HeSoLuong:0.##} | Tổng bán: {TongTienBan:0.##} USD | Hoa hồng: {TongHoaHong:0.##} USD | Thưởng/Phạt: {TinhThuongPhat():+0.##;-0.##;0} USD | Lương: {TinhLuong():0.##} USD"
            );
            if (DanhSachBaoHiem.Count == 0)
            {
                Console.WriteLine("      (Chưa bán bảo hiểm nào)");
                return;
            }
            foreach (var bh in DanhSachBaoHiem)
            {
                bh.HienThi();
            }
        }
    }

    public class QuanLyCongTyBaoHiem
    {
        private readonly List<NhanVienBaoHiem> _nhanViens = new List<NhanVienBaoHiem>();

        public void NhapDanhSach()
        {
            int n;
            Console.Write("Nhập số lượng nhân viên: ");
            while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
            {
                Console.Write("Nhập lại số lượng (> 0): ");
            }

            _nhanViens.Clear();
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\n=== Nhân viên thứ {i + 1} ===");
                var nv = new NhanVienBaoHiem();
                nv.Nhap();
                _nhanViens.Add(nv);
            }
        }

        public void XuatTatCa()
        {
            Console.WriteLine("\n================ DANH SÁCH NHÂN VIÊN & BẢO HIỂM ================");
            foreach (var nv in _nhanViens)
            {
                nv.HienThi();
            }
        }

        public void XuatHoaHongLonHon50()
        {
            Console.WriteLine("\n=== NHÂN VIÊN CÓ TIỀN HOA HỒNG > 50 USD ===");
            var ds = _nhanViens.Where(nv => nv.TongHoaHong > 50.0).ToList();
            if (ds.Count == 0)
            {
                Console.WriteLine("(Không có)");
                return;
            }
            foreach (var nv in ds)
            {
                Console.WriteLine($"- {nv.Ten}: {nv.TongHoaHong:0.##} USD");
            }
        }

        public void XuatBiPhat()
        {
            Console.WriteLine("\n=== NHÂN VIÊN BỊ PHẠT TIỀN (TỔNG BÁN < 10000 USD) ===");
            var ds = _nhanViens.Where(nv => nv.BiPhat30).ToList();
            if (ds.Count == 0)
            {
                Console.WriteLine("(Không có)");
                return;
            }
            foreach (var nv in ds)
            {
                Console.WriteLine($"- {nv.Ten}: tổng bán {nv.TongTienBan:0.##} USD (-30 USD)");
            }
        }

        public void XuatDuocThuong100()
        {
            Console.WriteLine("\n=== NHÂN VIÊN ĐƯỢC THƯỞNG 100 USD ===");
            var ds = _nhanViens.Where(nv => nv.DuocThuong100).ToList();
            if (ds.Count == 0)
            {
                Console.WriteLine("(Không có)");
                return;
            }
            foreach (var nv in ds)
            {
                Console.WriteLine($"- {nv.Ten}");
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            var ql = new QuanLyCongTyBaoHiem();
            ql.NhapDanhSach();
            ql.XuatTatCa();
            ql.XuatHoaHongLonHon50();
            ql.XuatBiPhat();
            ql.XuatDuocThuong100();
        }
    }
}