using System;
using System.Collections.Generic;
using System.Text;

namespace E.K_zad2
{
     class Ticket
    {
        public string ShowName {  get; set; }
        public decimal Price { get; set; }  
        public Ticket(string showName, decimal price)
        {
            ShowName = showName;
            Price = price;
        }
        public void PrintTicket()
        {
            Console.WriteLine($"Проекция: {ShowName}");
            Console.WriteLine($"Цена:{Price}");
        }
    }
}
