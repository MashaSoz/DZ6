using BancTypesEnum;
using System;
namespace TUMAKOV.CLASS_7_2
{
    public class BankAccount2
    {
        private string accNum2;
        private decimal balanceB2;
        private BancTypeEn accType2;
        private static int accCount2 = 0;
        private static string GenAccNum2()
        {
            accCount2++;
            return "ACC" + accCount2.ToString("D8");
        }
        public BankAccount2()
        {
            accNum2 = GenAccNum2();
        }
        public void SetBalance2(decimal balance2)
        {
            balanceB2 = balance2;
        }
        public void SetAccType2(BancTypeEn accountType2)
        {
            accType2 = accountType2;
        }
        public string GetAccNum2()
        {
            return accNum2;
        }
        public decimal GetBalance2()
        {
            return balanceB2;
        }
        public BancTypeEn GetAccType2()
        {
            return accType2;
        }
        public void PrintAccInfo2()
        {
            Console.WriteLine("Номер счета: " + accNum2);
            Console.WriteLine("Баланс: " + balanceB2);
            Console.WriteLine("Тип счета: " + accType2);
        }
    }
}
