using System;
using System.Collections.Generic;
using System.Text;

namespace Ebru_Koybashieva_OOP
{
    internal class LibrarianRobot : Robot
    {
        public LibrarianRobot(string name):base (name) 
        { 
        
        }
        public void FindBook(string title)
        {
            Console.WriteLine($"Намерих книга {title}.");
        }
    }
}
