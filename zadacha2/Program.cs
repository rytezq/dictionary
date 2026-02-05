using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zadacha2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Подсчет слов в тексте");

            string text = "яблоко груша яблоко апельсин груша яблоко банан яблоко";
            Console.WriteLine($"Исходный текст: {text}");

            string[] words = text.Split(' ');

            Dictionary<string, int> wordCount = new Dictionary<string, int>();

            foreach (var word in words)
            {
                if (wordCount.ContainsKey(word))
                {
                    wordCount[word]++;
                    //wordCount[word] -> возвращает значение(то есть количество данного слова)
                }
                else
                    wordCount[word] = 1; //добавляем новое слово
            }

            foreach (var word in wordCount)
            {
                Console.WriteLine($"{word.Key}: {word.Value}");
            }

            //самое частое слово
            string mostFinder = "";
            int maxCount = 0;
            foreach (var word in wordCount)
            {
                if (word.Value > maxCount)
                {
                    maxCount = word.Value;
                    mostFinder = word.Key;
                }
            }

            Console.WriteLine($"Самое частое слово: {mostFinder}. Встречается {maxCount} раз(а).");

            //альтернативный вариант решения задачи
            Dictionary<string, int> wordCount2 = new Dictionary<string, int>();
            foreach (var word in words)
            {
                if (!wordCount2.ContainsKey(word))
                {
                    wordCount2[word] = 0;
                }
                wordCount2[word]++;
            }
            foreach (var word in wordCount2)
            {
                Console.WriteLine($"{word.Key}: {word.Value}");
            }
        }
    }
}
