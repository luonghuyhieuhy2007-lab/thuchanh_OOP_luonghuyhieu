using System;

namespace Bài_2
{
    // Tạo lớp Employee
    class Employee
    {
        // Khai báo mã nhân viên
        private int id;

        // Khai báo tên nhân viên
        private string name;

        // Khai báo năm sinh không thay đổi
        private readonly int yearOfBirth;

        // Khai báo bậc lương
        private double salaryLevel;

        // Khai báo lương cơ bản dùng chung
        private static double basicSalary;

        // Biến đếm mã nhân viên
        private static int dem = 0;

        // Khởi tạo có tham số
        public Employee(string name, int yearOfBirth, double salaryLevel)
        {
            this.id = ++dem;
            this.name = name;
            this.yearOfBirth = yearOfBirth;
            this.salaryLevel = salaryLevel;
        }

        // Lấy mã nhân viên
        public int getId()
        {
            return this.id;
        }

        // Lấy tên nhân viên
        public string getName()
        {
            return this.name;
        }

        // Lấy năm sinh
        public int getYearOfBirth()
        {
            return this.yearOfBirth;
        }

        // Tính thu nhập
        public double getIncome()
        {
            return this.salaryLevel * basicSalary;
        }

        // Hiển thị thông tin nhân viên
        public void display()
        {
            Console.WriteLine("Ma nhan vien: " + getId());
            Console.WriteLine("Ho ten: " + getName());
            Console.WriteLine("Nam sinh: " + getYearOfBirth());
            Console.WriteLine("Bac luong: " + this.salaryLevel);
            Console.WriteLine("Luong co ban: " + basicSalary);
            Console.WriteLine("Thu nhap: " + getIncome());
        }

        // Thiết lập bậc lương
        public void setSalaryLevel(double salaryLevel)
        {
            this.salaryLevel = salaryLevel;
        }

        // Thiết lập lương cơ bản
        public static void setBasicSalary(double basicSalary)
        {
            Employee.basicSalary = basicSalary;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // Thiết lập lương cơ bản
            Employee.setBasicSalary(2340000);

            // Tạo nhân viên thứ nhất
            Employee nv1 = new Employee("Nguyen Van A", 2000, 3.0);

            // Tạo nhân viên thứ hai
            Employee nv2 = new Employee("Tran Van B", 2002, 2.5);

            // Hiển thị nhân viên thứ nhất
            Console.WriteLine("THONG TIN NHAN VIEN 1");
            nv1.display();

            // Hiển thị nhân viên thứ hai
            Console.WriteLine("\nTHONG TIN NHAN VIEN 2");
            nv2.display();

            // Thay đổi bậc lương nhân viên thứ nhất
            nv1.setSalaryLevel(4.0);

            Console.WriteLine("\nSAU KHI THAY DOI BAC LUONG");
            nv1.display();

            Console.ReadKey();
        }
    }
}