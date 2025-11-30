using System.Xml.Serialization;
using System.Text.Json;
using System.Collections.Generic;
using System.IO;

namespace HW_13
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            List<Fruit> fruits = new List<Fruit>();

            fruits.Add(new Fruit("Apple", "Red"));
            fruits.Add(new Fruit("Banana", "Yellow"));
            fruits.Add(new Fruit("Kiwi", "Green"));
            fruits.Add(new Citrus("Lemon", "Yellow", 11.2));
            fruits.Add(new Citrus("Lime", "Green", 9.6));

            // 1. Жовті фрукти
            foreach (var fruit in fruits)
            {
                if (fruit.Color.ToLower() == "yellow")
                {
                    fruit.Print();
                }
            }

            // 2. Сортування
            fruits.Sort((a, b) => a.Name.CompareTo(b.Name));

            // 3. Запис у текстовий файл
            string filePath = "sorted_fruits.txt";
            string lines = "";

            foreach (var allFruit in fruits)
            {
                lines += allFruit.ToString();
                lines += "\n";
            }

            try
            {
                File.WriteAllText(filePath, lines);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Виникла помилка при записі файлу: " + ex.Message);
            }

            // 4. XML серіалізація
            try
            {
                string xmlPath = "fruits.xml";

                XmlSerializer serializer = new XmlSerializer(typeof(List<Fruit>));

                using (FileStream fs = new FileStream(xmlPath, FileMode.Create))
                {
                    serializer.Serialize(fs, fruits);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Виникла помилка при серілізації XML." + ex.Message);
            }

            // 5. XML десеріалізація
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(List<Fruit>));

                using (FileStream fs = new FileStream("fruits.xml", FileMode.Open))
                {
                    fruits = (List<Fruit>)serializer.Deserialize(fs);
                }

                foreach (var allFruit in fruits)
                {
                    allFruit.Print();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Виникла помилка при десерілізації XML." + ex.Message);
            }

            // 6. JSON серіалізація
            try
            {
                string jsonPath = "fruits.json";

                string jsonString = JsonSerializer.Serialize(fruits);

                File.WriteAllText(jsonPath, jsonString);

            }
            catch (Exception ex)
            {
                Console.WriteLine("Виникла помилка при серілізації JSON." + ex.Message);
            }

            // 7. JSON десеріалізація
            try
            {
                string jsonFromFile = File.ReadAllText("fruits.json");

                var dataList = JsonSerializer.Deserialize<List<Fruit>>(jsonFromFile);

                if (dataList == null)
                {
                    Console.WriteLine("Помилка: JSON файл null");
                    return;
                }

                foreach (var allFruit in dataList)
                {
                    allFruit.Print();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Виникла помилка при десерілізації JSON." + ex.Message);
            }
        }
    }
}
