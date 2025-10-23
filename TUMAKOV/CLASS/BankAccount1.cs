using System;
using BancTypesEnum;
namespace TUMAKOV.CLASS_7_1
{
    public class BankAccount1
    {
        private string accNum;
        private decimal balanceB;
        private BancTypeEn accType;
        public void SetAccNum(string accountNumber)
        {
            accNum = accountNumber;
        }
        public void SetBalance(decimal balance)
        {
            this.balanceB = balance;
        }
        public void SetAccType(BancTypeEn accountType)
        {
            accType = accountType;
        }
        public string GetAccNum()
        {
            return accNum;
        }
        public decimal GetBalance()
        {
            return balanceB;
        }
        public BancTypeEn GetAccType()
        {
            return accType;
        }
        public void PrintAccInfo()
        {
            Console.WriteLine("Номер счета: " + accNum);
            Console.WriteLine("Баланс: " + balanceB);
            Console.WriteLine("Тип счета: " + accType);
        }
    }
}