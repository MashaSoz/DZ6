using System;
using FILE6.CLASS.BASE;
namespace FILE6.CLASS.ELECTRO
{
    class Electro : Base
    {
        public string brand { get; set; }
        public int warrantyMonths { get; set; }
        public string condition { get; set; }
        public int batteryLife { get; set; }

        //Конструктор
        public Electro(string name, double value, string owner, string brand, int warranty, string condition = "Хорошее", int batteryLife = 0)
            : base(name, value, owner)
        {
            this.brand = brand;
            warrantyMonths = warranty;
            this.condition = condition;
            this.batteryLife = batteryLife;
        }
        //Конструктор
        public Electro(string name, double value, string owner)
            : base(name, value, owner)
        {
            brand = "Неизвестно";
            warrantyMonths = 0;
            condition = "Хорошее";
            batteryLife = 0;
        }
        public override void ShowInfo()
        {
            Console.WriteLine($"Техника: {names}, Бренд: {brand}, Гарантия: {warrantyMonths} мес., Состояние: {condition}, Батарея: {batteryLife}%, Цена: {value} руб., Владелец: {owner}");
        }
        public void Repair()
        {
            condition = "Отличное";
            value *= 1.1;
            Console.WriteLine($"{names} отремонтировано.");
        }
        public void ExtWarranty(int months)
        {
            warrantyMonths += months;
            Console.WriteLine($"Гарантия продлена. Теперь {warrantyMonths} месяцев.");
        }
        public void CheckStatus()
        {
            if (pawned)
                Console.WriteLine($"{names} сейчас заложен.");
            else
                Console.WriteLine($"{names} свободен.");
        }
        public void UpdateFirmware()
        {
            if (batteryLife > 20)
            {
                Console.WriteLine($"{names} - прошивка успешно обновлена.");
                condition = "Обновленное";
                value *= 1.05;
            }
            else
            {
                Console.WriteLine($"{names} - недостаточно заряда для обновления ({batteryLife}%)");
            }
        }
        public void CheckBattery()
        {
            if (batteryLife >= 80)
            {
                Console.WriteLine($"{names} - батарея в отличном состоянии ({batteryLife}%)");
            }
            else if (batteryLife >= 50)
            {
                Console.WriteLine($"{names} - батарея в хорошем состоянии ({batteryLife}%)");
            }
            else if (batteryLife >= 20)
            {
                Console.WriteLine($"{names} - батарея требует подзарядки ({batteryLife}%)");
            }
            else
            {
                Console.WriteLine($"{names} - батарея разряжена ({batteryLife}%)");
            }
        }
    }
}
