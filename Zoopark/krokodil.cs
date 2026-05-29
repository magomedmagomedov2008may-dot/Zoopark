using System;
using System.Collections.Generic;
using System.Text;

namespace Zoopark
{
    internal class krokodil: animal, IAnimal
    {
        public void Speek() { Console.WriteLine($"Тук-тук-тук"); }
        public override void Eat() { Console.WriteLine("Вы покормили Крокодила"); }

        public override void Fear()
        {
            Console.WriteLine("Вы напугали Крокодила, он уползает");
        }

        public void Wolk()
        {
            Console.WriteLine("Крокодил ползет");
        }

        public krokodil()
        {
            base.name = "Без имени";
            base.weight = 0;
            Console.WriteLine($"Конструктор: Имя: {name}, Вес: {weight}");
        }

        public krokodil(string Name, int Weight) : base(Name, Weight)
        {
            Console.WriteLine($"Конструктор: Имя: {Name}, Вес: {Weight}");
        }
    }
}
