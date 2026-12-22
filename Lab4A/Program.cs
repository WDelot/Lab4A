using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab4_Generics
{
    // Виконав: Дубров Денис, студент групи ІПЗ-41/1
    // Варіант: 7
    // Завдання: Передбачити використання generic-класу та generic-методів (не менше трьох)
    // в програмному коді, розробленому в лабораторній роботі №3.

    public class ExhibitionDay<T>
    {
        public int Visitors { get; set; }
        public T Comment { get; set; }

        public ExhibitionDay(int visitors, T comment)
        {
            Visitors = visitors;
            Comment = comment;
        }

        public void ShowData()
        {
            Console.WriteLine($"Відвідувачів: {Visitors,4} | Коментар ({typeof(T).Name}): {Comment}");
        }
    }

    public class Exhibition
    {
        public string Name { get; set; }
        public string ArtistLastName { get; set; }
        private readonly List<object> _days = new List<object>();

        public Exhibition(string name, string artistLastName)
        {
            Name = name;
            ArtistLastName = artistLastName;
        }

        // Generic метод 1: додавання дня до колекції
        public void AddItem<U>(U item) where U : class
        {
            _days.Add(item);
        }

        // Generic метод 2: отримання елемента за індексом з приведенням типу
        public U GetItem<U>(int index) where U : class
        {
            return (U)_days[index];
        }

        // Generic метод 3: виведення всіх елементів певного generic-типу
        public List<ExhibitionDay<T>> GetDaysByCommentType<T>()
        {
            return _days.OfType<ExhibitionDay<T>>().ToList();
        }

        // Generic метод 4: логування довільної інформації
        public void LogInfo<T>(T info)
        {
            Console.WriteLine($"[LOG {DateTime.Now:HH:mm:ss}] {info}");
        }

        public void ShowAllData()
        {
            Console.WriteLine($"Виставка: «{Name}» | Художник: {ArtistLastName}");
            Console.WriteLine(new string('-', 65));
            foreach (var obj in _days)
            {
                if (obj is ExhibitionDay<string> ds) ds.ShowData();
                else if (obj is ExhibitionDay<int> di) di.ShowData();
                else Console.WriteLine(obj);
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Лабораторна робота №4 (Варіант 7) — Дубров Денис, група ІПЗ-41/1");
            Console.WriteLine("Generic-клас ExhibitionDay<T> та generic-методи\n");

            Exhibition exhibition = new Exhibition("Барви Карпат", "Коваленко");

            exhibition.AddItem(new ExhibitionDay<string>(120, "Урочисте відкриття"));
            exhibition.AddItem(new ExhibitionDay<string>(85, "Дощовий день, спокійно"));
            exhibition.AddItem(new ExhibitionDay<int>(210, 5)); // оцінка дня числом
            exhibition.AddItem(new ExhibitionDay<int>(64, 4));

            exhibition.ShowAllData();
            Console.WriteLine();

            var first = exhibition.GetItem<ExhibitionDay<string>>(0);
            exhibition.LogInfo($"Перший запис отримано через GetItem<T>: {first.Visitors} відвідувачів");

            var stringDays = exhibition.GetDaysByCommentType<string>();
            exhibition.LogInfo($"Кількість днів із текстовим коментарем: {stringDays.Count}");

            var intDays = exhibition.GetDaysByCommentType<int>();
            exhibition.LogInfo($"Кількість днів із числовим кодом/оцінкою: {intDays.Count}");
        }
    }
}
