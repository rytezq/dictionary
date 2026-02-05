using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int, string> ocenochki = new Dictionary<int, string>
            {
                [5] = "Отлично",
                [4] = "Хорошо",
                [3] = "Удовлетворительно",
                [2] = "Неудовлетворительно"
            };

            Console.WriteLine("Введите оценки в числовом формате через пробел:");
            string input = Console.ReadLine();

            string[] ocenStrings = input.Split(' ');
            List<int> ocens = new List<int>();

            Console.WriteLine("Результаты перевода:");

            foreach (string ocenStr in ocenStrings)
            {
                if (int.TryParse(ocenStr, out int ocennum))
                {
                    ocens.Add(ocennum);

                    if (ocenochki.ContainsKey(ocennum))
                    {
                        Console.WriteLine($"{ocennum} -> {ocenochki[ocennum]}");
                    }
                    else
                    {
                        Console.WriteLine($"{ocennum} -> нет такой оценки");
                    }
                }
                else
                {
                    Console.WriteLine($"{ocenStr} -> не является числом");
                }
            }

            Console.WriteLine("Хотите добавить новую оценку? (да/нет):");
            string otvet = Console.ReadLine().Trim().ToLower();

            if (otvet == "да")
            {
                Console.WriteLine("Введите новую числовую оценку:");
                if (int.TryParse(Console.ReadLine(), out int newocen))
                {
                    if (!ocenochki.ContainsKey(newocen))
                    {
                        Console.WriteLine("Введите текстовое описание:");
                        string slova = Console.ReadLine().Trim();
                        ocenochki[newocen] = slova;
                        Console.WriteLine($"Оценка {newocen} -  {slova}  добавлена в словарь");
                    }
                    else
                    {
                        Console.WriteLine("Такая оценка уже существует в словаре");
                    }
                }
                else
                {
                    Console.WriteLine("Ошибка ввода числа");
                }
            }
            else
            {
                Console.WriteLine("Редактирование словаря завершено");
            }

            Console.WriteLine("Текущий словарь оценок:");
            foreach (var item in ocenochki.OrderBy(x => x.Key))
            {
                Console.WriteLine($"{item.Key} - {item.Value}");
            }

            Console.WriteLine("Статистика по введенным оценкам:");

            int VERYGOOG = ocens.Count(g => g == 5);
            int good = ocens.Count(g => g == 4);
            int troika = ocens.Count(g => g == 3);
            int lox = ocens.Count(g => g == 2);
            int other = ocens.Count(g => g < 2 || g > 5);

            Console.WriteLine($"Отлично (5): {VERYGOOG}");
            Console.WriteLine($"Хорошо (4): {good}");
            Console.WriteLine($"Удовлетворительно (3): {troika}");
            Console.WriteLine($"Неудовлетворительно (2): {lox}");
            Console.WriteLine($"Другие оценки: {other}");


            var standard = ocens.Where(g => g >= 2 && g <= 5).ToList();
            if (standard.Any())
            {
                double average = standard.Average();
                Console.WriteLine($"Средний балл: {average:F2}");
            }
            else
            {
                Console.WriteLine("Нет стандартных оценок для вычисления среднего балла");
            }

            Console.WriteLine("Введите текстовую оценку для обратного перевода:");
            string textocen = Console.ReadLine().Trim();
            int key = 0;
            bool l = false;
            foreach (var t in ocenochki)
            {
                if (t.Value.ToLower() == textocen)
                {
                    key = t.Key;
                    l = true;
                    break;
                }
            }
            if (l)
            {
                Console.WriteLine($"Числовая оценка: {key}");
            }
            else
            {
                Console.WriteLine($"Оценнка не найдена или неверный ввод");
            }
        }
    }
}
