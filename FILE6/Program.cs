using FILE6.CLASS.JEWELRY;
using FILE6.CLASS.ELECTRO;
using FILE6.CLASS.PAWNSHOP;
using System;
namespace FILE6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Программа: Ломбард");
            PawnShop shop1 = new PawnShop("Ломбард СМСка");
            PawnShop shop2 = new PawnShop("Ломбард твое кольцо СМ", "ул. Гагарина, 15", "+7-988-81-95-78");

            Jewelry ring = new Jewelry("Кольцо", 15000, "Наиля", "Золото", 5.2);
            Jewelry necklace = new Jewelry("Ожерелье", 25000, "Арина", "Серебро", 15.0, false, "Высшее");
            Electro phone = new Electro("Смартфон", 25000, "Иван", "Xiomi", 12, "Хорошее", 75);
            Electro laptop = new Electro("Ноутбук", 100000, "Даша", "Apple", 24, "Отличное", 90);

            Console.WriteLine("\nДобавление товаров в первый ломбард:");
            shop1.AddItem(ring);
            shop1.AddItem(phone);

            Console.WriteLine("\nДобавление товаров во второй ломбард:");
            shop2.AddItem(necklace);
            shop2.AddItem(laptop);

            // Методы класса Jewelry
            Console.WriteLine("\nДемонстрация методов Jewelry:");
            ring.ShowInfo();
            ring.AddGemstones();
            ring.CheckAuthenticity();

            // Методы класса Electro
            Console.WriteLine("\nДемонстрация методов Electro:");
            phone.ShowInfo();
            phone.CheckBattery();
            phone.UpdateFirmware();

            //Инфо
            Console.WriteLine("\nИнформация о ломбардах:");
            shop1.ShowAllItems();
            shop1.ShowTotalValue();

            shop2.ShowAllItems();
            shop2.ShowTotalValue();

            Console.WriteLine("\nДоп операции:");
            shop1.FindByOwner("Аделя");
            shop1.PawnItem(ring);

            Console.WriteLine("\nКонец программы");
        }
    }
}
