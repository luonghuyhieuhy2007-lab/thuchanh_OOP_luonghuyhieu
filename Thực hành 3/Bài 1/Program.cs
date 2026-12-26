using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bài_1
{
    class Phanso
    {
        // Thuộc tính của lớp
        private int ts;
        private int ms;

        // 1. Phương thức khởi tạo không tham số
        public Phanso()
        {
            ts = 0;
            ms = 1;
        }

        // 2. Phương thức khởi tạo hai tham số (Nạp chồng constructor)
        public Phanso(int tu, int mau)
        {
            ts = tu;
            // Đảm bảo mẫu số khác 0
            ms = (mau == 0) ? 1 : mau;
        }

        // 3. Phương thức nhập thông tin cho phân số
        public void Nhap()
        {
            Console.Write("Nhập tử số: ");
            ts = int.Parse(Console.ReadLine());
            do
            {
                Console.Write("Nhập mẫu số (khác 0): ");
                ms = int.Parse(Console.ReadLine());
                if (ms == 0)
                {
                    Console.WriteLine("Mẫu số phải khác 0. Vui lòng nhập lại!");
                }
            } while (ms == 0);
        }

        // Phương thức phụ tìm Ước chung lớn nhất để rút gọn phân số
        private int UCLN(int a, int b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);
            while (b != 0)
            {
                int r = a % b;
                a = b;
                b = r;
            }
            return a;
        }

        // Phương thức rút gọn phân số
        public void RutGon()
        {
            if (ts == 0)
            {
                ms = 1;
                return;
            }
            int ucln = UCLN(ts, ms);
            ts /= ucln;
            ms /= ucln;

            // Đưa dấu trừ lên tử số nếu mẫu âm
            if (ms < 0)
            {
                ts = -ts;
                ms = -ms;
            }
        }

        // 4. Phương thức cộng hai phân số
        public Phanso Cong(Phanso ps2)
        {
            Phanso kq = new Phanso();
            kq.ts = this.ts * ps2.ms + ps2.ts * this.ms;
            kq.ms = this.ms * ps2.ms;
            kq.RutGon();
            return kq;
        }

        // 5. Phương thức cộng phân số với một số nguyên (Nạp chồng phương thức Cong)
        public Phanso Cong(int soNguyen)
        {
            // Quy đồng số nguyên thành phân số (soNguyen / 1)
            Phanso psSoNguyen = new Phanso(soNguyen, 1);
            return this.Cong(psSoNguyen);
        }

        // 6. Phương thức trừ hai phân số
        public Phanso Tru(Phanso ps2)
        {
            Phanso kq = new Phanso();
            kq.ts = this.ts * ps2.ms - ps2.ts * this.ms;
            kq.ms = this.ms * ps2.ms;
            kq.RutGon();
            return kq;
        }

        // 7. Phương thức trừ một phân số cho một số nguyên (Nạp chồng phương thức Tru)
        public Phanso Tru(int soNguyen)
        {
            Phanso psSoNguyen = new Phanso(soNguyen, 1);
            return this.Tru(psSoNguyen);
        }

        // 8. Phương thức in kết quả ra màn hình
        public void HienThi()
        {
            RutGon();
            if (ms == 1)
                Console.WriteLine($"{ts}");
            else
                Console.WriteLine($"{ts}/{ms}");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            // Khởi tạo phân số 1 bằng constructor không tham số và nhập dữ liệu
            Phanso ps1 = new Phanso();
            Console.WriteLine("--- Nhập phân số thứ nhất ---");
            ps1.Nhap();

            // Khởi tạo phân số 2 bằng constructor có tham số
            Phanso ps2 = new Phanso(3, 4);

            Console.Write("\nPhân số 1 vừa nhập: ");
            ps1.HienThi();
            Console.Write("Phân số 2: ");
            ps2.HienThi();

            // Thử nghiệm nạp chồng phương thức Cộng
            Phanso tong2PS = ps1.Cong(ps2);
            Console.Write("\nTổng 2 phân số: ");
            tong2PS.HienThi();

            Phanso tongVoiSo = ps1.Cong(5);
            Console.Write("Tổng phân số 1 với số 5 (ps1 + 5): ");
            tongVoiSo.HienThi();

            // Thử nghiệm nạp chồng phương thức Trừ
            Phanso hieu2PS = ps1.Tru(ps2);
            Console.Write("\nHiệu 2 phân số: ");
            hieu2PS.HienThi();

            Phanso hieuVoiSo = ps1.Tru(2);
            Console.Write("Hiệu phân số 1 trừ số 2: ");
            hieuVoiSo.HienThi();

            Console.ReadKey();
        }
    }
}
