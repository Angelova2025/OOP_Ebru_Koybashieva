using System;
using System.Collections.Generic;
using System.Text;

namespace Ebru_Koybashieva_OOP
{
    internal class Robot
    {
        public string Name { get; set; }
        public Robot(string name)
        {
            Name = name;
        }
        public void Introduce()
        {
            Console.WriteLine($"Аз съм робот {Name}");
        }
    }
}
