using System;

namespace HW11
{
    internal class Program
    {
        // Домашнее задание 14.1 Создать пользовательский атрибут для класса из домашнего задания 13.1. Атрибут
        // позволяет хранить в метаданных класса имя разработчика и название организации. Протестировать.
        static void Main()
        {
            Console.WriteLine("Домашнее задание 14.1. Атрибут разработчика здания.");

            Zdanie building = new Zdanie(18, 6, 24, 3);
            Console.WriteLine($"Здание №{building.Num}");

            DeveloperOrganizationAttribute info = (DeveloperOrganizationAttribute)
                Attribute.GetCustomAttribute(typeof(Zdanie), typeof(DeveloperOrganizationAttribute));
            Console.WriteLine($"Разработчик: {info.Name}");
            if (!string.IsNullOrEmpty(info.Organization))
            {
                Console.WriteLine($"Организация: {info.Organization}");
            }
        }
    }
}
