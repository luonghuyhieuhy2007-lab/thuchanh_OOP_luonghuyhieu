using System;
using System.Text;

namespace QuanLySucKhoe
{
    class NGUOI
    {
        private string hoTen;
        private int namSinh;
        private double chieuCao;   // mét (1.2 - 1.8)
        private double trongLuong; // kg (35 - 150)

        // Khởi tạo mặc định
        public NGUOI()
        {
            hoTen = "Chưa rõ";
            namSinh = 2000;
            chieuCao = 1.6;
            trongLuong = 55;
        }

        // Khởi tạo sao chép
        public NGUOI(NGUOI other)
        {
            if (other == null) throw new ArgumentNullException(nameof(other));
            hoTen = other.hoTen;
            namSinh = other.namSinh;
            chieuCao = other.chieuCao;
            trongLuong = other.trongLuong;
        }

        // Khởi tạo 4 tham số
        public NGUOI(string hoTen, int namSinh, double chieuCao, double trongLuong)
        {
            this.hoTen = hoTen;
            this.namSinh = namSinh;
            ChieuCao = chieuCao;
            TrongLuong = trongLuong;
        }

        public string HoTen
        {
            get => hoTen;
            set => hoTen = string.IsNullOrWhiteSpace(value) ? "Chưa rõ" : value.Trim();
        }

        public int NamSinh
        {
            get => namSinh;
            set => namSinh = value;
        }

        public double ChieuCao
        {
            get => chieuCao;
            set
            {
                if (value < 1.2 || value > 1.8)
                    throw new ArgumentOutOfRangeException(nameof(ChieuCao), "Chiều cao phải nằm trong khoảng 1.2m đến 1.8m.");
                chieuCao = value;
            }
        }

        public double TrongLuong
        {
            get => trongLuong;
            set
            {
                if (value < 35 || value > 150)
                    throw new ArgumentOutOfRangeException(nameof(TrongLuong), "Trọng lượng phải nằm trong khoảng 35kg đến 150kg.");
                trongLuong = value;
            }
        }

        public double TinhChiSoK()
        {
            return trongLuong / (chieuCao * chieuCao);
        }

        // Trả về: 0 (tốt), -1 (gầy ốm), +1 (béo phì)
        public int TinhTrangSucKhoe()
        {
            double k = TinhChiSoK();
            if (k < 19) return -1;
            if (k > 25) return 1;
            return 0;
        }

        public string MoTaSucKhoe()
        {
            return TinhTrangSucKhoe() switch
            {
                -1 => "Gầy ốm",
                0 => "Sức khỏe tốt",
                1 => "Béo phì",
                _ => "Không xác định"
            };
        }

        // Trọng lượng cần tăng thêm để đạt K = 19 (giữ nguyên chiều cao)
        public double CanTangDeDatChuan()
        {
            double trongLuongChuan = 19.0 * chieuCao * chieuCao;
            return Math.Max(0, trongLuongChuan - trongLuong);
        }

        // Phép toán cộng giữa 2 người -> tổng trọng lượng
        public static double operator +(NGUOI a, NGUOI b)
        {
            return a.trongLuong + b.trongLuong;
        }

        // Phép toán cộng giữa 1 người và 1 số thực f -> tổng trọng lượng + f
        public static double operator +(NGUOI a, double f)
        {
            return a.trongLuong + f;
        }

        public static double operator +(double f, NGUOI a)
        {
            return f + a.trongLuong;
        }

        public override string ToString()
        {
            double k = TinhChiSoK();
            return $"Họ tên: {hoTen,-20} | Năm sinh: {namSinh} | Cao: {chieuCao:0.00}m | Nặng: {trongLuong:0.#}kg | K: {k:0.00} | Tình trạng: {MoTaSucKhoe()}";
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            // 1. Khai báo mảng 5 người với dữ liệu tùy ý
            NGUOI[] danhSach =
            {
                new NGUOI("Nguyễn Văn An", 1998, 1.75, 82),
                new NGUOI("Trần Thị Bình", 2001, 1.62, 46),
                new NGUOI("Lê Hoàng Cường", 1996, 1.72, 74),
                new NGUOI("Phạm Minh Dung", 2000, 1.68, 50),
                new NGUOI("Đỗ Quốc Em", 1999, 1.78, 60)
            };

            // Kiểm thử nhanh hàm khởi tạo sao chép & toán tử +
            NGUOI banSao = new NGUOI(danhSach[0]);
            Console.WriteLine($"Test toán tử + (người 0 + người 1): {danhSach[0] + danhSach[1]:0.#} kg");
            Console.WriteLine($"Test toán tử + (người 1 + 5.5): {danhSach[1] + 5.5:0.#} kg");
            Console.WriteLine($"Test sao chép: {banSao.HoTen}\n");

            // 2. In thông tin từng người
            Console.WriteLine("=== DANH SÁCH 5 NGƯỜI ===");
            foreach (var nguoi in danhSach)
            {
                Console.WriteLine(nguoi.ToString());
            }

            // 3. In người có chiều cao >= 1.7m và trọng lượng >= 70kg
            Console.WriteLine("\n=== NGƯỜI CÓ CHIỀU CAO >= 1.7m VÀ TRỌNG LƯỢNG >= 70kg ===");
            bool coNguoiThoa = false;
            foreach (var nguoi in danhSach)
            {
                if (nguoi.ChieuCao >= 1.7 && nguoi.TrongLuong >= 70)
                {
                    Console.WriteLine(nguoi.ToString());
                    coNguoiThoa = true;
                }
            }
            if (!coNguoiThoa) Console.WriteLine("Không có.");

            // 4. Người gầy ốm (K < 19) và số kg cần tăng để đạt K = 19
            Console.WriteLine("\n=== NGƯỜI GẦY ỐM CẦN TĂNG CÂN ĐỂ ĐẠT K = 19 ===");
            bool coGayOm = false;
            foreach (var nguoi in danhSach)
            {
                if (nguoi.TinhTrangSucKhoe() == -1)
                {
                    Console.WriteLine($"- {nguoi.HoTen}: cần tăng thêm {nguoi.CanTangDeDatChuan():0.00} kg");
                    coGayOm = true;
                }
            }
            if (!coGayOm) Console.WriteLine("Không có người gầy ốm.");

            // 5. Chọn loại xe phù hợp để chở cả 5 người
            double tongTrongLuong = 0;
            foreach (var nguoi in danhSach)
            {
                tongTrongLuong += nguoi.TrongLuong;
            }

            int[] taiTrongXe = { 250, 450, 500, 1000 };
            Console.WriteLine($"\nTổng trọng lượng 5 người: {tongTrongLuong:0.#} kg");
            Console.Write("Các loại xe có thể chở đủ 5 người: ");
            bool coXe = false;
            foreach (int tai in taiTrongXe)
            {
                if (tai >= tongTrongLuong)
                {
                    if (coXe) Console.Write(", ");
                    Console.Write($"{tai}kg");
                    coXe = true;
                }
            }
            Console.WriteLine(coXe ? "" : "Không có xe nào đủ tải.");
        }
    }
}