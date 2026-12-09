using System;
using System.Text;

namespace Konsolowa
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Wynagrodzenie u1 = new Wynagrodzenie();
            u1.KwotaBrutto = 6000m;
            u1.RodzajUmowy = "Umowa o pracę";
            u1.Ulga = false;

            Wynagrodzenie u2 = new Wynagrodzenie();
            u2.KwotaBrutto = 5000m;
            u2.RodzajUmowy = "Umowa zlecenie";
            u2.Ulga = true;

            WypiszDane(u1);
            WypiszDane(u2);
        }

        static void WypiszDane(Wynagrodzenie w)
        {
            if (!w.CzyKwotaPoprawna())
            {
                Console.WriteLine("Błąd: kwota brutto musi być większa od 0.");
                Console.WriteLine("\n\n");
                return;
            }

            Console.WriteLine("Rodzaj umowy: " + w.RodzajUmowy);

            if (w.Ulga)
            {
                Console.WriteLine("Ulga: z ulgą dla młodych");
            }
            else
            {
                Console.WriteLine("Ulga: bez ulgi");
            }

            Console.WriteLine("Brutto: " + w.KwotaBrutto + " zł");
            Console.WriteLine("Netto: " + w.ObliczNetto() + " zł");
            Console.WriteLine();
        }
    }
}