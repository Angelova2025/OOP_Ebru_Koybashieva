using System;
using System.Collections.Generic;
using System.Text;

namespace OPP_Ebru
{
    internal class Dog : IAnimal
    {
        public void MakeSound()
        {
            Console.WriteLine("Bau!");
        }
    }
}
