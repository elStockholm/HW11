using System;

namespace HW11
{
    internal class Program
    {
        //Домашнее задание 13.2 Создать класс для нескольких зданий. Поле класса – массив на 10 зданий. В
        //классе создать индексатор, возвращающий здание по его номеру.
        static void Main()
        {
            Console.WriteLine("Домашнее задание 13.2. Поиск здания по номеру.");

            Buildings buildings = new Buildings();
            Zdanie first = new Zdanie(15, 5, 20);
            Zdanie second = new Zdanie(27, 9, 72, 2);
            buildings.Add(first);
            buildings.Add(second);

            Console.WriteLine($"В списке есть здания №{first.Num} и №{second.Num}.");
            Console.Write("Введите номер здания, чтобы посмотреть информацию: ");
            int number;
            if (!int.TryParse(Console.ReadLine(), out number))
            {
                Console.WriteLine("Введите целый номер здания.");
                return;
            }

            Zdanie building = buildings[number];
            if (building == null)
            {
                Console.WriteLine("Здание с таким номером не найдено.");
                return;
            }

            building.DisplayInfo();
            building.GetHightFloor();
        }
    }
}
