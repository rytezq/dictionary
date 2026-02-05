using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace zadacha
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Моя телефонная книга:");

            Dictionary <string, string> phoneBook = new Dictionary<string, string>();
            phoneBook.Add("Иван", "+7(900)111-11-11");
            phoneBook.Add("Мария", "+7(900)222-22-22");
            phoneBook.Add("Петр", "+7(900)333-33-33");

            Console.WriteLine("Добавили 3 контакта");

            //Поиск по словарю
            Console.WriteLine("Введите имя:");
            string searchName = Console.ReadLine();

            if(phoneBook.TryGetValue(searchName, out string phone))
            {
                Console.WriteLine($"Телефон {searchName}: {phone}");
            }
            else
            {
                Console.WriteLine($"Контакт {searchName} не найден");
            }

            //Добавляем новый контакт
            Console.WriteLine("Доюавим еще два контакта");

            int addedContacts = 0;

            while (addedContacts < 2)
            {
                Console.WriteLine("Введите имя контакта");
                string name = Console.ReadLine();

                //проверяем существует ли такой ключ (в нашем случае имя)
                if (phoneBook.ContainsKey(name))
                {
                    Console.WriteLine("Такой контакт уже существует. Введите другое имя");
                }
                else
                {
                    Console.WriteLine("Введите номер телефона, пожалуста");
                    string newPhone = Console.ReadLine();

                    phoneBook.Add(name, newPhone);
                    Console.WriteLine($"Контакт {name} успешно добавлен");
                    addedContacts++;
                }
                //Удаляем контакт
                Console.WriteLine("Введите имя контакта для удаления");
                string nameDelete = Console.ReadLine();

                if (phoneBook.Remove(nameDelete))
                    Console.WriteLine($"Контакт {nameDelete} был удален");
                else
                    Console.WriteLine("Контакт не найден");

                Console.WriteLine("Все контакты");

                if (phoneBook.Count == 0)
                    Console.WriteLine("Empty");
                else
                {
                    int counter = 1;
                    foreach (var contact in phoneBook)
                    {
                        Console.WriteLine($"{counter}. {contact.Key}: {contact.Value}");
                        counter++;
                    }
                }
            }
        }
    }
}
