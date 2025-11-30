using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW_13
{
    public class Citrus : Fruit
    {
        private double _vitaminC;

        public double VitaminC
        {
            get => _vitaminC; 
            set => _vitaminC = value;
        }
        public Citrus() { }

        public Citrus(string name, string color, double vitaminC) : base(name, color)
        {
            _vitaminC = vitaminC;
        }

        public override void Input()
        {
            base.Input();

            double vitaminC;
            bool isValid = false;

            while (!isValid)
            {
                Console.Write("Введіть кількість вітаміну С (г): ");
                string input = Console.ReadLine();

                if (double.TryParse(input, out vitaminC))
                {
                    isValid = true;
                    VitaminC = vitaminC;
                }
                else
                {
                    Console.WriteLine("Це не число, спробуйте ще раз.");
                }
            }
        }

        public override void Print()
        {
            base.Print();
            Console.WriteLine($"Кількість вітаміну С: {VitaminC}");
        }

        public override string ToString()
        {
            return base.ToString() + $", кількість вітаміну С: {VitaminC}";
        }
    }
}
