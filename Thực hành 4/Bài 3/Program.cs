using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyHocVien
{
    class Person
    {
        public static readonly string[] TenMonHoc =
        {
            "Môn 1", "Môn 2", "Môn 3",
            "Môn 4", "Môn 5", "Môn 6",
            "Môn 7", "Môn 8", "Môn 9"
        };

        public string HoTen { get; set; } = "";
        public int NamSinh { get; set; }
        public double[] Diem { get; set; } = new double[9];

        public void Nhap(int index)
        {
            Console.WriteLine($"\n--- Nhập học viên thứ {index + 1} ---");
            Console.Write("  Họ tên: ");
            HoTen = (Console.ReadLine() ?? "").Trim();

            int namSinh;
            Console.Write("  Năm sinh: ");
            while (!int.TryParse(Console.ReadLine(), out namSinh) || namSinh < 1900 || namSinh > DateTime.Now.Year)
            {
                Console.Write("  Năm sinh không hợp lệ, nhập lại: ");
            }
            NamSinh = namSinh;

            for (int i = 0; i < Diem.Length; i++)
            {
                double d;
                Console.Write($"  Điểm {TenMonHoc[i]} (0 - 10): ");
                while (!double.TryParse(Console.ReadLine(), out d) || d < 0 || d > 10)
                {
                    Console.Write($"  Điểm không hợp lệ, nhập lại {TenMonHoc[i]} (0 - 10): ");
                }
                Diem[i] = d;
            }
        }

        public double TinhDiemTrungBinh()
        {
            double tong = 0;
            foreach (double d in Diem)
            {
                tong += d;
            }
            return tong / Diem.Length;
        }

        public bool CoMonDuoi5()
        {
            foreach (double d in Diem)
            {
                if (d < 5) return true;
            }
            return false;
        }

        public List<string> LayMonThiLai()
        {
            List<string> monThiLai = new List<string>();
            for (int i = 0; i < Diem.Length; i++)
            {
                if (Diem[i] < 5)
                {
                    monThiLai.Add($"{TenMonHoc[i]} ({Diem[i]:0.##})");
                }
            }
            return monThiLai;
        }

        public string XepLoaiXetTotNghiep()
        {
            if (CoMonDuoi5()) return "Thi lại";
            if (TinhDiemTrungBinh() > 7) return "Làm luận văn";
            return "Thi tốt nghiệp";
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.Write("Nhập số lượng học viên trong lớp: ");
            int n;
            while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
            {
                Console.Write("Nhập lại số lượng (> 0): ");
            }

            Person[] lop = new Person[n];
            int soLuanVan = 0;
            int soThiTotNghiep = 0;
            int soThiLai = 0;

            for (int i = 0; i < n; i++)
            {
                lop[i] = new Person();
                lop[i].Nhap(i);

                string loai = lop[i].XepLoaiXetTotNghiep();
                if (loai == "Làm luận văn") soLuanVan++;
                else if (loai == "Thi tốt nghiệp") soThiTotNghiep++;
                else soThiLai++;
            }

            Console.WriteLine("\n=== KẾT QUẢ XÉT TỐT NGHIỆP ===");
            Console.WriteLine($"- Số học viên làm luận văn tốt nghiệp: {soLuanVan}");
            Console.WriteLine($"- Số học viên thi tốt nghiệp: {soThiTotNghiep}");
            Console.WriteLine($"- Số học viên phải thi lại: {soThiLai}");

            Console.WriteLine("\n=== CHI TIẾT HỌC VIÊN THI LẠI ===");
            bool coNguoiThiLai = false;
            foreach (Person hv in lop)
            {
                List<string> monThiLai = hv.LayMonThiLai();
                if (monThiLai.Count > 0)
                {
                    coNguoiThiLai = true;
                    Console.WriteLine($"- {hv.HoTen} ({hv.NamSinh}): {string.Join(", ", monThiLai)}");
                }
            }

            if (!coNguoiThiLai)
            {
                Console.WriteLine("Không có học viên nào phải thi lại.");
            }
        }
    }
}