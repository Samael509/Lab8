using System;
using MyApp.Models;

namespace MyApp
{
    // Задание 1
    public class Car
    {
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public int Mileage { get; set; }

        public void PrintInfo()
        {
            Console.WriteLine($"бренд: {Brand}, модель: {Model}, год: {Year}, расстояние: {Mileage} km");
        }
    }

    // Задание 2
    namespace Models
    {
        public class User
        {
            public string Name { get; set; }
            public string Email { get; set; }
            public bool IsActive { get; set; }
        }
    }

    // Задание 3
    public class ValueChecker
    {
        public void CheckType(object input)
        {
            if (input == null)
            {
                Console.WriteLine("null");
                return;
            }

            Type type = input.GetType();
            if (type.IsValueType)
            {
                Console.WriteLine($"значение: {type}");
            }
            else
            {
                Console.WriteLine($"ссылка: {type}");
            }
        }
    }

    // задание 4
    // класс создан в пространстве имён, из-за этого System.Console.WriteLine может интерпретироваться как обращение к классу
    // error возникает так как компилятор не понимает какой System юзать
    // фикс простой: global::

    // Задание 5
    public struct Point
    {
        public int X { get; set; }
        public int Y { get; set; }
        public Point(int x, int y)
        {
            X = x;
            Y = y;
        }
    }

    public struct Rectangle
    {
        public int Width { get; set; }
        public int Height { get; set; }
        public Point Position { get; set; }

        public Rectangle(int width, int height, Point position)
        {
            Width = width;
            Height = height;
            Position = position;
        }

        public int CalculateArea()
        {
            return Width * Height;
        }

        public int CalculatePerimeter()
        {
            return 2 * (Width + Height);
        }

        public bool ContainsPoint(Point point)
        {
            int left = Position.X;
            int right = Position.X + Width;
            int top = Position.Y;
            int bottom = Position.Y + Height;

            return (point.X >= left && point.X <= right && point.Y >= top && point.Y <= bottom);
        }
    }

    class Program
    {
        static void Main()
        {
            Car car1 = new Car { Brand = "toyota", Model = "camry", Year = 2020, Mileage = 15000 };
            Car car2 = new Car { Brand = "honda", Model = "civic", Year = 2018, Mileage = 30000 };
            car1.PrintInfo();
            car2.PrintInfo();

            Console.WriteLine();

            User user = new User { Name = "ivan", Email = "ivan@example.com", IsActive = true };
            Console.WriteLine($"user: {user.Name}, email: {user.Email}, active: {user.IsActive}");

            Console.WriteLine();

            ValueChecker checker = new ValueChecker();
            int valueTypeExample = 10;
            string referenceTypeExample = "hello";

            checker.CheckType(valueTypeExample);
            checker.CheckType(referenceTypeExample);
            checker.CheckType(null);

            Console.WriteLine();


            Console.WriteLine();

            Rectangle rect = new Rectangle(10, 5, new Point(0, 0));
            Console.WriteLine($"площадь прямоугольника: {rect.CalculateArea()}");
            Console.WriteLine($"периметр прямоугольника: {rect.CalculatePerimeter()}");

            Point p1 = new Point(3, 2);
            Point p2 = new Point(11, 6);
            Point p3 = new Point(0, 0);
            Point p4 = new Point(10, 5);

            Console.WriteLine($"точка (3,2) внутри прямоугольника? {rect.ContainsPoint(p1)}");
            Console.WriteLine($"точка (11,6) внутри прямоугольника? {rect.ContainsPoint(p2)}");
            Console.WriteLine($"точка (0,0) внутри прямоугольника? {rect.ContainsPoint(p3)}");
            Console.WriteLine($"точка (10,5) внутри прямоугольника? {rect.ContainsPoint(p4)}");
        }
    }
}