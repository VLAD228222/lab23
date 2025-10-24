using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lab23_Task1
{
    class Program1
    {
        static void Main()
        {
            Console.WriteLine("Дейко Влад");
            List<int> numbers = new List<int> { 5, 12, 8, 20, 3 };

            Console.WriteLine("Початковий список:");
            foreach (int n in numbers)
                Console.Write(n + " ");

            Console.WriteLine($"\nМаксимум: {numbers.Max()}");
            Console.WriteLine($"Середнє: {numbers.Average():F2}");
            Console.WriteLine($"Сума: {numbers.Sum()}");

            numbers.Sort();
            Console.WriteLine("\nВідсортований список:");
            Console.WriteLine(string.Join(" ", numbers));

            numbers.Reverse();
            Console.WriteLine("\nЗворотній порядок:");
            Console.WriteLine(string.Join(" ", numbers));

            File.WriteAllLines("listnum.txt", numbers.Select(x => x.ToString()));
            Console.WriteLine("\nДані записано у listnum.txt");

            List<int> newList = File.ReadAllLines("listnum.txt").Select(int.Parse).Select(x => x + 10).ToList();
            Console.WriteLine("\nНовий список (+10 до кожного):");
            Console.WriteLine(string.Join(" ", newList));

            Console.Write("\nВведіть число: ");
            int val = int.Parse(Console.ReadLine());
            var greater = numbers.Where(x => x > val).ToList();
            Console.WriteLine($"Елементи, більші за {val}: {string.Join(" ", greater)}");

            Console.ReadKey();
        }
    }
}
