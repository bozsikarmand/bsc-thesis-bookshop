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
    /// Interaction logic for KonyvesboltRegisztracio.xaml
    /// </summary>
    public partial class KonyvesboltRegisztracio : Window
    {
        public KonyvesboltRegisztracio()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Visszalepes a fooldalra
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonVisszaAFooldalra_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }

        private void buttonFelhasznaloLetrehozasa_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                AdatbazisOsztalyDataContext adatbazis = new AdatbazisOsztalyDataContext();
                Felhasznalo felhasznalo = new Felhasznalo();

                felhasznalo.Vezeteknev = textBoxVezeteknev.Text;
                felhasznalo.Keresztnev = textBoxKeresztnev.Text;
                felhasznalo.Utonev = textBoxUtonev.Text;
                felhasznalo.FelhNev = textBoxFelhNev.Text;
                felhasznalo.SzulDatum = DateTime.ParseExact(textBoxSzulDatum.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture); // !
                felhasznalo.Email = textBoxEmail.Text;
                felhasznalo.Tel = textBoxTel.Text;
                felhasznalo.Hirlevel = Convert.ToBoolean(textBoxHirlevel.Text); // !
                felhasznalo.Jelszo = passwordBoxJelszo.Password.ToString();
                // yyyy-mm-dd
                felhasznalo.Nevnap = DateTime.ParseExact(textBoxNevnap.Text, "MM-dd", CultureInfo.InvariantCulture); // !
                felhasznalo.Varos = textBoxVaros.Text;
                felhasznalo.Utca = textBoxUtca.Text;
                felhasznalo.Hazszam = Convert.ToInt32(textBoxHazszam.Text);
                felhasznalo.ErdeklodesiKorID = Convert.ToInt32(textBoxErdeklodesiKorID.Text);
                felhasznalo.JogID = 2;

                adatbazis.Felhasznalos.InsertOnSubmit(felhasznalo);
                adatbazis.SubmitChanges();
                MessageBox.Show("On sikeresen regisztralt rendszerunkben! Automatikusan visszairanyitjuk a kezdo oldalra ahol belephet az adataival!");

                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("HIBA!", "HIBA!", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void textBoxVezeteknev_GotFocus(object sender, RoutedEventArgs e)
        {
            textBoxVezeteknev.Text = "";
        }

        private void textBoxVezeteknev_LostFocus(object sender, RoutedEventArgs e)
        {
            textBoxVezeteknev.Text = "Vezeteknev";
        }
    }
}
