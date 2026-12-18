namespace VanocniDilna;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!");
        Console.WriteLine("Co Ježíšek nadělí?");
        bool PridaniDarku = true;
        while (PridaniDarku)
        {
            Console.WriteLine("Napište jaké dárečky si přejete");
            string noveDarky = Console.ReadLine();
            List<string> seznamDarku = new List<string>();
            for (int i = 0; i < seznamDarku.Count; i++)
            {
                seznamDarku.Add(noveDarky);
                Console.WriteLine("Pro ukonceni zmacknete ENTER");
                if (Console.ReadLine() == "")
                {
                    PridaniDarku = false;
                }
            }

            PridaniDarku = false;
        }
        
        
       
      
        
        
    }
}