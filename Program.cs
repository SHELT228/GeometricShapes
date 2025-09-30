using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeometricShapes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double r, s, l, v;
            Console.WriteLine("Введите радиус");
            r = double.Parse(Console.ReadLine());
            l = 2 * Math.PI * r;
            Console.WriteLine($"Длина окружности: {l}");
            s = Math.PI * Math.Pow(r, 2);
            Console.WriteLine($"Площадь кругу: {s}");
            v = 4.0 / 3.0 * Math.PI * Math.Pow(r, 3);
            Console.WriteLine($"Объём круга: {v}");


            double a, b;
            Console.WriteLine("Введите сторону a");
            a = double.Parse(Console.ReadLine());
            Console.WriteLine("Введите сторону b");
            b = double.Parse(Console.ReadLine());
            Console.WriteLine("Периметр прямоугольника: ", 2 * (a + b));
            Console.WriteLine("Площадь прямоугольника: ", a * b);
        }
    }
}
