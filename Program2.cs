namespace Lab23_Task2
{
    class Program2
    {
        static void Main()
        {
            List<string> students = new List<string>();
            while (true)
            {
                Console.WriteLine("Дейко Влад");
                Console.WriteLine("\nМеню:");
                Console.WriteLine("1 - Додати студента");
                Console.WriteLine("2 - Вилучити студента");
                Console.WriteLine("3 - Відсортувати список");
                Console.WriteLine("4 - Вивести список");
                Console.WriteLine("5 - Пошук прізвища");
                Console.WriteLine("0 - Вихід");

                Console.Write("Виберіть пункт: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Введіть прізвище: ");
                        students.Add(Console.ReadLine());
                        break;

                    case "2":
                        Console.Write("Введіть прізвище для видалення: ");
                        students.Remove(Console.ReadLine());
                        break;

                    case "3":
                        students.Sort();
                        Console.WriteLine("Список відсортовано.");
                        break;

                    case "4":
                        Console.WriteLine("Список студентів:");
                        foreach (var s in students)
                            Console.WriteLine(s);
                        break;

                    case "5":
                        Console.Write("Введіть прізвище для пошуку: ");
                        string find = Console.ReadLine();
                        int index = students.IndexOf(find);
                        if (index != -1)
                            Console.WriteLine($"Студент '{find}' у списку під номером {index + 1}");
                        else
                            Console.WriteLine("Прізвище не знайдено.");
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Невірний вибір!");
                        break;
                }
            }
        }
    }
}
