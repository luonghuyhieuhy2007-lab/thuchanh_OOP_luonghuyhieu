using System;

namespace BaiTapVectơ
{
    class Vectơ
    {
        // Cấp phát vùng nhớ động trên heap bằng mảng double[]
        private double[] thanhPhan;

        // Thuộc tính chỉ đọc lấy số chiều của vectơ
        public int SoChieu
        {
            get { return thanhPhan != null ? thanhPhan.Length : 0; }
        }

        // Indexer truy cập/cập nhật từng thành phần v[i]
        public double this[int i]
        {
            get
            {
                if (i < 0 || i >= SoChieu)
                    throw new IndexOutOfRangeException("Chỉ số thành phần vectơ nằm ngoài phạm vi.");
                return thanhPhan[i];
            }
            set
            {
                if (i < 0 || i >= SoChieu)
                    throw new IndexOutOfRangeException("Chỉ số thành phần vectơ nằm ngoài phạm vi.");
                thanhPhan[i] = value;
            }
        }

        // 1. Phương thức khởi tạo (mặc định hoặc theo số chiều n)
        public Vectơ(int soChieu = 3)
        {
            if (soChieu <= 0)
                throw new ArgumentException("Số chiều của vectơ phải lớn hơn 0.");

            thanhPhan = new double[soChieu];
        }

        // Khởi tạo từ mảng có sẵn (sao chép giá trị để tránh dùng chung tham chiếu)
        public Vectơ(double[] duLieu)
        {
            if (duLieu == null || duLieu.Length == 0)
                throw new ArgumentException("Mảng dữ liệu không hợp lệ.");

            thanhPhan = new double[duLieu.Length];
            Array.Copy(duLieu, thanhPhan, duLieu.Length);
        }

        // 2. Phương thức sao chép (copy constructor - sao chép sâu vùng nhớ)
        public Vectơ(Vectơ other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other), "Vectơ nguồn không được null.");

            thanhPhan = new double[other.SoChieu];
            Array.Copy(other.thanhPhan, thanhPhan, other.SoChieu);
        }

        // 3. Phương thức nhập vectơ
        public void Nhap()
        {
            Console.WriteLine($"Nhập {SoChieu} thành phần của vectơ:");
            for (int i = 0; i < SoChieu; i++)
            {
                while (true)
                {
                    Console.Write($"  - Thành phần [{i}]: ");
                    if (double.TryParse(Console.ReadLine(), out double giaTri))
                    {
                        thanhPhan[i] = giaTri;
                        break;
                    }
                    Console.WriteLine("    Giá trị không hợp lệ! Vui lòng nhập số thực.");
                }
            }
        }

        // 3. Phương thức hiện vectơ
        public void Hien()
        {
            Console.Write("(");
            for (int i = 0; i < SoChieu; i++)
            {
                Console.Write($"{thanhPhan[i]:0.##}");
                if (i < SoChieu - 1)
                    Console.Write(", ");
            }
            Console.WriteLine(")");
        }

        // Kiểm tra cùng số chiều trước khi tính toán
        private static void KiemTraCungSoChieu(Vectơ a, Vectơ b)
        {
            if (a == null || b == null)
                throw new ArgumentNullException("Vectơ không được null.");
            if (a.SoChieu != b.SoChieu)
                throw new InvalidOperationException($"Hai vectơ phải cùng số chiều ({a.SoChieu} != {b.SoChieu}).");
        }

        // 4a. Phương thức tính tổng hai vectơ (trả về đối tượng Vectơ mới)
        public Vectơ Tong(Vectơ other)
        {
            KiemTraCungSoChieu(this, other);
            Vectơ ketQua = new Vectơ(SoChieu);
            for (int i = 0; i < SoChieu; i++)
            {
                ketQua.thanhPhan[i] = this.thanhPhan[i] + other.thanhPhan[i];
            }
            return ketQua;
        }

        // 4b. Phương thức tính hiệu hai vectơ: this - other (trả về đối tượng Vectơ mới)
        public Vectơ Hieu(Vectơ other)
        {
            KiemTraCungSoChieu(this, other);
            Vectơ ketQua = new Vectơ(SoChieu);
            for (int i = 0; i < SoChieu; i++)
            {
                ketQua.thanhPhan[i] = this.thanhPhan[i] - other.thanhPhan[i];
            }
            return ketQua;
        }

        // 4c. Phương thức tính tích vô hướng hai vectơ (trả về giá trị double)
        public double TichVoHuong(Vectơ other)
        {
            KiemTraCungSoChieu(this, other);
            double tich = 0;
            for (int i = 0; i < SoChieu; i++)
            {
                tich += this.thanhPhan[i] * other.thanhPhan[i];
            }
            return tich;
        }

        // Nạp chồng toán tử + và - để gọi gọn hơn nếu cần
        public static Vectơ operator +(Vectơ a, Vectơ b) => a.Tong(b);
        public static Vectơ operator -(Vectơ a, Vectơ b) => a.Hieu(b);
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            int n;
            while (true)
            {
                Console.Write("Nhập số chiều của hai vectơ: ");
                if (int.TryParse(Console.ReadLine(), out n) && n > 0)
                    break;
                Console.WriteLine("Số chiều phải là số nguyên dương!");
            }

            Vectơ v1 = new Vectơ(n);
            Vectơ v2 = new Vectơ(n);

            Console.WriteLine("\n--- Nhập vectơ 1 ---");
            v1.Nhap();

            Console.WriteLine("\n--- Nhập vectơ 2 ---");
            v2.Nhap();

            // Kiểm tra phương thức sao chép
            Vectơ v1Copy = new Vectơ(v1);

            Console.WriteLine("\n--- Kết quả ---");
            Console.Write("Vectơ 1: ");
            v1.Hien();

            Console.Write("Vectơ 1 (bản sao): ");
            v1Copy.Hien();

            Console.Write("Vectơ 2: ");
            v2.Hien();

            Vectơ tong = v1.Tong(v2);
            Console.Write("Tổng (v1 + v2): ");
            tong.Hien();

            Vectơ hieu = v1.Hieu(v2);
            Console.Write("Hiệu (v1 - v2): ");
            hieu.Hien();

            double tich = v1.TichVoHuong(v2);
            Console.WriteLine($"Tích vô hướng (v1 · v2): {tich:0.##}");

            Console.WriteLine("\nNhấn phím bất kỳ để thoát...");
            Console.ReadKey();
        }
    }
}