using System;

namespace HW11
{
    internal class Program
    {
        // Упражнение 13.1 Из класса банковский счет удалить методы, возвращающие значения полей номер счета и
        // тип счета, заменить эти методы на свойства только для чтения. Добавить свойство для чтения и записи
        // типа string для отображения поля держатель банковского счета. Изменить класс BankTransaction,
        // созданный для хранений финансовых операций со счетом, - заменить методы доступа к данным на свойства
        // для чтения.
        static void Main()
        {
            Console.WriteLine("Упражнение 13.1. Свойства банковского счёта.");

            BankAccount account = new BankAccount(500m, AccountType.Debit);
            account.Holder = "Иван Иванов";
            Console.WriteLine($"Номер: {account.Number}, тип: {account.Type}");
            Console.WriteLine($"Держатель: {account.Holder}");

            account.Holder = "Анна Петрова";
            Console.WriteLine($"Новый держатель: {account.Holder}");
            account.Deposit(100m);
            account.DisplayTransactions();
        }
    }
}
