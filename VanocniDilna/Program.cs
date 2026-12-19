namespace VanocniDilna;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!");
        Console.WriteLine("Co Ježíšek nadělí?");
        List<string> seznamDarku = new List<string>();
        
        bool PridaniDarku = true;
        

        do
        {
            Console.WriteLine("Napište jaké dárečky si přejete");
            string novyDarek = Console.ReadLine();
            
            void MetodaPridaniDarku(string novy)
             {
                 string novyDarek = Console.ReadLine();
                 seznamDarku.Add(novy);
             }
            
            MetodaPridaniDarku(novyDarek);
            
            Console.WriteLine("Chcete pridat vic darku? A/N");
            string odpoved = Console.ReadLine();
            if (odpoved == "A" || odpoved == "a") //napsat lepsi podminku
            {
                Console.WriteLine("Jaky darek si prejete pridat");
                string odpovedDarek = Console.ReadLine();
                MetodaPridaniDarku(odpovedDarek);
            }
            else if (odpoved == "N" || odpoved == "n")
            {
                PridaniDarku = false;
                string VypisDarecku(List<string> seznamDarecku)
                {
                    Console.WriteLine("Seznam dárečků: ");
                    int pocet = 0;
                    foreach (string darek in seznamDarku)
                    {
                        Console.WriteLine(pocet + ". " + darek);
                        pocet++;
                    }
                    
                    /*
                    for (int i = 0; i < seznamDarku.Count; i++)
                    {
                        Console.WriteLine((1+i) + ". " + novyDarek[i]);
                    }
                    */

                    return VypisDarecku(seznamDarecku);
                }
                
                VypisDarecku(seznamDarku);
            }
            else
            {
                Console.WriteLine("Error");
            }

        } while (PridaniDarku);
        
        
        
        
        /*
        bool PridaniDarku = false;
        if (PridaniDarku == false)
        {
            //Console.WriteLine("Napište jaké dárečky si přejete");
            // string novyDarek = Console.ReadLine();
            //List<string> seznamDarku = new List<string>();
            for (int i = 0; i < seznamDarku.Count; i++)
            {
                seznamDarku.Add(novyDarek);
            }
            
            Console.WriteLine("Pro ukonceni zmacknete ENTER");
            if (Console.ReadLine() == "")
            {
                PridaniDarku = true;
            }
        }
        PridaniDarku = true;
        
        
        Console.WriteLine("Seznam dárečků: ");
        for (int i = 0; i < seznamDarku.Count; i++)
        {
            Console.WriteLine((i+1) + ". " + novyDarek);
        }
        */
        
       
      
        
        
    }
}