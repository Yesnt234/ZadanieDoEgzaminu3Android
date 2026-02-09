using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Widget;
using AndroidX.AppCompat.App;
using System.Collections.Generic;
using ZadanieDoEgzaminu3Android.Model;

namespace ZadanieDoEgzaminu3Android
{
    [Activity(Label = "@string/app_name", Theme = "@style/AppTheme", MainLauncher = true)]
    public class MainActivity : AppCompatActivity
    {

        List<string> listaNazw = new List<string>();
        ListView pojazdyListView;
        ImageButton addButton;
        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            Xamarin.Essentials.Platform.Init(this, savedInstanceState);
            // Set our view from the "main" layout resource
            SetContentView(Resource.Layout.activity_main);
            pojazdyListView = FindViewById<ListView>(Resource.Id.listView1);
            addButton = FindViewById<ImageButton>(Resource.Id.imageButton1);
            foreach(Pojazd pojazd in BazaPojazdow.listaPojazdow)
            {
                listaNazw.Add(pojazd.Opis());
            }
            pojazdyListView.Adapter = new ArrayAdapter<string>(this, Android.Resource.Layout.SimpleListItem1, listaNazw);
            addButton.Click += AddButton_Click;
        }

        protected override void OnResume()
        {
            listaNazw = new List<string>();
            base.OnResume();
            foreach (Pojazd pojazd in BazaPojazdow.listaPojazdow)
            {
                listaNazw.Add(pojazd.Opis());
            }
            pojazdyListView.Adapter = new ArrayAdapter<string>(this, Android.Resource.Layout.SimpleListItem1, listaNazw);
        }

        private void AddButton_Click(object sender, System.EventArgs e)
        {
            Intent intent = new Intent(this, typeof(AddActivity));
            StartActivity(intent);
        }

        public override void OnRequestPermissionsResult(int requestCode, string[] permissions, [GeneratedEnum] Android.Content.PM.Permission[] grantResults)
        {
            Xamarin.Essentials.Platform.OnRequestPermissionsResult(requestCode, permissions, grantResults);

            base.OnRequestPermissionsResult(requestCode, permissions, grantResults);
        }
    }
}