using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyDoiBongUML
{
    class Person
    {
        protected string name;
        protected int age;
        protected string nationality;

        public string Name
        {
            get => name;
            set => name = value ?? "";
        }

        public int Age
        {
            get => age;
            set => age = value;
        }

        public string Nationality
        {
            get => nationality;
            set => nationality = value ?? "";
        }

        public Person()
        {
            name = "";
            age = 0;
            nationality = "";
        }

        public Person(string name, int age, string nationality)
        {
            this.name = name;
            this.age = age;
            this.nationality = nationality;
        }

        public virtual void display()
        {
            Console.WriteLine($"Họ tên: {name} | Tuổi: {age} | Quốc tịch: {nationality}");
        }
    }

    class Player : Person
    {
        private int number;
        private string position;
        private Team? team;

        public int Number
        {
            get => number;
            set => number = value;
        }

        public string Position
        {
            get => position;
            set => position = value ?? "";
        }

        public Team? Team
        {
            get => team;
            set => team = value;
        }

        public Player() : base()
        {
            position = "";
        }

        public Player(string name, int age, string nationality, int number, string position, Team? team = null)
            : base(name, age, nationality)
        {
            this.number = number;
            this.position = position;
            this.team = team;
        }

        public override void display()
        {
            string tenDoi = team != null ? team.Name : "Chưa có đội";
            Console.WriteLine(
                $"  [Cầu thủ] #{number} {name} | Tuổi: {age} | Quốc tịch: {nationality} | Vị trí: {position} | Đội: {tenDoi}"
            );
        }
    }

    class Coach : Person
    {
        private int year;

        public int Year
        {
            get => year;
            set => year = value;
        }

        public Coach() : base()
        {
            year = 0;
        }

        public Coach(string name, int age, string nationality, int year)
            : base(name, age, nationality)
        {
            this.year = year;
        }

        public override void display()
        {
            Console.WriteLine(
                $"[HLV] {name} | Tuổi: {age} | Quốc tịch: {nationality} | Kinh nghiệm: {year} năm"
            );
        }
    }

    class Team
    {
        private string name;
        private List<Player> listOfPlayer;
        private Coach? coach;

        public string Name
        {
            get => name;
            set => name = value ?? "";
        }

        public List<Player> ListOfPlayer
        {
            get => listOfPlayer;
            set => listOfPlayer = value ?? new List<Player>();
        }

        public Coach? Coach
        {
            get => coach;
            set => coach = value;
        }

        public Team()
        {
            name = "";
            listOfPlayer = new List<Player>();
        }

        public Team(string name, Coach? coach = null)
        {
            this.name = name;
            this.coach = coach;
            listOfPlayer = new List<Player>();
        }

        public void AddPlayer(Player player)
        {
            if (player == null) return;
            if (!listOfPlayer.Contains(player))
            {
                listOfPlayer.Add(player);
            }
            player.Team = this;
        }

        public void display()
        {
            Console.WriteLine($"\n=== ĐỘI BÓNG: {name} ===");
            if (coach != null)
            {
                Console.Write("Huấn luyện viên: ");
                coach.display();
            }
            else
            {
                Console.WriteLine("Huấn luyện viên: Chưa có");
            }

            Console.WriteLine($"Danh sách cầu thủ ({listOfPlayer.Count}):");
            if (listOfPlayer.Count == 0)
            {
                Console.WriteLine("  (Trống)");
                return;
            }

            foreach (var p in listOfPlayer)
            {
                p.display();
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Coach hlv = new Coach("Park Hang-seo", 67, "Hàn Quốc", 20);
            Team vietNam = new Team("Đội tuyển Việt Nam", hlv);

            Player p1 = new Player("Nguyễn Quang Hải", 29, "Việt Nam", 19, "Tiền vệ");
            Player p2 = new Player("Đặng Văn Lâm", 33, "Việt Nam", 1, "Thủ môn");
            Player p3 = new Player("Nguyễn Tiến Linh", 29, "Việt Nam", 22, "Tiền đạo");

            vietNam.AddPlayer(p1);
            vietNam.AddPlayer(p2);
            vietNam.AddPlayer(p3);

            vietNam.display();
        }
    }
}