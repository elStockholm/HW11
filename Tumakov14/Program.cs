using System;

namespace HW11
{
    internal class Program
    {
        // Упражнение 14.2 Создать пользовательский атрибут DeveloperInfoAttribute. Этот атрибут позволяет
        // хранить в метаданных класса имя разработчика и, дополнительно, дату разработки класса. Атрибут
        // должен позволять многократное использование. Использовать этот атрибут для записи имени разработчика
        // класса рациональные числа (упражнение 12.2).
        static void Main()
        {
            Console.WriteLine("Упражнение 14.2. Атрибут разработчика рациональных чисел.");

            RationalNumber number = new RationalNumber(3, 4);
            Console.WriteLine($"Рациональное число: {number}");

            object[] attributes = typeof(RationalNumber)
                .GetCustomAttributes(typeof(DeveloperInfoAttribute), false);

            foreach (DeveloperInfoAttribute info in attributes)
            {
                Console.WriteLine($"Разработчик: {info.Name}");
                if (!string.IsNullOrEmpty(info.DevelopmentDate))
                {
                    Console.WriteLine($"Дата разработки: {info.DevelopmentDate}");
                }
            }
        }
    }
}
