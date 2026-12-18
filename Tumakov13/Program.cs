using System;

namespace HW11
{
    internal class Program
    {
        //Упражнение 13.1 Из класса банковский счет удалить методы, возвращающие значения полей номер счета и
        //тип счета, заменить эти методы на свойства только для чтения. Добавить свойство для чтения и записи
        //типа string для отображения поля держатель банковского счета. Изменить класс BankTransaction,
        //созданный для хранений финансовых операций со счетом, - заменить методы доступа к данным на свойства
        //для чтения.
        static void Main()
        {
            Console.WriteLine("Упражнение 13.1. Свойства банковского счёта.");

            BankAccount myAccount = new BankAccount(500m, AccountType.Debit);
            myAccount.Holder = "Иван Иванов";
            Console.WriteLine($"Номер счёта: {myAccount.Number}");
            Console.WriteLine($"Тип счёта: {myAccount.Type}");
            Console.WriteLine($"Держатель счёта: {myAccount.Holder}");

            Console.Write("Введите имя нового держателя (Enter — оставить прежнего): ");
            string answer = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(answer))
            {
                myAccount.Holder = answer.Trim();
            }

            Console.WriteLine($"Текущий держатель: {myAccount.Holder}");
            myAccount.Deposit(100m);
            myAccount.DisplayTransactions();
        }
    }
}
