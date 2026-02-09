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
    public abstract class Pojazd
    {
        protected string marka;
        protected UInt16 rokProdukcji;

        public Pojazd(string marka, UInt16 rokProdukcji)
        {
            this.marka = marka;
            this.rokProdukcji = rokProdukcji;
        }

        public virtual string Opis()
        {
            return $"{marka}, {rokProdukcji}";
        }

        public abstract double ObliczKosztWynajmu(int dni);

    }
}