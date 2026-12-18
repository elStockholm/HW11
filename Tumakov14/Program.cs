using System;

namespace HW11
{
    internal class Program
    {
        //Упражнение 14.2 Создать пользовательский атрибут DeveloperInfoAttribute. Этот атрибут позволяет
        //хранить в метаданных класса имя разработчика и, дополнительно, дату разработки класса. Атрибут
        //должен позволять многократное использование. Использовать этот атрибут для записи имени разработчика
        //класса рациональные числа (упражнение 12.2).
        static void Main()
        {
            Console.WriteLine("Упражнение 14.2. Атрибут разработчика рациональных чисел.");

            RationalNumber first = new RationalNumber(1, 2);
            RationalNumber second = new RationalNumber(1, 4);
            Console.WriteLine($"{first} + {second} = {first + second}");

            Console.WriteLine("Информация о классе рациональных чисел:");
            object[] attributes = typeof(RationalNumber)
                .GetCustomAttributes(typeof(DeveloperInfoAttribute), false);

            foreach (DeveloperInfoAttribute attribute in attributes)
            {
                Console.WriteLine($"Разработчик: {attribute.Name}");
                if (!string.IsNullOrEmpty(attribute.DevelopmentDate))
                {
                    Console.WriteLine($"Дата разработки: {attribute.DevelopmentDate}");
                }
            }
        }
    }
}
