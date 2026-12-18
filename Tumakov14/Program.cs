using System;

namespace HW11
{
    internal class Program
    {
        //Упражнение 14.1 Использование предопределенного условного атрибута для условного выполнения кода
        //(указывает компиляторам, что при отсутствии символа условной компиляции, вызов метода или атрибут
        //следует игнорировать). В классе банковский счет добавить метод DumpToScreen, который отображает
        //детали банковского счета. Для выполнения этого метода использовать условный атрибут, зависящий от
        //символа условной компиляции DEBUG_ACCOUNT. Протестировать метод DumpToScreen.
        //Свойство MSBuild DebugAccount=false отключает символ DEBUG_ACCOUNT.
        static void Main()
        {
            Console.WriteLine("Упражнение 14.1. Условный вывод банковского счёта.");

            BankAccount myAccount = new BankAccount(500m, AccountType.Credit);
            myAccount.Holder = "Иван Иванов";

            Console.WriteLine("Счёт до пополнения:");
            myAccount.DumpToScreen();

            myAccount.Deposit(100m);

            Console.WriteLine("Счёт после пополнения:");
            myAccount.DumpToScreen();
        }
    }
}
