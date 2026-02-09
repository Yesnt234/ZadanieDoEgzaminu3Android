using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using Java.Util.Concurrent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ZadanieDoEgzaminu3Android.Model;

namespace ZadanieDoEgzaminu3Android
{
    [Activity(Label = "AddActivity")]
    public class AddActivity : Activity
    {
        RadioButton samochod;
        RadioButton motocykl;
        EditText editText1;
        EditText editText2;
        EditText editText3;
        TextView tekst;
        CheckBox checkBox;
        Button dodaj;
        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.activity_add);
            samochod = FindViewById<RadioButton>(Resource.Id.radioButton1);
            motocykl = FindViewById<RadioButton>(Resource.Id.radioButton2);
            editText1 = FindViewById<EditText>(Resource.Id.editText1);
            editText2 = FindViewById<EditText>(Resource.Id.editText2);
            editText3 = FindViewById<EditText>(Resource.Id.editText3);
            tekst = FindViewById<TextView>(Resource.Id.textView4);
            checkBox = FindViewById<CheckBox>(Resource.Id.checkBox1);
            dodaj = FindViewById<Button>(Resource.Id.button1);
            dodaj.Click += Dodaj_Click;
            samochod.CheckedChange += Samochod_CheckedChange;

        }

        private void Samochod_CheckedChange(object sender, CompoundButton.CheckedChangeEventArgs e)
        {
            if (samochod.Checked == true)
            {
                tekst.Text = "Liczba drzwi:";
                editText3.Visibility = ViewStates.Visible;
                checkBox.Visibility = ViewStates.Gone;
            }
            else
            {
                tekst.Text = "";
                editText3.Visibility = ViewStates.Gone;
                checkBox.Visibility = ViewStates.Visible;
            }
        }

        private void Dodaj_Click(object sender, EventArgs e)
        {

            if (samochod.Checked == true)
            {
                string marka = editText1.Text;
                ushort rocznik = ushort.Parse(editText2.Text);
                int liczbaDrzwi = int.Parse(editText3.Text);
                BazaPojazdow.listaPojazdow.Add(new Samochod(marka, rocznik, liczbaDrzwi));
            } else
            {
                if(checkBox.Checked == true)
                {
                    string marka = editText1.Text;
                    ushort rocznik = ushort.Parse(editText2.Text);
                    BazaPojazdow.listaPojazdow.Add(new Motocykl(marka, rocznik, true));
                } else
                {
                    string marka = editText1.Text;
                    ushort rocznik = ushort.Parse(editText2.Text);
                    BazaPojazdow.listaPojazdow.Add(new Motocykl(marka, rocznik, false));
                }
            }
            Finish();
        }
    }
}