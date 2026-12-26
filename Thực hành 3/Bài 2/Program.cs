using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bài_2
{
    class Units
    {
        // Phương thức phụ tính giai thừa (dùng nội bộ cho Tổ hợp và Chỉnh hợp)
        private static long GiaiThua(int n)
        {
            if (n < 0) return 0;
            long gt = 1;
            for (int i = 2; i <= n; i++)
            {
                gt *= i;
            }
            return gt;
        }

        // 1. Tính giá trị căn bậc 3 của x: y = x^(1/3)
        public static double CanBacBa(double x)
        {
            // Dùng Math.Cbrt(x) hoặc xử lý dấu âm với Math.Pow
            if (x < 0)
                return -Math.Pow(-x, 1.0 / 3.0);
            return Math.Pow(x, 1.0 / 3.0);
        }

        // 2. Tính tổ hợp C(n, k) = n! / (k! * (n - k)!)
        public static long ToHop(int n, int k)
        {
            if (k < 0 || k > n)
            {
                Console.WriteLine("Điều kiện không hợp lệ (cần 0 <= k <= n).");
                return 0;
            }
            return GiaiThua(n) / (GiaiThua(k) * GiaiThua(n - k));
        }

        // 3. Tính chỉnh hợp A(n, k) = n! / (n - k)!
        public static long ChinhHop(int n, int k)
        {
            if (k < 0 || k > n)
            {
                Console.WriteLine("Điều kiện không hợp lệ (cần 0 <= k <= n).");
                return 0;
            }
            return GiaiThua(n) / GiaiThua(n - k);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            // Gọi trực tiếp thông qua tên lớp Units mà không cần tạo đối tượng (new)
            Console.Write("Nhập số thực x để tính căn bậc 3: ");
            double x = double.Parse(Console.ReadLine());
            Console.WriteLine($"Căn bậc 3 của {x} là: {Units.CanBacBa(x):F4}");

            Console.Write("\nNhập n: ");
            int n = int.Parse(Console.ReadLine());
            Console.Write("Nhập k: ");
            int k = int.Parse(Console.ReadLine());

            Console.WriteLine($"Tổ hợp C({n}, {k}) = {Units.ToHop(n, k)}");
            Console.WriteLine($"Chỉnh hợp A({n}, {k}) = {Units.ChinhHop(n, k)}");

            Console.ReadKey();
        }
    }
}
