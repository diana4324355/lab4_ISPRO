using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("Добро пожаловать в программу!");
        Console.WriteLine("ФИО: Богданов Иван Антонович");
        Console.WriteLine("Группа: ИСП-233");
        Console.WriteLine($"Текущая дата и время: {DateTime.Now}");
         bool exit = false;
        
        while (!exit)
        {
            Console.WriteLine("\nМеню:");
            Console.WriteLine("1 — Показать ФИО");
            Console.WriteLine("2 — Показать группу");
            Console.WriteLine("3 — Показать дату");
            Console.WriteLine("4 — Выход");
            Console.Write("Выберите опцию: ");
          string choice = Console.ReadLine();
            
            switch (choice)
            {
                case "1":
                    Console.WriteLine("ФИО: Богданов Иван Антонович");
                    break;
                case "2":
                    Console.WriteLine("Группа: ИСРПО-123");
                    break;
                case "3":
                    Console.WriteLine($"Текущая дата и время: {DateTime.Now}");
                    break;
                case "4":
                    Console.WriteLine("Выход из программы...");
                    exit = true;
                    break;
                default:
                    Console.WriteLine("Неверный выбор. Попробуйте снова.");
                    break;
            }
        }
    }
}
  
