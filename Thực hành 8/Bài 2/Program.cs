using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QuanLyBuuPham
{
    public abstract class BuuPham
    {
        public string DiaChiNhan { get; set; } = "";
        public string NguoiNhan { get; set; } = "";
        protected BuuPham() { }

        protected BuuPham(string diaChiNhan, string nguoiNhan)
        {
            DiaChiNhan = diaChiNhan;
            NguoiNhan = nguoiNhan;
        }

        public virtual void Nhap()
        {
            Console.Write("  Địa chỉ nhận: ");
            DiaChiNhan = (Console.ReadLine() ?? "").Trim();

            Console.Write("  Người nhận: ");
            NguoiNhan = (Console.ReadLine() ?? "").Trim();
        }

        public abstract double TinhPhiVanChuyen();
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
    }

    public sealed class Thu : BuuPham
    {
        public bool LaThuNhanh { get; set; }

        public Thu() { }

        public Thu(string diaChiNhan, string nguoiNhan, bool laThuNhanh)
            : base(diaChiNhan, nguoiNhan)
        {
            LaThuNhanh = laThuNhanh;
        }

        public override void Nhap()
        {
            base.Nhap();
            Console.Write("  Loại thư (1: Chuyển nhanh, 0: Thư thường): ");
            int loai;
            while (!int.TryParse(Console.ReadLine(), out loai) || (loai != 0 && loai != 1))
            {
                Console.Write("  Chỉ nhập 0 hoặc 1: ");
            }
            LaThuNhanh = loai == 1;
        }

        public override double TinhPhiVanChuyen()
        {
            return LaThuNhanh ? 3000.0 : 500.0;
        }

        public override void HienThi()
        {
            string loaiText = LaThuNhanh ? "Chuyển nhanh" : "Thư thường";
            Console.WriteLine(
                $"[Thư - {loaiText,-13}] Người nhận: {NguoiNhan,-18} | Địa chỉ: {DiaChiNhan,-20} | Phí: {TinhPhiVanChuyen():N0}"
            );
        }
    }

    public sealed class HangHoa : BuuPham
    {
        public double TrongLuong { get; set; }

        public HangHoa() { }

        public HangHoa(string diaChiNhan, string nguoiNhan, double trongLuong)
            : base(diaChiNhan, nguoiNhan)
        {
            TrongLuong = trongLuong;
        }

        public override void Nhap()
        {
            base.Nhap();
            TrongLuong = DocSoThucKhongAm("  Trọng lượng: ");
        }

        public override double TinhPhiVanChuyen()
        {
            return 10000.0 * TrongLuong;
        }

        public override void HienThi()
        {
            Console.WriteLine(
                $"[Hàng hóa       ] Người nhận: {NguoiNhan,-18} | Địa chỉ: {DiaChiNhan,-20} | TL: {TrongLuong:0.##} | Phí: {TinhPhiVanChuyen():N0}"
            );
        }
    }

    public class QuanLyBuuPhamService
    {
        private readonly List<BuuPham> _danhSach = new List<BuuPham>();

        public void KhoiTaoTuDong2HangHoa2Thu()
        {
            _danhSach.Clear();
            _danhSach.Add(new HangHoa("Hà Nội", "Nguyễn Văn An", 2.5));
            _danhSach.Add(new HangHoa("Hưng Yên", "Trần Thị Bình", 1.2));
            _danhSach.Add(new Thu("Hải Phòng", "Nguyễn Văn An", false));
            _danhSach.Add(new Thu("Đà Nẵng", "Lê Hoàng Cường", true));
        }

        public void NhapDanhSach()
        {
            Console.Write("Nhập số lượng bưu phẩm: ");
            int n;
            while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
            {
                Console.Write("Nhập lại số lượng (> 0): ");
            }

            _danhSach.Clear();
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\n--- Bưu phẩm thứ {i + 1} ---");
                Console.Write("Chọn loại (1: Thư, 2: Hàng hóa): ");
                int loai;
                while (!int.TryParse(Console.ReadLine(), out loai) || (loai != 1 && loai != 2))
                {
                    Console.Write("Chỉ chọn 1 hoặc 2: ");
                }

                BuuPham bp = loai == 1 ? new Thu() : new HangHoa();
                bp.Nhap();
                _danhSach.Add(bp);
            }
        }

        public void XuatDanhSach(string tieuDe = "DANH SÁCH BƯU PHẨM")
        {
            Console.WriteLine($"\n=== {tieuDe} ===");
            if (_danhSach.Count == 0)
            {
                Console.WriteLine("(Danh sách rỗng)");
                return;
            }
            foreach (var bp in _danhSach)
            {
                bp.HienThi();
            }
        }

        public int DemTongSoHangHoa()
        {
            return _danhSach.OfType<HangHoa>().Count();
        }

        public void XuatThuTheoNguoiNhan(string tenX)
        {
            Console.WriteLine($"\n=== CÁC THƯ CỦA NGƯỜI NHẬN '{tenX}' ===");
            var dsThu = _danhSach
                .OfType<Thu>()
                .Where(t => string.Equals(t.NguoiNhan, tenX, StringComparison.CurrentCultureIgnoreCase))
                .ToList();

            if (dsThu.Count == 0)
            {
                Console.WriteLine("(Không tìm thấy thư nào)");
                return;
            }
            foreach (var thu in dsThu)
            {
                thu.HienThi();
            }
        }

        public void SapXepTangTenVaPhi()
        {
            _danhSach.Sort((a, b) =>
            {
                int cmp = string.Compare(a.NguoiNhan, b.NguoiNhan, StringComparison.CurrentCultureIgnoreCase);
                if (cmp != 0) return cmp;
                return a.TinhPhiVanChuyen().CompareTo(b.TinhPhiVanChuyen());
            });
        }

        public int XoaThuThuong()
        {
            return _danhSach.RemoveAll(bp => bp is Thu thu && !thu.LaThuNhanh);
        }

        public double TinhTongPhiVanChuyen()
        {
            return _danhSach.Sum(bp => bp.TinhPhiVanChuyen());
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            var ql = new QuanLyBuuPhamService();

            ql.KhoiTaoTuDong2HangHoa2Thu();
            ql.XuatDanhSach("SAU KHI NHẬP TỰ ĐỘNG (2 HÀNG HÓA, 2 THƯ)");

            Console.WriteLine($"\nTổng số hàng hóa: {ql.DemTongSoHangHoa()}");

            ql.XuatThuTheoNguoiNhan("Nguyễn Văn An");

            ql.SapXepTangTenVaPhi();
            ql.XuatDanhSach("SAU KHI SẮP XẾP");

            int soXoa = ql.XoaThuThuong();
            Console.WriteLine($"\nĐã xóa {soXoa} thư thường.");
            ql.XuatDanhSach("SAU KHI XÓA THƯ THƯỜNG");

            Console.WriteLine($"\nTổng phí vận chuyển: {ql.TinhTongPhiVanChuyen():N0}");

            Console.Write("\nBạn có muốn nhập thủ công danh sách mới không? (y/n): ");
            if ((Console.ReadLine() ?? "").Trim().ToLower() == "y")
            {
                ql.NhapDanhSach();
                ql.XuatDanhSach("DANH SÁCH NHẬP THỦ CÔNG");
                Console.WriteLine($"Tổng phí vận chuyển: {ql.TinhTongPhiVanChuyen():N0}");
            }
        }
    }
}