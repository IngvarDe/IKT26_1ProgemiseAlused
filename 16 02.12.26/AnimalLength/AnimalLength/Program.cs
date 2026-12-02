namespace AnimalLength
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            //>>>>>>>>>>
            //Koer, kass, jänes, sipelgasiil ja lendorav hakkasid vaidlema, 
            //kellel on kõige pikem nimetus.Koosta programm, kus on antud loomanimede järjend.
            //Loo meetod, mis saab argumendina ette looma nime ja tagastab(mitte ei trüki!)
            //selle pikkuse. Lase programmil kutsuda meetod välja
            //iga loomanimede järjendi elemendiga ja trükib ekraanile nime pikkuse. 
            //Pärast pikkuste kontrollimist peab programm väljastama kõige pikema loomanime
            //(võrdsete pikkuste puhul võib esitada vaid ühe pikimatest).'

            //1. masiivi tegemine
            string[] animalName = { "koer", "kass", "jänes", "sipelgasiil", "lendorav" };

            //2. programm peab aru saama sõna pikkusest
            int longerName = animalName[0].Length;
            string longerNameString = animalName[0];

            //3. for loop tuleb teha, et saaks nimede pikkust omavahel võrrelda
            //for loopi see tuleks kasutada if-1
            for (int i = 0; i < animalName.Length; i++)
            {
                //tuleb kasutada if-i
                //selle sees vaadatakse, kas longerName on väiksem võrreldes
                //uue nimega, mida hakatakse võrdlema
                if (longerName < animalName[i].Length)
                {
                    longerName = animalName[i].Length;
                    longerNameString = animalName[i];
                }

                int animalLength = AnimalLength(animalName[i]);
                Console.WriteLine(animalName[i] + " = ");
                Console.WriteLine(animalLength);
                Console.WriteLine();
            }

            Console.WriteLine("Kõige pikem nimi oli {0} ja mille nime pikkus oli: {1} ", 
                longerNameString, longerName);
        }

        //4. teed meetodi
        static int AnimalLength(string animalName)
        {
            return animalName.Length;
        }
    }
}
