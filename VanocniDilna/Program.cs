using System.Reflection.Metadata.Ecma335;

namespace VanocniDilna;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!");
        Console.WriteLine("Co Ježíšek nadělí?");
        List<Darek> seznamDarku = new List<Darek>();
        
        
        Console.WriteLine("Napište jaky darecek si prejete");
        string novyDarek = Console.ReadLine();
            
        void MetodaPridaniDarku(string nazev, double cena)
        {
            seznamDarku.Add(new Darek(nazev, cena));
        }

        Console.WriteLine("Napiste cenu pridaneho darku: ");
        double cenaDarku = double.Parse(Console.ReadLine());
            
        MetodaPridaniDarku(novyDarek, cenaDarku);

        double MetodaVypocetCeny(List<Darek> seznamDarecku)
        {
            double cena = 0;
            for (int i = 0; i < seznamDarecku.Count; i++)
            {
                cena += seznamDarecku[i].CenaDarku;
            }
            return  cena;
        }

        Console.WriteLine("Zadejte vysku stromecku (stromecek se vypise pozdeji)");
        int odpovedVyska = int.Parse(Console.ReadLine());

        void MetodaVypsaniStromecku(int vyska)
        {
            for (int i = 0; i < vyska; i++)
            {
                string mezery = new string(' ', vyska - 1 - i);
                string hvezdicky = new string('*', 2 * i + 1);
                Console.WriteLine(mezery + hvezdicky);
            }
            Console.WriteLine(new string(' ', vyska - 1) + "|");
        }

        bool PridaniDarku = true;

        while (PridaniDarku)
        {
            Console.WriteLine("Chcete pridat vice darku? A/N");
            string odpoved = Console.ReadLine().Trim().ToLower();
        
            if (odpoved == "a") 
            {
                Console.WriteLine("Jaky darek si prejete pridat");
                string odpovedNazev = Console.ReadLine();
                Console.WriteLine("Napis cenu pridaneho darku");
                double odpovedCena = double.Parse(Console.ReadLine());
                MetodaPridaniDarku(odpovedNazev, odpovedCena);
            }
        
            else if (odpoved == "n")
            {
                void VypisDarecku(List<Darek> seznamDarecku)
                {
                    Console.WriteLine("Seznam dárečků: ");
                    
                    for (int i = 0; i < seznamDarecku.Count; i++)
                    {
                        Console.WriteLine((1+i) + ". " + seznamDarecku[i].NazevDarku + ", cena:" + seznamDarecku[i].CenaDarku);
                    }

                    Console.WriteLine("Pocet darku: " + seznamDarecku.Count);
                    Console.WriteLine("Celkova cena darku: " + MetodaVypocetCeny(seznamDarecku));
                    MetodaVypsaniStromecku(odpovedVyska);
                    
                }
                
                VypisDarecku(seznamDarku);
                PridaniDarku = false;
            }
            else
            {
                Console.WriteLine("Error");
            }
            
        }
        Console.WriteLine("Pro ukonceni stisknete Enter"); 
        Console.ReadLine();
        
        
        
    }
}