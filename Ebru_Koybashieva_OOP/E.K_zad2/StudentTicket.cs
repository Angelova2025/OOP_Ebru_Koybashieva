using System;
using System.Collections.Generic;
using System.Text;

namespace E.K_zad2
{
    class StudentTicket : Ticket
    {
        public string SchoolName { get; set; }
        public StudentTicket(string showName,decimal price,string schoolName) : base(showName, price)
        {
            SchoolName = schoolName;
        }
        public void PrintStudentTicket()
        {
            PrintTicket();
            Console.WriteLine($"Училище: {SchoolName}");

        }
    }
}
