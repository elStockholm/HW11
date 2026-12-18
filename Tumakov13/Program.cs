using System;

namespace HW11
{
    internal class Program
    {
        //Домашнее задание 13.1 В классе здания из домашнего задания 7.1 все методы для заполнения и получения
        //значений полей заменить на свойства. Написать тестовый пример.
        static void Main()
        {
            Console.WriteLine("Домашнее задание 13.1. Свойства здания.");

            Zdanie building = new Zdanie(15, 5, 20, 2);
            building.DisplayInfo();

            Console.Write("Введите новую высоту здания в метрах (Enter — оставить прежнюю): ");
            string answer = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(answer))
            {
                int hight;
                if (!int.TryParse(answer, out hight) || hight <= 0)
                {
                    Console.WriteLine("Введите положительное целое число.");
                    return;
                }

                building.Hight = hight;
            }

            Console.WriteLine($"Высота здания после проверки: {building.Hight}");
            building.GetHightFloor();
            building.GetKvInPadik();
        }
    }
}
