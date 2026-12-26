using System;
using System.Threading;

namespace BaiTapTime
{
    class Time
    {
        // Dữ liệu thành phần: giờ, phút, giây
        private int hour;
        private int minute;
        private int second;

        // 1. Phương thức khởi tạo không tham số
        public Time()
        {
            hour = 0;
            minute = 0;
            second = 0;
        }

        // 1. Phương thức khởi tạo ba tham số
        public Time(int h, int m, int s)
        {
            hour = h;
            minute = m;
            second = s;
            normalize(); // Chuẩn hóa ngay khi khởi tạo
        }

        // 2. Thuộc tính (Properties) thiết lập và truy xuất giờ, phút, giây
        public int Hour
        {
            get { return hour; }
            set { hour = value; normalize(); }
        }

        public int Minute
        {
            get { return minute; }
            set { minute = value; normalize(); }
        }

        public int Second
        {
            get { return second; }
            set { second = value; normalize(); }
        }

        // 3. Phương thức normalize() chuẩn hóa thời gian (0 <= giờ < 24, 0 <= phút < 60, 0 <= giây < 60)
        public void normalize()
        {
            // Xử lý giây (bao gồm cả trường hợp số âm hoặc >= 60)
            if (second >= 60 || second < 0)
            {
                int extraMinutes = second / 60;
                second %= 60;
                if (second < 0)
                {
                    second += 60;
                    extraMinutes--;
                }
                minute += extraMinutes;
            }

            // Xử lý phút
            if (minute >= 60 || minute < 0)
            {
                int extraHours = minute / 60;
                minute %= 60;
                if (minute < 0)
                {
                    minute += 60;
                    extraHours--;
                }
                hour += extraHours;
            }

            // Xử lý giờ (chu kỳ 24h)
            hour %= 24;
            if (hour < 0)
            {
                hour += 24;
            }
        }

        // 4. Phương thức advance(int h, int m, int s) để tăng thời gian hiện hành
        public void advance(int h, int m, int s)
        {
            hour += h;
            minute += m;
            second += s;
            normalize(); // Chuẩn hóa lại sau khi cộng thêm
        }

        // 5. Phương thức reset(int h, int m, int s) để chỉnh lại thời gian hiện hành
        public void reset(int h, int m, int s)
        {
            hour = h;
            minute = m;
            second = s;
            normalize(); // Chuẩn hóa lại sau khi đặt mới
        }

        // 6. Phương thức print() để hiển thị dữ liệu (định dạng HH:mm:ss)
        public void print()
        {
            Console.WriteLine($"{hour:D2}:{minute:D2}:{second:D2}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.CursorVisible = false; // Ẩn con trỏ chuột trên console cho đẹp

            // Lấy giờ hiện tại của hệ thống
            DateTime now = DateTime.Now;
            Time systemTime = new Time(now.Hour, now.Minute, now.Second);

            Console.WriteLine("Nhấn Ctrl + C để dừng chương trình.\n");

            // Hiển thị giờ hệ thống chạy theo thời gian thực
            while (true)
            {
                Console.SetCursorPosition(0, 2); // Ghi đè tại cùng một dòng
                Console.Write("Thời gian hệ thống hiện tại: ");
                systemTime.print();

                Thread.Sleep(1000);         // Chờ 1 giây (1000ms)
                systemTime.advance(0, 0, 1); // Tăng thêm 1 giây bằng phương thức của lớp Time
            }
        }
    }
}