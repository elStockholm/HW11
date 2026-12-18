using System;

namespace HW11
{
    internal class Program
    {
        // Упражнение 13.2 Добавить индексатор в класс банковский счет для получения доступа к любому объекту
        // BankTransaction.
        static void Main()
        {
            Console.WriteLine("Упражнение 13.2. Индексатор банковского счёта.");

            BankAccount account = new BankAccount(500m, AccountType.Debit);
            account.Deposit(100m);
            account.AntiDeposit(40m);

            BankTransaction first = account[0];
            BankTransaction second = account[1];
            Console.WriteLine($"Первая операция: {first.Amount}");
            Console.WriteLine($"Вторая операция: {second.Amount}");

            try
            {
                Console.WriteLine(account[2].Amount);
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine("Операции с индексом 2 нет.");
            }
        }
    }
}
