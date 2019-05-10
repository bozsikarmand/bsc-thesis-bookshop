using System;
using System.Collections.Generic;
using System.Globalization;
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
    /// Interaction logic for KonuvesboltAdminFelhasznalo.xaml
    /// </summary>
    public partial class KonuvesboltAdminFelhasznalo : Window
    {
        private int ID;
        public KonuvesboltAdminFelhasznalo(int ID)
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
            var felhasznalo = (from f in adatbazis.Felhasznalos select f);
            dataGridFelhasznalo.ItemsSource = felhasznalo;
        }

        /// <summary>
        /// Letrehozom a DataContextet
        /// Eltarolom a felhasznalo altal kivalasztott sort
        /// A sorbol kivalasztom az ID-t
        /// Az adatbazis felhasznalo tablajabol kivalasztom azokat a rekordokat, ahol az ID es a sor ID-ja egyezik.
        /// A felhasznalo objektumnak ertekul adom a dataGrid megfelelo oszlopait
        /// Rogzitem a valtoztatasokat a kivalasztott elemen
        /// Visszajelzek a felhasznalonak
        /// Frissitem a dataGrid-et
        /// Ha hiba tortenik, lekezelem
        /// </summary>
        private void DataGridFrissitese()
        {
            try
            {
                AdatbazisOsztalyDataContext adatbazis = new AdatbazisOsztalyDataContext();
                Felhasznalo felhasznaloSora = dataGridFelhasznalo.SelectedItem as Felhasznalo;

                var id = felhasznaloSora.ID;
                Felhasznalo felhasznalo = (from f in adatbazis.Felhasznalos
                                           where f.ID == felhasznaloSora.ID
                                           select f).Single();
                felhasznalo.Vezeteknev = felhasznaloSora.Vezeteknev;
                felhasznalo.Keresztnev = felhasznaloSora.Keresztnev;
                felhasznalo.Utonev = felhasznaloSora.Utonev;
                felhasznalo.FelhNev = felhasznaloSora.FelhNev;
                felhasznalo.SzulDatum = felhasznaloSora.SzulDatum;
                felhasznalo.Email = felhasznaloSora.Email;
                felhasznalo.Tel = felhasznaloSora.Tel;
                felhasznalo.Hirlevel = felhasznaloSora.Hirlevel;
                felhasznalo.Jelszo = felhasznaloSora.Jelszo;
                felhasznalo.Nevnap = felhasznaloSora.Nevnap;
                felhasznalo.Varos = felhasznaloSora.Varos;
                felhasznalo.Utca = felhasznaloSora.Utca;
                felhasznalo.Hazszam = felhasznaloSora.Hazszam;
                felhasznalo.ErdeklodesiKorID = felhasznaloSora.ErdeklodesiKorID;
                felhasznalo.JogID = felhasznaloSora.JogID;

                adatbazis.SubmitChanges();
                MessageBox.Show("A felhasznalo sikeresen frissitve!");
                DataGridFeltoltese();
            }
            catch (Exception ex)
            {
                MessageBox.Show("HIBA!", "HIBA!", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Letrehozom a DataContextet
        /// Eltarolom a felhasznalo altal kivalasztott sort
        /// A sorbol kivalasztom az ID-t
        /// Az adatbazis felhasznalo tablajabol kivalasztom azokat a rekordokat, ahol az ID es a sor ID-ja egyezik.
        /// Torlom a kivalasztott elemet
        /// Elkuldom a valtozasokat az adatbazis szerver fele
        /// Visszajelzek a felhasznalonak
        /// Frissitem a dataGrid-et
        /// Ha hiba tortenik, lekezelem (pl. mar vasarlast vegrehajtott felhasznalot nem torolhetek!)
        /// </summary>
        private void DataGridElemTorlese()
        {
            try
            {
                AdatbazisOsztalyDataContext adatbazis = new AdatbazisOsztalyDataContext();
                Felhasznalo felhasznaloSora = dataGridFelhasznalo.SelectedItem as Felhasznalo;

                var felhasznalo = (from f in adatbazis.Felhasznalos
                                   where f.ID == felhasznaloSora.ID
                                   select f).Single();
                adatbazis.Felhasznalos.DeleteOnSubmit(felhasznalo);
                adatbazis.SubmitChanges();
                MessageBox.Show("A felhasznalo sikeresen torolve!");
                DataGridFeltoltese();
            }
            catch (Exception ex)
            {
                MessageBox.Show("A felhasznalo mar vasarolt!", "Nem torolheto esetleges kesobbi vevopanasz miatt!", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// dataGrid frissitese modositas utan
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonModositas_Click(object sender, RoutedEventArgs e)
        {
            DataGridFrissitese();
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
        /// Letrehozom a DataContext-et
        /// Letrehozok egy uj felhasznalo objektumot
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
                Felhasznalo felhasznalo = new Felhasznalo();

                bool helyesAJelszo = true;

                var felhasznaloiNev = (from f
                                       in adatbazis.Felhasznalos
                                       where f.FelhNev == textBoxFelhNev.Text
                                       select f.FelhNev).SingleOrDefault();

                bool egyezikAFelhasznaloiNev = false;

                if (passwordBoxJelszo.Password != passwordBoxJelszoMegint.Password)
                {
                    helyesAJelszo = false;
                    MessageBox.Show("A megadott jelszavak nem egyeznek!", "A jelszavak nem megfeleloek!", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                if (passwordBoxJelszo.Password.Length < 16)
                {
                    helyesAJelszo = false;
                    MessageBox.Show("A megadott uj jelszo kevesebb mint 16 karakter!", "Az uj jelszo nem megfelelo!", MessageBoxButton.OK, MessageBoxImage.Error);

                }
                if (passwordBoxJelszoMegint.Password.Length < 16)
                {
                    helyesAJelszo = false;
                    MessageBox.Show("A megadott uj jelszo megerositese nem sikeres, mivel kevesebb mint 16 karakter!", "Az uj jelszo megerositese nem megfelelo!", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                if (!passwordBoxJelszo.Password.Any(char.IsUpper))
                {
                    helyesAJelszo = false;
                    MessageBox.Show("A megadott uj jelszo nem tartalmaz nagybetut! (pl. A, B, C, D, E, F, G, H)", "Az uj jelszo megerositese nem megfelelo!", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                if (!passwordBoxJelszo.Password.Any(char.IsDigit))
                {
                    helyesAJelszo = false;
                    MessageBox.Show("A megadott uj jelszo nem tartalmaz szamot! (pl. 1, 2, 3, 4, 5, 6, 7, 8)", "Az uj jelszo megerositese nem megfelelo!", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                if (felhasznaloiNev == null)
                {
                    egyezikAFelhasznaloiNev = false;

                    if (helyesAJelszo == false)
                    {
                        passwordBoxJelszo.Password = "";
                        passwordBoxJelszoMegint.Password = "";
                    }
                    else
                    {
                        try
                        {
                            felhasznalo.Vezeteknev = textBoxVezeteknev.Text;
                            felhasznalo.Keresztnev = textBoxKeresztnev.Text;
                            felhasznalo.Utonev = textBoxUtonev.Text;
                            felhasznalo.FelhNev = textBoxFelhNev.Text;
                            felhasznalo.SzulDatum = DateTime.ParseExact(textBoxSzulDatum.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture); // !
                            felhasznalo.Email = textBoxEmail.Text;
                            felhasznalo.Tel = textBoxTel.Text;
                            felhasznalo.Hirlevel = Convert.ToBoolean(textBoxHirlevel.Text); // !
                            felhasznalo.Jelszo = BCrypt.Net.BCrypt.EnhancedHashPassword(passwordBoxJelszo.Password);
                            felhasznalo.Nevnap = DateTime.ParseExact(textBoxNevnap.Text, "MM-dd", CultureInfo.InvariantCulture); // !
                            felhasznalo.Varos = textBoxVaros.Text;
                            felhasznalo.Utca = textBoxUtca.Text;
                            felhasznalo.Hazszam = Convert.ToInt32(textBoxHazszam.Text);
                            felhasznalo.ErdeklodesiKorID = Convert.ToInt32(textBoxErdeklodesiKorID.Text);
                            felhasznalo.JogID = 1;

                            adatbazis.Felhasznalos.InsertOnSubmit(felhasznalo);
                            adatbazis.SubmitChanges();
                            MessageBox.Show("Az uj adminisztrator sikeresen felvetelre kerult a rendszerbe!");
                            DataGridFeltoltese();
                        }
                        catch 
                        {
                            MessageBox.Show("Az adminisztrator regisztracioja kozben hiba(ka)t eszleltunk! Kerem tekintse at es javitsa a munkavallalo adatait, majd probalja ujra az urlap elkuldeset!", "Tajekoztatas", MessageBoxButton.OK, MessageBoxImage.Stop);
                        }
                    }
                }
                else if (felhasznaloiNev.Equals(textBoxFelhNev.Text))
                {
                    egyezikAFelhasznaloiNev = true;
                    if (egyezikAFelhasznaloiNev)
                    {
                        MessageBox.Show("A kivant felhasznalonevvel mar regisztraltak rendszerunkbe!", "A valasztott felhasznalonev nem megfelelo!", MessageBoxButton.OK, MessageBoxImage.Error);
                        textBoxFelhNev.Text = "";
                    }
                    if (helyesAJelszo == false)
                    {
                        passwordBoxJelszo.Password = "";
                        passwordBoxJelszoMegint.Password = "";
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Helytelen adat!", "HIBA!", MessageBoxButton.OK, MessageBoxImage.Error);
            }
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

        private void menuItemKonyv_Checked(object sender, RoutedEventArgs e)
        {

        }

        private void menuItemKonyv_Click(object sender, RoutedEventArgs e)
        {
            KonyvesboltAdminKonyv konyvesboltAdminKonyv = new KonyvesboltAdminKonyv(ID);
            konyvesboltAdminKonyv.Show();
            this.Close();
        }

        private void menuItemSzerzo_Click(object sender, RoutedEventArgs e)
        {
            KonuvesboltAdminSzerzo konuvesboltAdminSzerzo = new KonuvesboltAdminSzerzo(ID);
            konuvesboltAdminSzerzo.Show();
            this.Close();
        }

        private void textBoxVezeteknev_GotFocus(object sender, RoutedEventArgs e)
        {

        }

        private void textBoxVezeteknev_LostFocus(object sender, RoutedEventArgs e)
        {

        }

        private void textBoxKeresztnev_GotFocus(object sender, RoutedEventArgs e)
        {

        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

        }

        private void dataGridFelhasznalo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            AdatbazisOsztalyDataContext adatbazis = new AdatbazisOsztalyDataContext();
            Felhasznalo felhasznaloSora = dataGridFelhasznalo.SelectedItem as Felhasznalo;

            var felhasznalo = (from f in adatbazis.Felhasznalos
                               where f.ID == felhasznaloSora.ID
                               select f).Single();

            var felhasznaloVasarlasai = (from FelhasznaloKonyvs in adatbazis.FelhasznaloKonyvs
                                         from Felhasznalos in adatbazis.Felhasznalos
                                         where
                                         FelhasznaloKonyvs.FelhasznaloID == felhasznalo.ID
                                         select new
                                         {
                                             FelhasznaloKonyvs.Konyv.Cim,
                                             FelhasznaloKonyvs.Konyv.Ar
                                         }).Distinct();

            dataGridFelhasznaloVasarlasai.ItemsSource = felhasznaloVasarlasai;

            var felhasznaloSzamlai = from Szamlas in adatbazis.Szamlas
                                     where
                                     Szamlas.KonyvID == Szamlas.FelhasznaloKonyv.KonyvID &&
                                     Szamlas.FelhasznaloKonyv.Felhasznalo.ID == 73
                                     select new
                                     {
                                         Szamlas.ID,
                                         Szamlas.Tartalom
                                     };
            dataGridFelhasznaloSzamlai.ItemsSource = felhasznaloSzamlai;
        }

        private void buttonVisszaAdminFooldalra_Click(object sender, RoutedEventArgs e)
        {
            KonyvtarFoablak konyvesboltAdminFoablak = new KonyvtarFoablak(ID);
            konyvesboltAdminFoablak.Show();
            this.Close();
        }
    }
}
