using System.Text;
using System.Text.RegularExpressions;


namespace FindWord
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Sisesta otsitav sõna");
            Console.WriteLine("Kasuta formaati: s--a, " +
                "kus - tähistab tundmatut tähte");
            
            string input = Console.ReadLine();
            //WordFinder meetod on vaja välja kutsuda
            //kui meetodil on parameeter, siis see eeldab välja kutsumisel ka parameetrit
            //milleks antud juhul on input
            //lisaks sellel ootab ka sama andmetüübina
            WordFinder(input);
        }

        private static void WordFinder(string choice)
        {
            //choice.Replace("-", "\\w") asendab kõik sidekriipsud mustriga \w, mis tähistab üht tähe-,
            //numbri - või alakriipsu märki.
            //\b lisab sõnapiiri kontrolli mustri algusesse.
            //RegexOptions.Compiled kompileerib mustri kiirema käivitamise jaoks.
            //RegexOptions.IgnoreCase muudab otsingu suur - ja väiketähtede suhtes tundetuks.
            Regex regularExp = new Regex(@"\b" + choice.Replace("-", "\\w"),
                RegexOptions.Compiled | RegexOptions.IgnoreCase);

            try
            {
                using (StreamReader sr = new StreamReader("C:/Users/ingva/Desktop/lemmad.txt", Encoding.Default))
                {
                    int lineNumber = 0;

                    while (sr.EndOfStream == false)
                    {
                        string line = sr.ReadLine();

                        if (line.Length == choice.Length)
                        {
                            MatchCollection matchColletion = regularExp.Matches(line);

                            if(matchColletion.Count > 0)
                            {
                                lineNumber++;
                                Console.WriteLine(lineNumber + " " + line);
                            }
                        }
                    }
                    sr.Close();
                }
            }
            catch (Exception)
            {

                throw;
            }

        }
    }
}
