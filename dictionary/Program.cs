using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dictionary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, int> Ocenki = new Dictionary<string, int>();
            Ocenki.Add("Bob", 4);
            Ocenki.Add("Steven", 5);
            Ocenki.Add("Egor Kreed", 2);
            Console.WriteLine($"Оценка Егора Крида: {Ocenki["Egor Kreed"]}");

            //Проверяем, есть ли студент
            if (Ocenki.ContainsKey("Bob"))
            {
                Console.WriteLine("Боб есть в списке");
            }

            //Меняем оценку
            Ocenki["Egor Kreed"] = 5;
            Console.WriteLine($"Новая оценка Егора Крида: {Ocenki["Egor Kreed"]}");

            //Удаляем студента
            Ocenki.Remove("Bob");

            // 7. Смотрим всех студентов
            Console.WriteLine("Все студенты:");
            foreach (var stud in Ocenki)
            {
                Console.WriteLine($"{stud.Key}: {stud.Value}");
            }
        }
    }
}
