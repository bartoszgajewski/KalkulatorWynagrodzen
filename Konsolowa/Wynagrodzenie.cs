using System;
using System.Collections.Generic;
using System.Text;

namespace Konsolowa
{
    public class Wynagrodzenie
    {
        public decimal KwotaBrutto { get; set; }
        public string? RodzajUmowy {  get; set; }
        public bool Ulga { get; set; }



        public bool CzyKwotaPoprawna()
        {
            return KwotaBrutto > 0;
        }



        public decimal ObliczZus()
        {
            return Math.Round(KwotaBrutto * 0.1371m, 2);
        }

        public decimal ObliczSkladkeZdrowotna()
        {
            decimal podstawa = KwotaBrutto - ObliczZus();
            return Math.Round(podstawa * 0.09m, 2);

        }

        public decimal ObliczPit()
        {
            if(Ulga)
            {
                return 0m;
            }

            decimal podstawa = KwotaBrutto - ObliczZus();
            return Math.Round(podstawa * 0.12m, 2);

        }



        public decimal ObliczNetto()
        {
            return KwotaBrutto - ObliczZus() - ObliczSkladkeZdrowotna() - ObliczPit();
        }



    }
}
