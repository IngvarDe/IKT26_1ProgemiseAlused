using System.Xml.Linq;

namespace MethodCallWithParam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            //meil on vaja, et meetod Intro kutsutakse välja
            //ja kuvab andmeid name on Mari ja age on 18
            Intro("Mari", 18);
            Console.WriteLine("----------------------------------------------");
            //nüüd kutsume NameAge meetodi välja
            //kui kasutad andmetüübi meetootit, siis tuleb class
            //uuesti välja initsialiseerida
            Program pro = new();
            pro.NameAge("Asd", 20);
            Console.WriteLine(pro.NameAge("Qwe", 23));

            //-------------------------
            //tuleb teha andmemeetod Adding, mille sees on kaks muutujat nimega
            //nr1 ja nr2
            Console.WriteLine("----------------------------------------------");
            Console.WriteLine("Sisesta esimene number");
            int number1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Sisesta teine number");
            int number2 = int.Parse(Console.ReadLine());

            int sum = pro.Adding(number1, number2);
            Console.WriteLine("kahe numbri liitmisel said: " + sum);
        }

        //tuleb kirjutada meetod nimega Intro, milles on parameetrid name ja age
        static void Intro(string name, int age)
        {
            Console.WriteLine($"Minu nimi on {name} ja vanus on {age}");
        }

        public string NameAge(string name, int age)
        {
            return $"Minu nimi on {name} ja vanus on {age}";

            //kui on tegemist andmemeetodiga ja antud juhul on see string,
            //siis ei saa tagastada age, mis on int andmetüüp
            //kui soovid age tagstada, siis meetod peab olema int
            //return age; <---- veateade
        }

        public int Adding(int nr1, int nr2)
        {
            return nr1 + nr2;
        }
    }
}
