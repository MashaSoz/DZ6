using System;
using BancTypesEnum;
using TUMAKOV.CLASS_7_1;
using TUMAKOV.CLASS_7_2;
using TUMAKOV.CLASS_7_3;
namespace TUMAKOV
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //7.1
            Console.WriteLine("Упр 7.1\n");
            BankAccount1 account = new BankAccount1();
            account.SetAccNum("ACC00000001");
            account.SetBalance(15000.75m);
            account.SetAccType(BancTypeEn.Текущий);
            account.PrintAccInfo();
            //7.2
            Console.WriteLine("\nУпр 7.2\n");
            BankAccount2 account1 = new BankAccount2();
            BankAccount2 account2 = new BankAccount2();
            account1.SetBalance2(15000.75m);
            account1.SetAccType2(BancTypeEn.Текущий);
            account2.SetBalance2(50000.00m);
            account2.SetAccType2(BancTypeEn.Сберегательный);
            account1.PrintAccInfo2();
            Console.WriteLine();
            account2.PrintAccInfo2();
            //7.3
            Console.WriteLine("\nУпр 7.3\n");
            BankAccount3 account3 = new BankAccount3();
            account3.SetBalance3(15000.75m);
            account3.SetAccType3(BancTypeEn.Текущий);
            account3.DemoOp3();
        }
    }
}
