namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Meetodi kutsumine");

            //kasutaja saab valida if ja else kahe meetodi vahel
            Console.WriteLine("Vali numbriga meetod");
            Console.WriteLine("1. For loop");
            Console.WriteLine("2. While loop");
            string input = Console.ReadLine();

            if (input == "1")
            {
                ForLoop();
            }
            else if (input == "2")
            {
                WhileLoop();
            }
            else
            {
                Console.WriteLine("Vale valik");
            }
        }

        static void ForLoop()
        {
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("Tere tulemast for loop");
            }
        }

        static void WhileLoop()
        {
            int nr = 0;

            do
            {
                Console.WriteLine("Tere tulemast while loop");
                nr++;
            } while (nr < 3);
        }
    }
}
