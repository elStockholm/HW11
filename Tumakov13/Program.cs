using System;

namespace HW11
{
    internal class Program
    {
        // Домашнее задание 13.2 Создать класс для нескольких зданий. Поле класса – массив на 10 зданий. В
        // классе создать индексатор, возвращающий здание по его номеру.
        static void Main()
        {
            Console.WriteLine("Домашнее задание 13.2. Поиск здания по номеру.");

            Buildings collection = new Buildings();
            Zdanie first = new Zdanie(15, 5, 20);
            Zdanie second = new Zdanie(27, 9, 72, 2);

            collection.Add(first);
            collection.Add(second);

            Zdanie found = collection[second.Num];
            Console.WriteLine($"Найдено здание №{found.Num}, этажей: {found.Floors}");
            Console.WriteLine($"Здание №100 отсутствует: {collection[100] == null}");
            Console.WriteLine($"Можно добавить то же здание ещё раз: {collection.Add(first)}");

            for (int i = 0; i < 8; i++)
            {
                collection.Add(new Zdanie(15, 5, 20));
            }

            Console.WriteLine($"Можно добавить одиннадцатое здание: {collection.Add(new Zdanie(15, 5, 20))}");
        }
    }
}
