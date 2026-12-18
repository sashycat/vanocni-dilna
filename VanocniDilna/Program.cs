namespace VanocniDilna;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!");
        Console.WriteLine("Co Ježíšek nadělí?");
        List<string> seznamDarku = new List<string>(10);
        
        //string novyDarek = Console.ReadLine();
       // Console.WriteLine(novyDarek);
        bool PridaniDarku = true;
        //seznamDarku.Add(novyDarek);
        

        do
        {
            Console.WriteLine("Napište jaké dárečky si přejete");
            string novyDarek = Console.ReadLine();
            Console.WriteLine(novyDarek);
            
            void MetodaPridaniDarku()
            {
                for (int i = 0; i < seznamDarku.Count; i++)
                {
                    seznamDarku.Add(novyDarek);
                } 
            }
            Console.WriteLine("Chcete pridat vic darku? A/N");
            string odpoved = Console.ReadLine();
            if (odpoved == "A" || odpoved == "a") //pridat i maly pismena -> lepsi podminku
            {
                MetodaPridaniDarku();
            }
            else if (odpoved == "N" || odpoved == "n")
            {
                PridaniDarku = false;
                void VypisDarecku(List<string> seznamDarecku)
                {
                    Console.WriteLine("Seznam dárečků: ");
                    for (int i = 0; i < seznamDarku.Count; i++)
                    {
                        Console.WriteLine((1+i) + ". " + novyDarek[i]);
                    }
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