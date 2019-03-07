using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Szakdolgozat_Implementacio_BozsikArmandViktor
{
    /// <summary>
    /// Interaction logic for KonyvtarFoablak.xaml
    /// </summary>
    public partial class KonyvtarFoablak : Window
    {
        private int ID;
        public KonyvtarFoablak(int ID)
        {
            this.ID = ID;
            InitializeComponent();
        }

        /// <summary>
        /// A felhasznalok adminisztracios ablakat nyitja meg, majd a jelenlegit bezarja
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuItemFelhasznalo_Click(object sender, RoutedEventArgs e)
        {
            KonuvesboltAdminFelhasznalo konyvesboltAdminFelhasznalo = new KonuvesboltAdminFelhasznalo();
            konyvesboltAdminFelhasznalo.Show();
            this.Close();
        }

        /// <summary>
        /// A konyvek adminisztracios ablakat nyitja meg, majd a jelenlegit bezarja
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuItemKonyv_Click(object sender, RoutedEventArgs e)
        {
            KonyvesboltAdminKonyv konyvesboltAdminKonyv = new KonyvesboltAdminKonyv();
            konyvesboltAdminKonyv.Show();
            this.Close();
        }

        /// <summary>
        /// A szerzok adminisztracios ablakat nyitja meg, majd a jelenlegit bezarja
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void menuItemSzerzo_Click(object sender, RoutedEventArgs e)
        {
            KonuvesboltAdminSzerzo konyvesboltAdminSzerzo = new KonuvesboltAdminSzerzo();
            konyvesboltAdminSzerzo.Show();
            this.Close();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            AdatbazisOsztalyDataContext adatbazis = new AdatbazisOsztalyDataContext();
            var adminUdvozles = (from f in adatbazis.Felhasznalos
                                       where f.ID == ID
                                       select f).Single();

            labelAdminUdvozles.Content = String.Concat("Udvozollek, ", adminUdvozles.Vezeteknev, " ", adminUdvozles.Keresztnev,"!");

            Latogatas latogatas = new Latogatas();
            latogatas.Datum = DateTime.Now;
            latogatas.FelhasznaloID = ID;
            latogatas.Vasarolt = false;

            var magyarKonyvek = (from mk in adatbazis.Konyvs
                                where mk.Nyelv == "Magyar"
                                select mk);

            labelMagyarKonyvek.Content = "Magyar nyelvu konyvek: " + magyarKonyvek.Count() + " db";

            var nemMagyarKonyvek = (from nmk in adatbazis.Konyvs
                                    where nmk.Nyelv != "Magyar"
                                    select nmk);

            labelNemMagyarKonyvek.Content = "Nem magyar nyelvu nyelvu konyvek: " + nemMagyarKonyvek.Count() + " db";

            adatbazis.Latogatas.InsertOnSubmit(latogatas);
            adatbazis.SubmitChanges();
        }

        private void buttonKilepes_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
