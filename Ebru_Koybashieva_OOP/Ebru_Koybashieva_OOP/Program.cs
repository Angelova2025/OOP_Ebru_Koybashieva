using System;
namespace Ebru_Koybashieva_OOP
{
    class Program
    {
       static void Main()
       {
            LibrarianRobot librarian = new LibrarianRobot("Букви");
            librarian.Introduce();
            librarian.FindBook("Малкият принц");

            DeliveryRobot delivery = new DeliveryRobot("Роли");
            delivery.Introduce();
            delivery.DeliverTo(204);
       }
    }
}
