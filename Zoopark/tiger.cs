using System;
using System.Collections.Generic;
using System.Text;

namespace Zoopark
{
    internal class tiger: animal, IAnimal
    {
        public string krichat;
        public string orat;
        public void Speek() { Console.WriteLine($"Тук-тук-тук"); }
        public override void Eat() { Console.WriteLine("Вы покормили Тигра"); }

        public override void Fear()
        {
            Console.WriteLine("Вы напугали Тигра, он кричит и бежит");
        }

        public void Wolk()
        {
            Console.WriteLine("Тигр ходит");
        }

        public tiger()
        {
            base.name = "Без имени";
            base.weight = 0;
            Console.WriteLine($"Конструктор: Имя: {name}, Вес: {weight}");
        }

        public tiger(string Name, int Weight) : base(Name, Weight)
        {
            Console.WriteLine($"Конструктор: Имя: {Name}, Вес: {Weight}");
        }
    }
}
