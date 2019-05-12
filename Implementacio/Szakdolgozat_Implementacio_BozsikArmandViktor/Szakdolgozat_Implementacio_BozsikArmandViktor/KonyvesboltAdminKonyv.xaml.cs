using System;
using System.Collections.Generic;
using System.Data.SqlClient;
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
    /// Interaction logic for KonyvesboltAdminKonyv.xaml
    /// </summary>
    public partial class KonyvesboltAdminKonyv : Window
    {
        private int ID;
        public KonyvesboltAdminKonyv(int ID)
        {
            this.ID = ID;
            InitializeComponent();
            DataGridFeltoltese();
        }

        /// <summary>
        /// Letrehozom a DataContextet, mely az objektum-relacios modellt reprezentalja
        /// Az osszes felhasznalo lekerdezesre kerul
        /// A dataGrid forrasa a lekerdezes eredmenytablaja lesz
        /// </summary>
        private void DataGridFeltoltese()
        {
            AdatbazisOsztalyDataContext adatbazis = new AdatbazisOsztalyDataContext();
            var konyvEsSzerzo = from KonyvSzerzos in adatbazis.KonyvSzerzos
                                select new
                                {
                                    KonyvSzerzos.Konyv.ISBN,
                                    KonyvSzerzos.Konyv.Mufaj,
                                    KonyvSzerzos.Konyv.Almufaj,
                                    KonyvSzerzos.Szerzo.Szerzonev,
                                    KonyvSzerzos.Konyv.Cim,
                                    KonyvSzerzos.Konyv.KiadasiEv,
                                    KonyvSzerzos.Konyv.Kiado,
                                    KonyvSzerzos.Konyv.Oldalszam,
                                    KonyvSzerzos.Konyv.Ar
                                };
            dataGridKonyv.ItemsSource = konyvEsSzerzo;
        }

        /// <summary>
        /// Letrehozom a DataContextet
        /// Eltarolom a felhasznalo altal kivalasztott sort
        /// A sorbol kivalasztom az ID-t
        /// Az adatbazis konyv tablajabol kivalasztom azokat a rekordokat, ahol az ID es a sor ID-ja egyezik.
        /// A felhasznalo objektumnak ertekul adom a dataGrid megfelelo oszlopait
        /// Rogzitem a valtoztatasokat a kivalasztott elemen
        /// Visszajelzek a felhasznalonak
        /// Frissitem a dataGrid-et
        /// Ha hiba tortenik, lekezelem
        /// </summary>
        private void DataGridElemFrissitese()
        {
            try
            {
                AdatbazisOsztalyDataContext adatbazis = new AdatbazisOsztalyDataContext();
                KonyvSzerzo konyvSora = dataGridKonyv.SelectedItem as KonyvSzerzo;

                Konyv konyv = (from k in adatbazis.Konyvs
                               where k.ID == konyvSora.KonyvID
                               select k).Single();
                Szerzo szerzo = (from sz in adatbazis.Szerzos
                                 where sz.ID == konyvSora.SzerzoID
                                 select sz).Single();
                konyv.ISBN = konyvSora.Konyv.ISBN;
                konyv.KiadasiEv = konyvSora.Konyv.KiadasiEv;
                konyv.Kiado = konyvSora.Konyv.Kiado;
                konyv.Oldalszam = konyvSora.Konyv.Oldalszam;
                konyv.Fajlmeret = konyvSora.Konyv.Fajlmeret;
                konyv.Ar = konyvSora.Konyv.Ar;
                konyv.Mufaj = konyvSora.Konyv.Mufaj;
                konyv.Almufaj = konyvSora.Konyv.Almufaj;
                konyv.Nyelv = konyvSora.Konyv.Nyelv;
                konyv.Cim = konyvSora.Konyv.Cim;
                szerzo.KonyvISBN = konyvSora.Szerzo.KonyvISBN;
                szerzo.Szerzonev = konyvSora.Szerzo.Szerzonev;

                adatbazis.SubmitChanges();
                MessageBox.Show("A konyv sikeresen frissitve!");
                DataGridFeltoltese();
            }
            catch (SqlException)
            {
                MessageBox.Show("Ilyen ISBN szamon mar van termek bejegyezve, igy a frissites elvetesre kerul!", "HIBA!", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Letrehozom a DataContextet
        /// Eltarolom a felhasznalo altal kivalasztott sort
        /// A sorbol kivalasztom az ID-t
        /// Az adatbazis konyv tablajabol kivalasztom azokat a rekordokat, ahol az ID es a sor ID-ja egyezik.
        /// Torlom a kivalasztott elemet
        /// Elkuldom a valtozasokat az adatbazis szerver fele
        /// Visszajelzek a felhasznalonak
        /// Frissitem a dataGrid-et
        /// Ha hiba tortenik, lekezelem
        /// </summary>
        private void DataGridElemTorlese()
        {
            try
            {
                AdatbazisOsztalyDataContext adatbazis = new AdatbazisOsztalyDataContext();
                KonyvSzerzo konyvSora = dataGridKonyv.SelectedItem as KonyvSzerzo;

                var konyv = (from k in adatbazis.Konyvs
                             where k.ID == konyvSora.KonyvID
                             select k).Single();
                var szerzo = (from sz in adatbazis.Szerzos
                              where sz.ID == konyvSora.SzerzoID
                              select sz).Single();
                var konyvEsSzerzo = (from ksz in adatbazis.KonyvSzerzos
                                     where ksz.KonyvID == konyvSora.KonyvID &&
                                           ksz.SzerzoID == konyvSora.SzerzoID
                                     select ksz).Single();
                adatbazis.Konyvs.DeleteOnSubmit(konyv);
                adatbazis.Szerzos.DeleteOnSubmit(szerzo);
                adatbazis.SubmitChanges();
                MessageBox.Show("A konyv sikeresen torolve!");
                DataGridFeltoltese();
            }
            catch (Exception)
            {
                MessageBox.Show("A konyv mar felhasznalo(k)hoz tartozik, igy nem torolheto!", "Figyelem!", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Letrehozom a DataContext-et
        /// Letrehozok egy uj konyv objektumot
        /// Ertekul adom az objektumnak a beviteli mezok erteket
        /// Az uj rekordot beillesztem az adatbazisba
        /// Elkuldom a valtozasokat az adatbazis szerver fele
        /// Visszajelzek a felhasznalonak
        /// Frissitem a dataGrid-et
        /// Ha hiba tortenik, lekezelem
        /// </summary>
        private void DataGridElemHozzaadasa()
        {
            try
            {
                AdatbazisOsztalyDataContext adatbazis = new AdatbazisOsztalyDataContext();
                Konyv konyv = new Konyv();

                konyv.ISBN = textBoxISBN.Text;
                konyv.KiadasiEv = Convert.ToInt16(textBoxKiadasiEv.Text);
                konyv.Kiado = textBoxKiado.Text;
                konyv.Oldalszam = Convert.ToInt16(textBoxOldalszam.Text);
                konyv.Fajlmeret = Convert.ToInt32(textBoxFajlmeret.Text);
                konyv.Ar = Convert.ToInt32(textBoxAr.Text);
                konyv.Mufaj = textBoxMufaj.Text;
                konyv.Almufaj = textBoxAlmufaj.Text;
                konyv.Nyelv = textBoxNyelv.Text;
                konyv.Cim = textBoxCim.Text;

                adatbazis.Konyvs.InsertOnSubmit(konyv);

                Szerzo szerzo = new Szerzo();

                szerzo.KonyvISBN = konyv.ISBN;
                szerzo.Szerzonev = textBoxSzerzo.Text;

                adatbazis.Szerzos.InsertOnSubmit(szerzo);

                adatbazis.SubmitChanges();

                KonyvSzerzo konyvSzerzo = new KonyvSzerzo();

                konyvSzerzo.SzerzoID = szerzo.ID;
                konyvSzerzo.KonyvID = konyv.ID;
                
                adatbazis.KonyvSzerzos.InsertOnSubmit(konyvSzerzo);

                adatbazis.SubmitChanges();
                MessageBox.Show("A sor sikeresen hozzaadva!");
                DataGridFeltoltese();
            }
            catch (SqlException)
            {
                MessageBox.Show("Ilyen ISBN szamon mar van termek bejegyezve!", "HIBA!", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// dataGrid frissitese modositas utan
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonModositas_Click(object sender, RoutedEventArgs e)
        {
            DataGridElemFrissitese();
        }

        /// <summary>
        /// dataGrid elem torlese
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonTorles_Click(object sender, RoutedEventArgs e)
        {
            DataGridElemTorlese();
        }

        /// <summary>
        /// dataGrid elem hozzadasa
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonHozzaadas_Click(object sender, RoutedEventArgs e)
        {
            DataGridElemHozzaadasa();
        }

        private void menuItemSzerzo_Click(object sender, RoutedEventArgs e)
        {
            KonuvesboltAdminSzerzo konuvesboltAdminSzerzo = new KonuvesboltAdminSzerzo(ID);
            konuvesboltAdminSzerzo.Show();
            this.Close();
        }

        private void menuItemFelhasznalo_Click(object sender, RoutedEventArgs e)
        {
            KonuvesboltAdminFelhasznalo konuvesboltAdminFelhasznalo = new KonuvesboltAdminFelhasznalo(ID);
            konuvesboltAdminFelhasznalo.Show();
            this.Close();
        }

        private void buttonVisszaAdminFooldalra_Click(object sender, RoutedEventArgs e)
        {
            KonyvtarFoablak konyvesboltAdminFoablak = new KonyvtarFoablak(ID);
            konyvesboltAdminFoablak.Show();
            this.Close();
        }
    }
}
