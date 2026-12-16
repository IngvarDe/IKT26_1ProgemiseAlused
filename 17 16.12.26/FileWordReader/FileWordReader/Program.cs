namespace FileWordReader
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Luuletus");

            FileWordReader();
        }

        static void FileWordReader()
        {
            string line;

            try
            {
                using (StreamReader sr = new StreamReader("C:/Users/ingva/Desktop/luuletus.txt"))
                {
                    int count = 0;
                    while (sr.EndOfStream == false)
                    {

                        line = sr.ReadLine();
                        //Length loeb tähemärkide arvu
                        Console.WriteLine(line + " " + line.Length);
                    }
                }
            }
            catch (Exception e)
            {

                throw;
            }
        }
    }
}
