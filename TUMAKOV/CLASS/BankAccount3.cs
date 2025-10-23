using BancTypesEnum;
using System;
namespace TUMAKOV.CLASS_7_3
{
    public class BankAccount3
    {
        private string accountNum3;
        private decimal balanceB3;
        private BancTypeEn accType3;
        private static int accCount3 = 0;
        private static string GenAccNum3()
        {
            accCount3++;
            return "ACC" + accCount3.ToString("D8");
        }
        public BankAccount3()
        {
            accountNum3 = GenAccNum3();
        }
        public void SetBalance3(decimal balance3)
        {
            balanceB3 = balance3;
        }
        public void SetAccType3(BancTypeEn accountType3)
        {
            accType3 = accountType3;
        }
        public string GetAccNum3()
        {
            return accountNum3;
        }
        public decimal GetBalance3()
        {
            return balanceB3;
        }
        public BancTypeEn GetAccType3()
        {
            return accType3;
        }
        public bool Withdraw3(decimal amount3)
        {
            if (amount3 > 0 && amount3 <= balanceB3)
            {
                balanceB3 -= amount3;
                return true;
            }
            return false;
        }
        public void Deposit3(decimal amount3)
        {
            if (amount3 > 0)
            {
                balanceB3 += amount3;
            }
        }
        public void PrintAcc3()
        {
            Console.WriteLine("Номер счета: " + accountNum3);
            Console.WriteLine("Баланс: " + balanceB3);
            Console.WriteLine("Тип счета: " + accType3);
        }

        public void DemoOp3()
        {
            PrintAcc3();
            Console.WriteLine();
            // Положить на счет
            Deposit3(5000.25m);
            Console.WriteLine("После пополнения на 5000.25:");
            PrintAcc3();
            Console.WriteLine();
            // Снять со счета
            bool success = Withdraw3(3000.50m);
            Console.WriteLine("Попытка снять 3000.50: " + (success ? "Успешно" : "Недостаточно средств"));
            PrintAcc3();
            Console.WriteLine();
            // Попытка снять слишком большую сумму
            bool success2 = Withdraw3(50000.00m);
            Console.WriteLine("Попытка снять 50000.00: " + (success2 ? "Успешно" : "Недостаточно средств"));
            PrintAcc3();
        }
    }
}
