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
    internal static class BazaPojazdow
    {
        public static List<Pojazd> listaPojazdow = new List<Pojazd>
        {
            new Samochod("Toyota", 10, 10),
            new Samochod("Skoda", 10, 10),
            new Samochod("Volkswagen", 10, 10),
            new Motocykl("asd", 10, true),
            new Motocykl("sda", 10, false),
            new Motocykl("dsa", 10, true)
        };
    }
}