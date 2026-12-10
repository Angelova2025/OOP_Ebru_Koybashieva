namespace OOP_zad4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ITicket student = new StudentTicket();
            ITicket regular = new RegularTicket();

            int studentPrice = student.CalculatePrice(3);
            int regularPrice = regular.CalculatePrice(2);
            Console.WriteLine($"Uchenicheski bileti: {studentPrice} lv.");
            Console.WriteLine($"Standartni bileti: {regularPrice}lv.");
            Console.WriteLine($"Obshto za grupata: {studentPrice + regularPrice} lv.");
        }
    }
}
