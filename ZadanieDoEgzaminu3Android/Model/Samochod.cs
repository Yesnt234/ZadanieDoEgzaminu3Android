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
    public class Samochod : Pojazd
    {
        private int liczbaDrzwi;

        public Samochod(string marka, ushort rokProdukcji, int liczbaDrzwi) : base(marka, rokProdukcji)
        {
            this.liczbaDrzwi = liczbaDrzwi;
        }

        public Samochod(Samochod auto) : base(auto.marka, auto.rokProdukcji)
        {
            this.liczbaDrzwi = auto.liczbaDrzwi;
        }

        public override string Opis()
        {
            return base.Opis() + $", Liczba drzwi: {liczbaDrzwi}";
        }

        public override double ObliczKosztWynajmu(int dni)
        {
            return dni * 100.0;
        }
    }
}