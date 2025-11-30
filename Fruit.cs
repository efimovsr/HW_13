using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace HW_13
{
    [XmlInclude(typeof(Citrus))] 
    public class Fruit
    {
        public string Name { get; set; }
        public string Color { get; set; }
        public Fruit() { }
        public Fruit(string name, string color)
        {
            Name = name;
            Color = color;
        }

        public virtual void Input()
        {
            Console.Write("Введіть назву фрукта: ");
            string inputName = Console.ReadLine();
            Name = inputName;

            Console.Write("Введіть колір фрукта: ");
            string inputColor = Console.ReadLine();
            Color = inputColor;
        }

        public virtual void Print()
        {
            Console.WriteLine($"Назва фрукта: {Name}. Його колір: {Color}");
        }

        public override string ToString()
        {
            return $"{Name} ({Color})";
        }
    }
}
