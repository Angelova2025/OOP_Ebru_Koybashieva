namespace E.K_zad2
{
    internal class Program
    {
        static void Main()
        {
           StudentTicket ticket=new StudentTicket("Разходка сред звездите", 6.00m, "СУ Йордан Йовков ");
            ticket.PrintStudentTicket();
        }
    }
}
