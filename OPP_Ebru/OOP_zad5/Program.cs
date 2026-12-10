namespace OOP_zad5
{
    internal class Program
    {
        static void Main()
        {
            IRobot[] robots =
            {
                new CleaningRobot("Robi"),
                new LibraryRobot("Buk"),
                new CleaningRobot("Iskra")
            };
            foreach (IRobot robot in robots)
            {
                robot.Work();
            }
           
        }
    }
}
