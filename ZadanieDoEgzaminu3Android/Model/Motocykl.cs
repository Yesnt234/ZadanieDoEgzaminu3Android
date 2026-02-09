using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ZadanieDoEgzaminu3Android.Model
{
    public class Motocykl : Pojazd
    {
        private bool czyZabytkowy;

        public Motocykl(string marka, ushort rokProdukcji, bool czyZabytkowy) : base(marka, rokProdukcji)
        {
            this.marka = marka;
            this.rokProdukcji = rokProdukcji;
            this.czyZabytkowy = czyZabytkowy;
        }

        public Motocykl(Motocykl mot) : base(mot.marka, mot.rokProdukcji)
        {
            this.czyZabytkowy = mot.czyZabytkowy;
        }

        public override double ObliczKosztWynajmu(int dni)
        {
            double kosztWynajmuWDzien = 70;
            if (czyZabytkowy == false)
            {
                return kosztWynajmuWDzien * dni;
            }
            else
            {
                return kosztWynajmuWDzien * 1.2 * dni;
            }
        }

    }
}