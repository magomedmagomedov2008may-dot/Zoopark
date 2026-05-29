using System;
using System.Collections.Generic;
using System.Text;

namespace Zoopark
{
    internal class bobr: animal, IAnimal
    {
        public void Speek() { Console.WriteLine($"Тук-тук-тук"); }
        public override void Eat() { Console.WriteLine("Вы покормили Бобра"); }
        public override void Fear()
        {
            Console.WriteLine("Вы напугали Бобра, он кричит и бежит");
        }
        public void Wolk()
        {
            Console.WriteLine("Бобр ходит");
        }

        public bobr()
        {
            base.name = "Без имени";
            base.weight = 0;
            Console.WriteLine($"Конструктор: Имя: {name}, Вес: {weight}");
        }

        public bobr(string Name, int Weight) : base(Name, Weight)
        {
            Console.WriteLine($"Конструктор: Имя: {Name}, Вес: {Weight}");
        }
    }
}
