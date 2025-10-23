using System;
namespace FILE6.CLASS.BASE
{
    abstract class Base
    {
        public string names { get; set; }
        public double value { get; set; }
        public string owner { get; set; }
        public bool pawned { get; set; }
        //Конструктор
        public Base(string name, double val, string own)
        {
            this.names = name;
            this.value = val;
            this.owner = own;
            pawned = false;
        }
        public abstract void ShowInfo();
        public void Pawn()
        {
            pawned = true;
            Console.WriteLine($"{names} заложен в ломбарде.");
        }
        public void Ransom()
        {
            if (pawned)
            {
                pawned = false;
                Console.WriteLine($"{names} выкуплен из ломбарда.");
            }
            else
            {
                Console.WriteLine($"{names} не был заложен.");
            }
        }
        public double GetEstValue()
        {
            return value * 0.8;
        }
        public void ChangeOwner(string newOwner)
        {
            owner = newOwner;
            Console.WriteLine($"Теперь владелец {names} — {owner}");
        }
    }
}
