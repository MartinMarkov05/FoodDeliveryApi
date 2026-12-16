partial class Program
{
    static void Main(string[] args)
    {
        System.Console.WriteLine("Rescue Mission");
        Console.WriteLine("Select pathfinder:");
        Console.WriteLine("1. BFS (no debris cost)");
        Console.WriteLine("2. Dijkstra (debris costs 2 steps)");

        string choice1 = Console.ReadLine();

        if (choice1 != "1" && choice1 != "2")
        {
            Console.WriteLine("Invalid choice! Please enter 1 or 2.");
            return;
        }


         Console.Write("Enter number of rows:");
            bool isMValid = int.TryParse(Console.ReadLine(), out int m);
            if (m < 2 || m > 100 || !isMValid)
            {
                Console.WriteLine("Rows must be a number between 2 and 100!");
                return;
            }

            Console.Write("Enter number of columns:");
            bool isNValid = int.TryParse(Console.ReadLine(), out int n);
            if (n > 100 || n < 2 || !isNValid)
            {
                Console.WriteLine("Columns must be a number between 2 and 100!");
                return;
            }

            var city = new CityMap(m, n);
                Console.WriteLine("Enter cosmic map:");
                    if (!city.ReadMap()) return;

            if (!city.ValidateMap()) return;   

            IPathFinder pathFinder = new BfsPathFinder(city);

            RescueController rescueController = new RescueController(city,pathFinder);
            rescueController.Run();
    }
}



