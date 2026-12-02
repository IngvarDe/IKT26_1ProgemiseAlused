namespace ArrayString
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Tuple!");

            //näide 1
            var cities = Tuple.Create("Tallinn", "Pariis", "Rooma", "London", "Helsingi");
            //massiiv e array on muutuja, kus on mitu väärtust sees

            //Tuple all on viis erinevat väärtust ja sellepärast saab antud
            //juhul 5 item-t sisestada
            Console.WriteLine("Euroopa linn: " + cities.Item4);
            Console.WriteLine("-----------------------------");

            //näide 2
            string[] city = { "Tallinn", "Pariis", "Rooma", "London", "Helsingi" };
            //panna muutuja city for loopi sisse ja peab kuvama kõiki väärtusi massiivis
            for (int i = 0; i < city.Length; i++)
            {
                Console.WriteLine("Euroopa linn: " + city[i]);
            }
            //for loopi abil kuvatakse kõik city muutuja all olevad
            //väärtused konsooli. Kui lisan [], siis see tähendab, et
            //muutuja on massiiv e array
            Console.WriteLine("-----------------------------");

            //näid 3
            Console.WriteLine("Euroopa linn: " + city[2]);
            Console.WriteLine("-----------------------------");

            //näide 4
            //kasutada randomit ja kuvada komsoolis linna nimi
            Random random = new Random();

            int randomNumber = random.Next(0, 4);
            Console.WriteLine("Euroopa linn " + city[randomNumber]);
        }
    }
}
