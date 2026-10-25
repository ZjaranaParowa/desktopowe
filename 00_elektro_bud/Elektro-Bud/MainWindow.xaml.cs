using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Collections.Generic;

namespace Elektrobud
{
    public partial class MainWindow : Window
    {
        //tablica przechowujaca dodane towary
        List<Towar> towary = new List<Towar>();

        public MainWindow()
        {
            InitializeComponent();
        }

        //obsluga przycisku dodawania towaru
        private void DodajTowar_Click(object sender, RoutedEventArgs e)
        {
            //pobieranie danych z formularza i tworzenie nowego towaru
            Towar nowyTowar = new Towar
            {
                Ean = ean.Text.Trim(),
                Nazwa = nazwa.Text.Trim(),
                Kategoria = kategoria.Text.Trim(),
                Sektor = sektor.Text.Trim(),
                Regal = regal.Text.Trim(),
                Polka = polka.Text.Trim()
            };

            //zmienna przechowujaca ilosc towaru
            int iloscTowaru;

            //sprawdzanie czy wszystkie pola sa wypelnione i czy ilosc jest poprawna
            if (nowyTowar.Ean == "" || nowyTowar.Nazwa == "" ||
                nowyTowar.Kategoria == "" || nowyTowar.Sektor == "" ||
                nowyTowar.Regal == "" || nowyTowar.Polka == "" ||
                ilosc.Text == "" || !int.TryParse(ilosc.Text, out iloscTowaru) ||
                iloscTowaru < 0)
            {
                komunikat.Text = "Uzupelnij poprawnie wszystkie pola";
                return;
            }

            //przypisywanie ilosci do nowego towaru
            nowyTowar.Ilosc = iloscTowaru;

            //sprawdzanie czy kod ean jest juz wykorzystany
            foreach (Towar towar in towary)
            {
                if (towar.Ean == nowyTowar.Ean)
                {
                    komunikat.Text = "Towar o takim kodzie EAN juz istnieje";
                    return;
                }
            }

            //dodawanie towaru do tablicy
            towary.Add(nowyTowar);

            //wyswietlanie komunikatu o poprawnym dodaniu towaru
            komunikat.Text = "Towar zostal dodany pomyslnie";

            //czyszczenie formularza po dodaniu towaru
            ean.Clear();
            nazwa.Clear();
            kategoria.Clear();
            sektor.Clear();
            regal.Clear();
            polka.Clear();
            ilosc.Clear();
        }
    }

    //klasa przechowujaca dane towaru
    public class Towar
    {
        public string Ean { get; set; }
        public string Nazwa { get; set; }
        public string Kategoria { get; set; }
        public string Sektor { get; set; }
        public string Regal { get; set; }
        public string Polka { get; set; }
        public int Ilosc { get; set; }
    }
}

//zrodla:
//w3schools
//chatgpt - tak jak w webowej, nie do generowania kodu