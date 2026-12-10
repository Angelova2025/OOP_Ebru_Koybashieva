using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_zad4
{
    internal class StudentTicket : ITicket
    {
        public int CalculatePrice(int count)
        {
            return count * 8;
        }
    }
}
