using System;
using System.Collections.Generic;
using FILE6.CLASS.BASE;
namespace FILE6.CLASS.PAWNSHOP
{
    class PawnShop
    {
        public string shopName { get; set; }
        public string address { get; set; }
        public string phone { get; set; }
        public List<Base> items { get; set; }
        //Конструктор
        public PawnShop(string name)
        {
            shopName = name;
            address = "Не указан";
            phone = "Не указан";
            items = new List<Base>();
            Console.WriteLine($"Создан ломбард: {shopName}");
        }
        //Конструктор
        public PawnShop(string name, string address, string phone)
        {
            shopName = name;
            this.address = address;
            this.phone = phone;
            items = new List<Base>();
            Console.WriteLine($"Создан ломбард: {shopName} по адресу: {this.address}, тел.: {this.phone}");
        }
        public void AddItem(Base item)
        {
            this.items.Add(item);
            Console.WriteLine($"{item.names} добавлен в ломбард {shopName}");
        }
        public void ShowAllItems()
        {
            Console.WriteLine($"\nПредметов в ломбарде {shopName}:");
            Console.WriteLine($"Адрес: {address}, Телефон: {phone}");
            foreach (var i in items)
            {
                i.ShowInfo();
            }
        }
        public void PawnItem(Base item)
        {
            item.Pawn();
        }
        public void RansomItem(Base item)
        {
            item.Ransom();
        }
        public void FindByOwner(string owner)
        {
            Console.WriteLine($"\nПредметы владельца {owner}:");
            foreach (var i in items)
            {
                if (i.owner == owner)
                    i.ShowInfo();
            }
        }
        public void ShowTotalValue()
        {
            double total = 0;
            foreach (var item in items)
            {
                total += item.GetEstValue();
            }
            Console.WriteLine($"\nОбщая стоимость товаров в '{shopName}': {total} руб.");
            Console.WriteLine($"Количество товаров: {items.Count}");
        }
    }
}
