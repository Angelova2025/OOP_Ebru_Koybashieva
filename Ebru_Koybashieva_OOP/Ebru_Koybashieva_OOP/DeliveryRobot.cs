using System;
using System.Collections.Generic;
using System.Text;

namespace Ebru_Koybashieva_OOP
{
    internal class DeliveryRobot : Robot
    {
       public DeliveryRobot(string name):base (name)
       {
        
       }
       public void DeliverTo(int room)
        {
            Console.WriteLine($"Доставих книгата в стая {room}");
        } 

    }
}
