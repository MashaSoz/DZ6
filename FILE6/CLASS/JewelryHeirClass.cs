using System;
using FILE6.CLASS.BASE;
namespace FILE6.CLASS.JEWELRY
{
    class Jewelry : Base
    {
        public string materials { get; set; }
        public double weight { get; set; }
        public bool hasGemstones { get; set; }
        public string quality { get; set; }
        //Конструктор
        public Jewelry(string name, double value, string owner, string material, double weight, bool hasGemstones = false, string quality = "Стандарт")
            : base(name, value, owner)
        {
            this.materials = material;
            this.weight = weight;
            this.hasGemstones = hasGemstones;
            this.quality = quality;
        }
        //Конструктор
        public Jewelry(string name, double value, string owner)
            : base(name, value, owner)
        {
            materials = "Неизвестно";
            weight = 0;
            hasGemstones = false;
            quality = "Стандарт";
        }
        public override void ShowInfo()
        {
            string gemsInfo = hasGemstones ? "с камнями" : "без камней";
            Console.WriteLine($"Украшение: {names}, Материал: {materials}, Вес: {weight} г, Качество: {quality}, {gemsInfo}, Цена: {value} руб., Владелец: {owner}");
        }
        public void Polish()
        {
            Console.WriteLine($"{names} отполировано");
            value *= 1.05;
        }
        public void Evaluate()
        {
            double estimatedValue = GetEstValue();
            Console.WriteLine($"Оценочная стоимость {names}: {estimatedValue} руб.");
        }
        public void ChangeMaterial(string newMaterial)
        {
            string oldMaterial = materials;
            materials = newMaterial;
            Console.WriteLine($"{names} теперь из {newMaterial} (было {oldMaterial})");
            if (newMaterial.ToLower() == "золото") value *= 1.2;
            else if (newMaterial.ToLower() == "платина") value *= 1.5;
        }
        public void AddGemstones()
        {
            if (!hasGemstones)
            {
                hasGemstones = true;
                value *= 1.3;
                Console.WriteLine($"{names} теперь с драгоценными камнями, цена увеличена.");
            }
            else
            {
                Console.WriteLine($"{names} уже имеет драгоценные камни.");
            }
        }
        public void CheckAuthenticity()
        {
            bool isAuthentic = !string.IsNullOrEmpty(materials) && weight > 0 && !materials.ToLower().Contains("неизвест");

            if (isAuthentic)
            {
                Console.WriteLine($"{names} - подлинное изделие из {materials}");
            }
            else
            {
                Console.WriteLine($"{names} - требуется экспертиза подлинности");
            }
        }
    }
}
