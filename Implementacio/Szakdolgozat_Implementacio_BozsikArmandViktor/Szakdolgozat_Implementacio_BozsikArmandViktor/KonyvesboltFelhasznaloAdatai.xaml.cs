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
    /// Interaction logic for KonyvesboltFelhasznaloAdatai.xaml
    /// </summary>
    public partial class KonyvesboltFelhasznaloAdatai : Window
    {
        private int ID;
        public KonyvesboltFelhasznaloAdatai(int ID)
        {
            this.ID = ID;
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            AdatbazisOsztalyDataContext adatbazis = new AdatbazisOsztalyDataContext();
            var felhasznaloAdatai = (from f in adatbazis.Felhasznalos
                                      where f.ID == ID
                                      select f).Single();

            textBoxVezeteknev.Text = felhasznaloAdatai.Vezeteknev;
            textBoxKeresztnev.Text = felhasznaloAdatai.Keresztnev;
            textBoxUtonev.Text = felhasznaloAdatai.Utonev;
            textBoxFelhNev.Text = felhasznaloAdatai.FelhNev;
            textBoxSzulDatum.Text = felhasznaloAdatai.SzulDatum.ToString("yyyy-MM-dd");
            textBoxEmail.Text = felhasznaloAdatai.Email;
            textBoxTel.Text = felhasznaloAdatai.Tel;
            textBoxHirlevel.Text = felhasznaloAdatai.Hirlevel.ToString();
            passwordBoxJelszo.Password = felhasznaloAdatai.Jelszo;
            textBoxNevnap.Text = felhasznaloAdatai.Nevnap.ToString("MM-dd");
            textBoxVaros.Text = felhasznaloAdatai.Varos;
            textBoxUtca.Text = felhasznaloAdatai.Utca;
            textBoxHazszam.Text = Convert.ToString(felhasznaloAdatai.Hazszam);
            textBoxErdeklodesiKorID.Text = Convert.ToString(felhasznaloAdatai.ErdeklodesiKorID);
        }

        private void buttonFelhasznaloAdatokModositasa_Click(object sender, RoutedEventArgs e)
        {
            AdatbazisOsztalyDataContext adatbazis = new AdatbazisOsztalyDataContext();
            var felhasznaloAdatai = (from f in adatbazis.Felhasznalos
                                     where f.ID == ID
                                     select f).Single();

            felhasznaloAdatai.Vezeteknev = textBoxVezeteknev.Text;
            felhasznaloAdatai.Keresztnev = textBoxKeresztnev.Text;
            felhasznaloAdatai.Utonev = textBoxUtonev.Text;
            felhasznaloAdatai.FelhNev = textBoxFelhNev.Text;
            felhasznaloAdatai.SzulDatum = DateTime.ParseExact(textBoxSzulDatum.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            felhasznaloAdatai.Email = textBoxEmail.Text;
            felhasznaloAdatai.Tel = textBoxTel.Text;
            felhasznaloAdatai.Hirlevel = Convert.ToBoolean(textBoxHirlevel.Text);
            felhasznaloAdatai.Jelszo = passwordBoxJelszo.Password.ToString();
            felhasznaloAdatai.Nevnap = DateTime.ParseExact(textBoxNevnap.Text, "MM-dd", CultureInfo.InvariantCulture);
            felhasznaloAdatai.Varos = textBoxVaros.Text;
            felhasznaloAdatai.Utca = textBoxUtca.Text;
            felhasznaloAdatai.Hazszam = Convert.ToInt32(textBoxHazszam.Text);
            felhasznaloAdatai.ErdeklodesiKorID = Convert.ToInt32(textBoxErdeklodesiKorID.Text);

            adatbazis.SubmitChanges();
            MessageBox.Show("Adatait sikeresen frissitettuk!", "Adatait sikeresen frissitettuk!", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void buttonVisszaFelhasznaloFooldalra_Click(object sender, RoutedEventArgs e)
        {
            KonyvesboltFelhasznaloFoablak konyvesboltFelhasznaloFoablak = new KonyvesboltFelhasznaloFoablak(ID);
            konyvesboltFelhasznaloFoablak.Show();
            this.Close();
        }
    }
}
