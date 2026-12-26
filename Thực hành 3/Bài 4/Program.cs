using System;
using System.Collections.Generic;

namespace BaiTapQuanLyHocSinh
{
    // Lớp HocSinh lưu thông tin từng học sinh
    class HocSinh
    {
        private string hoTen;
        private double diemToan;
        private double diemLi;
        private double diemHoa;

        // Thuộc tính cho Họ tên
        public string HoTen
        {
            get { return hoTen; }
            set { hoTen = value; }
        }

        // Các thuộc tính chỉ đọc (read-only) cho điểm Toán, Lý, Hóa
        public double DiemToan
        {
            get { return diemToan; }
        }

        public double DiemLi
        {
            get { return diemLi; }
        }

        public double DiemHoa
        {
            get { return diemHoa; }
        }

        // Phương thức khởi tạo mặc định
        public HocSinh()
        {
            hoTen = "";
            diemToan = 0;
            diemLi = 0;
            diemHoa = 0;
        }

        // Phương thức khởi tạo đầy đủ tham số
        public HocSinh(string hoTen, double diemToan, double diemLi, double diemHoa)
        {
            this.hoTen = hoTen;
            this.diemToan = diemToan;
            this.diemLi = diemLi;
            this.diemHoa = diemHoa;
        }

        // Nhập thông tin học sinh từ bàn phím
        public void NhapThongTin()
        {
            Console.Write("  - Họ tên: ");
            hoTen = Console.ReadLine();

            diemToan = NhapDiemHopLe("  - Điểm Toán (0 - 10): ");
            diemLi = NhapDiemHopLe("  - Điểm Lí (0 - 10): ");
            diemHoa = NhapDiemHopLe("  - Điểm Hóa (0 - 10): ");
        }

        private double NhapDiemHopLe(string loiNhac)
        {
            double diem;
            while (true)
            {
                Console.Write(loiNhac);
                if (double.TryParse(Console.ReadLine(), out diem) && diem >= 0 && diem <= 10)
                {
                    return diem;
                }
                Console.WriteLine("    Điểm không hợp lệ! Vui lòng nhập số từ 0 đến 10.");
            }
        }

        // Kiểm tra điều kiện thi lại (mặc định: có ít nhất 1 môn dưới 5.0)
        public bool PhaiThiLai(double diemDat = 5.0)
        {
            return diemToan < diemDat || diemLi < diemDat || diemHoa < diemDat;
        }

        // Hiển thị thông tin học sinh
        public void HienThi()
        {
            Console.WriteLine($"Họ tên: {hoTen,-25} | Toán: {diemToan,4:0.##} | Lí: {diemLi,4:0.##} | Hóa: {diemHoa,4:0.##}");
        }
    }

    // Lớp QuanLY quản lý danh sách học sinh và xử lý yêu cầu
    class QuanLY
    {
        private List<HocSinh> danhSachHS;
        private readonly double diemChuan;

        public QuanLY(double diemChuan = 5.0)
        {
            danhSachHS = new List<HocSinh>();
            this.diemChuan = diemChuan;
        }

        // Nhập danh sách học sinh với số lượng tùy ý
        public void NhapDanhSach()
        {
            int n;
            while (true)
            {
                Console.Write("Nhập số lượng học sinh: ");
                if (int.TryParse(Console.ReadLine(), out n) && n >= 0)
                {
                    break;
                }
                Console.WriteLine("Số lượng không hợp lệ! Vui lòng nhập số nguyên >= 0.");
            }

            danhSachHS.Clear();
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\nNhập thông tin học sinh thứ {i + 1}:");
                HocSinh hs = new HocSinh();
                hs.NhapThongTin();
                danhSachHS.Add(hs);
            }
        }

        // Hiển thị danh sách học sinh phải thi lại
        public void HienThiDanhSachThiLai()
        {
            Console.WriteLine($"\n--- DANH SÁCH HỌC SINH PHẢI THI LẠI (Điểm < {diemChuan}) ---");
            List<HocSinh> dsThiLai = new List<HocSinh>();

            foreach (HocSinh hs in danhSachHS)
            {
                // Đọc trực tiếp thông qua các thuộc tính chỉ đọc DiemToan, DiemLi, DiemHoa
                if (hs.DiemToan < diemChuan || hs.DiemLi < diemChuan || hs.DiemHoa < diemChuan)
                {
                    dsThiLai.Add(hs);
                }
            }

            if (dsThiLai.Count == 0)
            {
                Console.WriteLine("Không có học sinh nào phải thi lại");
            }
            else
            {
                for (int i = 0; i < dsThiLai.Count; i++)
                {
                    Console.Write($"{i + 1}. ");
                    dsThiLai[i].HienThi();
                }
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            QuanLY ql = new QuanLY(diemChuan: 5.0);
            ql.NhapDanhSach();
            ql.HienThiDanhSachThiLai();

            Console.WriteLine("\nNhấn phím bất kỳ để thoát...");
            Console.ReadKey();
        }
    }
}