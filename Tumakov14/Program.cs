using System;

namespace HW11
{
    internal class Program
    {
        //Домашнее задание 14.1 Создать пользовательский атрибут для класса из домашнего задания 13.1. Атрибут
        //позволяет хранить в метаданных класса имя разработчика и название организации. Протестировать.
        static void Main()
        {
            Console.WriteLine("Домашнее задание 14.1. Атрибут разработчика здания.");

            Zdanie first = new Zdanie(15, 5, 20);
            Zdanie second = new Zdanie(27, 9, 72, 2);

            Console.WriteLine("Первое здание:");
            first.DisplayInfo();
            Console.WriteLine();
            Console.WriteLine("Второе здание:");
            second.DisplayInfo();

            Console.WriteLine();
            Console.WriteLine("Информация о классе здания:");
            DeveloperOrganizationAttribute attribute = (DeveloperOrganizationAttribute)
                Attribute.GetCustomAttribute(typeof(Zdanie), typeof(DeveloperOrganizationAttribute));
            Console.WriteLine($"Разработчик: {attribute.Name}");
            Console.WriteLine($"Организация: {attribute.Organization}");
        }
    }
}
