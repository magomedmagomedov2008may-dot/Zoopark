using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Zoopark
{
    public abstract class animal
    {
        int eat;
        protected string name;
        public int weight;

        public abstract void Eat();
        public abstract void Fear();

        protected animal()
        {
            this.name = $"Без имени";
            this.weight = 0;
            Console.WriteLine($"{name}: Имя: {name}, Вес: {weight}");
        }

        protected animal(string _name, int _weight)
        {
            this.name = _name;
            this.weight = _weight;
        }
    }
}
