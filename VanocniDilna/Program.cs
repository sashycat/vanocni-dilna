namespace VanocniDilna;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!");
        Console.WriteLine("Co Ježíšek nadělí?");
        List<string> seznamDarku = new List<string>();
        
        
        Console.WriteLine("Napište jaké dárečky si přejete");
        string novyDarek = Console.ReadLine();
            
        void MetodaPridaniDarku(string novy)
        {
            string novyDarek = Console.ReadLine();
            seznamDarku.Add(novy);
        }
            
        MetodaPridaniDarku(novyDarek);

        bool PridaniDarku = true;

        while (PridaniDarku)
        {
            Console.WriteLine("Chcete pridat vice darku? A/N");
            string odpoved = Console.ReadLine().Trim().ToLower();
        
            if (odpoved == "a") 
            {
                Console.WriteLine("Jaky darek si prejete pridat");
                string odpovedDarek = Console.ReadLine();
                MetodaPridaniDarku(odpovedDarek);
            }
        
            else if (odpoved == "n")
            {
                void VypisDarecku(List<string> seznamDarecku)
                {
                    Console.WriteLine("Seznam dárečků: ");
                    /*
                    int pocet = 0;
                    foreach (string darek in seznamDarku)
                    {
                        Console.WriteLine(pocet + ". " + darek);
                        pocet++;
                    }
                    */
                    for (int i = 0; i < seznamDarku.Count; i++)
                    {
                        Console.WriteLine((1+i) + ". " + seznamDarecku[i]);
                    }

                    Console.WriteLine("Pocet darku: " + seznamDarecku.Count);
                    
                }
                
                VypisDarecku(seznamDarku);
                PridaniDarku = false;
            }
            else
            {
                Console.WriteLine("Error");
            }
            
            Console.WriteLine("Pro ukonceni stisknete Enter"); 
            Console.ReadLine();
        }
        
        
        
    }
}