using System;
using System.Collections.Generic;
using System.Text;

namespace Zoopark
{
    internal class dyatel: animal, IAnimal
    {
        public void Speek() { Console.WriteLine($"Тук-тук-тук"); }
        public override void Eat() { Console.WriteLine("Вы покормили Дятла"); }
        public override void Fear()
        {
            Console.WriteLine("Вы напугали Дятла, он кричит и улетает");
        }

        public void Wolk()
        {
            Console.WriteLine("Дятел летит");
        }
        public dyatel()
        {
            base.name = "Без имени";
            base.weight = 0;
            Console.WriteLine($"Конструктор: Имя: {name}, Вес: {weight}");
        }

        public dyatel(string Name, int Weight) : base(Name, Weight)
        {
            Console.WriteLine($"Конструктор: Имя: {Name}, Вес: {Weight}");
        }
    }
}
