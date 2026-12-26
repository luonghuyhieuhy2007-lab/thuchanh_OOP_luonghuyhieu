using System;

namespace Bài_3
{
    // Tạo lớp Stack
    class Stack
    {
        // Khai báo phần tử đỉnh Stack
        private int top;

        // Khai báo mảng chứa các phần tử
        private int[] s;

        // Khai báo số phần tử tối đa
        private int n;

        // Khởi tạo mặc định Stack có 20 phần tử
        public Stack()
        {
            this.n = 20;
            this.s = new int[this.n];
            this.top = -1;
        }

        // Khởi tạo Stack có n phần tử
        public Stack(int n)
        {
            if (n <= 0)
            {
                throw new ArgumentException("Kich thuoc Stack phai lon hon 0!");
            }

            this.n = n;
            this.s = new int[this.n];
            this.top = -1;
        }

        // Phương thức kiểm tra Stack rỗng
        public bool empty()
        {
            return this.top == -1;
        }

        // Phương thức kiểm tra Stack đầy
        public bool full()
        {
            return this.top == this.n - 1;
        }

        // Phương thức thêm phần tử vào Stack
        public void push(int x)
        {
            if (full())
            {
                throw new InvalidOperationException("Stack day! Khong the them!");
            }

            this.top++;
            this.s[this.top] = x;
        }

        // Phương thức lấy và xóa phần tử khỏi Stack
        public int pop()
        {
            if (empty())
            {
                throw new InvalidOperationException("Stack rong! Khong the lay!");
            }

            int value = this.s[this.top];
            this.top--;

            return value;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // Tạo Stack có tối đa 5 phần tử
            Stack st = new Stack(5);

            // Thêm phần tử vào Stack
            st.push(10);
            st.push(20);
            st.push(30);
            st.push(40);

            // Lấy phần tử khỏi Stack
            Console.WriteLine("Phan tu lay ra: " + st.pop());
            Console.WriteLine("Phan tu lay ra: " + st.pop());

            // Kiểm tra Stack rỗng
            if (st.empty())
            {
                Console.WriteLine("Stack rong!");
            }
            else
            {
                Console.WriteLine("Stack khong rong!");
            }

            // Kiểm tra Stack đầy
            if (st.full())
            {
                Console.WriteLine("Stack day!");
            }
            else
            {
                Console.WriteLine("Stack chua day!");
            }

            Console.ReadKey();
        }
    }
}