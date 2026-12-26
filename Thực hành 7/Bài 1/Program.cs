using System;
using System.Collections.Generic;

namespace Bài_1
{
    public abstract class Shape
    {
        protected double x;
        protected double y;
        protected string color;

        public double X
        {
            get { return x; }
            set { x = value; }
        }

        public double Y
        {
            get { return y; }
            set { y = value; }
        }

        public string Color
        {
            get { return color; }
            set { color = value; }
        }

        public Shape(double x = 0, double y = 0, string color = "Black")
        {
            this.x = x;
            this.y = y;
            this.color = color;
        }

        public abstract double calPerimeter();
        public abstract double calArea();

        public virtual void changeColor(string newColor)
        {
            color = newColor;
        }

        public virtual void move(double dx, double dy)
        {
            x += dx;
            y += dy;
        }

        public abstract void scale(double factor);

        public virtual void draw()
        {
            Console.WriteLine($"Hinh [{GetType().Name}] | Tam: ({x}, {y}) | Mau: {color} | Chu vi: {calPerimeter():F2} | Dien tich: {calArea():F2}");
        }
    }

    public class Circle : Shape
    {
        private double radius;

        public double Radius
        {
            get { return radius; }
            set { radius = value > 0 ? value : 0; }
        }

        public Circle(double x, double y, string color, double radius)
            : base(x, y, color)
        {
            Radius = radius;
        }

        public override double calPerimeter()
        {
            return 2 * Math.PI * radius;
        }

        public override double calArea()
        {
            return Math.PI * radius * radius;
        }

        public override void scale(double factor)
        {
            if (factor > 0)
            {
                radius *= factor;
            }
        }

        public override void draw()
        {
            Console.WriteLine($"Hinh tron | Tam: ({x}, {y}) | Ban kinh: {radius:F2} | Mau: {color} | Chu vi: {calPerimeter():F2} | Dien tich: {calArea():F2}");
        }
    }

    public class Rectangle : Shape
    {
        private double length;
        private double width;

        public double Length
        {
            get { return length; }
            set { length = value > 0 ? value : 0; }
        }

        public double Width
        {
            get { return width; }
            set { width = value > 0 ? value : 0; }
        }

        public Rectangle(double x, double y, string color, double length, double width)
            : base(x, y, color)
        {
            Length = length;
            Width = width;
        }

        public override double calPerimeter()
        {
            return 2 * (length + width);
        }

        public override double calArea()
        {
            return length * width;
        }

        public override void scale(double factor)
        {
            if (factor > 0)
            {
                length *= factor;
                width *= factor;
            }
        }

        public override void draw()
        {
            Console.WriteLine($"Hinh chu nhat | Tam: ({x}, {y}) | Dai: {length:F2}, Rong: {width:F2} | Mau: {color} | Chu vi: {calPerimeter():F2} | Dien tich: {calArea():F2}");
        }
    }

    public class Group
    {
        private List<Shape> listOfShape;

        public int numOfShape
        {
            get { return listOfShape.Count; }
        }

        public List<Shape> ListOfShape
        {
            get { return listOfShape; }
        }

        public Group()
        {
            listOfShape = new List<Shape>();
        }

        public void addShape(Shape s)
        {
            if (s != null)
            {
                listOfShape.Add(s);
            }
        }

        public void deleteShape(Shape s)
        {
            listOfShape.Remove(s);
        }

        public void draw()
        {
            Console.WriteLine($"Group (So luong hinh: {numOfShape})");
            foreach (Shape s in listOfShape)
            {
                s.draw();
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Group group = new Group();

            Circle c1 = new Circle(0, 0, "Red", 5);
            Rectangle r1 = new Rectangle(2, 3, "Blue", 4, 6);

            group.addShape(c1);
            group.addShape(r1);
            group.draw();

            Console.WriteLine("\nSau khi di chuyen, doi mau va phong to");
            c1.move(1.5, -2);
            c1.changeColor("Green");
            c1.scale(2);

            r1.move(-1, 4);
            r1.changeColor("Yellow");
            r1.scale(0.5);

            group.draw();

            Console.WriteLine("\nSau khi xoa hinh tron");
            group.deleteShape(c1);
            group.draw();

            Console.ReadKey();
        }
    }
}