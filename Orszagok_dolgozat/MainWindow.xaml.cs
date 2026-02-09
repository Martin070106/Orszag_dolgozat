using Orszagok_dolgozat.models;
using Microsoft.Win32;
using System.IO;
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

namespace Orszagok_dolgozat
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Orszagok> orszagok = new List<Orszagok>();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void o_Open_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Szövegfájlok (*.txt)|*.txt";

            try
            {
                if (ofd.ShowDialog() == true)
                {
                    StreamReader sr = new StreamReader(ofd.FileName);
                    while (!sr.EndOfStream)
                    {
                        string[] adatok = sr.ReadLine().Split(" ");
                        Orszagok orszag = new Orszagok(adatok[0], 
                            int.Parse(adatok[1])
                            );
                        orszagok.Add(orszag);
                    }
                    sr.Close();
                }
                lbCountries.ItemsSource = null;
                lbCountries.ItemsSource = orszagok;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void Count_Click(object sender, RoutedEventArgs e)
        {
            int db = 0;
            if (cbCountType.SelectedIndex == 0)
            {
                foreach (var o in orszagok)
                    if (o.Nepesseg > 10_000_000)
                        db++;
            }
            else
            {
                foreach (var o in orszagok)
                    if (o.Nepesseg <= 10_000_000)
                        db++;
            }
            txtResult.Text = db.ToString();
        }
        private void MaxMin_Click(object sender, RoutedEventArgs e)
        {
            if (cbMaxMin.SelectedIndex == 0)
            {
                var max = orszagok.OrderByDescending(o => o.Nepesseg).First();
            }
            else
            {
                var min = orszagok.OrderBy(o => o.Nepesseg).First();
            }
        }
        private void Avg_Click(object sender, RoutedEventArgs e)
        {
            int osszeg = 0;
            foreach (var o in orszagok)
            {
                osszeg += o.Nepesseg;
            }
            double atlag = (double)osszeg / orszagok.Count;

            txtResult.Text = atlag.ToString();
        }
        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Europe_Click(object sender, RoutedEventArgs e)
        {

        }
    }

    
}