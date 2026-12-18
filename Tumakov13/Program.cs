using System;

namespace HW11
{
    internal class Program
    {
        //Упражнение 13.2 Добавить индексатор в класс банковский счет для получения доступа к любому объекту
        //BankTransaction.
        static void Main()
        {
            Console.WriteLine("Упражнение 13.2. Индексатор банковского счёта.");

            BankAccount myAccount = new BankAccount(500m, AccountType.Debit);
            myAccount.Deposit(100m);
            myAccount.AntiDeposit(40m);
            myAccount.DisplayTransactions();

            Console.Write("Какую операцию показать (1 — пополнение, 2 — снятие)? ");
            int number;
            if (!int.TryParse(Console.ReadLine(), out number) || number < 1)
            {
                Console.WriteLine("Введите номер операции.");
                return;
            }

            try
            {
                // В меню нумерация с 1, а в индексаторе с 0.
                BankTransaction transaction = myAccount[number - 1];
                Console.WriteLine($"Дата операции: {transaction.TransactionDate}");
                Console.WriteLine($"Сумма операции: {transaction.Amount}");
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine("Операции с таким номером нет.");
            }
        }
    }
}
