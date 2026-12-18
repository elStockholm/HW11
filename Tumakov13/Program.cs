using System;

namespace HW11
{
    internal class Program
    {
        // Домашнее задание 13.1 В классе здания из домашнего задания 7.1 все методы для заполнения и получения
        // значений полей заменить на свойства. Написать тестовый пример.
        static void Main()
        {
            Console.WriteLine("Домашнее задание 13.1. Свойства здания.");

            Zdanie building = new Zdanie(15, 5, 20, 2);
            building.Hight = 18;
            building.Floors = 6;
            building.Kv = 24;
            building.Padik = 3;

            building.DisplayInfo();
            building.GetHightFloor();
            building.GetKvInPadik();
        }
    }
}
