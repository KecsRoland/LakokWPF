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
using System.IO;

namespace LakokWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Lakok> Lakosok = new List<Lakok>();
        public MainWindow()
        {
            InitializeComponent();

            string[] adatok = File.ReadAllLines("lakok.csv");

            for (int i = 1; i < adatok.Length; i++)
            {
                Lakosok.Add(new Lakok(adatok[i]));
            }

            Tablazat.ItemsSource = Lakosok;
        }

        private void Bevitel(object sender, RoutedEventArgs e)
        {
            string Nev = Nev_Input.Text;
            string Cim = Cim_Input.Text;
            int LakokSzama = int.Parse(Lakok_Szam_Input.Text);
            int AlapTer = int.Parse(Alapterulet_Input.Text);
            int Tart = 0;

            Lakosok.Add(new Lakok(Cim, LakokSzama, Nev, AlapTer, Tart));
            Tablazat.Items.Refresh();

            File.AppendAllText("lakok.csv", $"\n{Cim},{LakokSzama},{Nev},{AlapTer},{Tart}");
        }

        private void Kiegyenlites(object sender, RoutedEventArgs e)
        {
            Lakok alany = Tablazat.SelectedItem as Lakok;

            if(alany != null)
            {
                alany.Egyenlites();
                Tablazat.Items.Refresh();

                // Fájlba mentés a frissített listával
                string[] adatok = File.ReadAllLines("lakok.csv");
                List<string> ujAdatok = new List<string>();

                if (adatok.Length > 0)
                {
                    ujAdatok.Add(adatok[0]); // Fejléc megtartása
                }

                foreach (var lakos in Lakosok)
                {
                    ujAdatok.Add($"{lakos.cim},{lakos.lakokSzama},{lakos.lakokNeve},{lakos.terulet},{lakos.tartozas}");
                }

                File.WriteAllLines("lakok.csv", ujAdatok);
            }
        }
    }
}