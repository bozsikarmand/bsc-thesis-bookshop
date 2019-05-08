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
using BCrypt.Net;

namespace Szakdolgozat_Implementacio_BozsikArmandViktor
{
    /// <summary>
    /// Interaction logic for KonyvesboltJelszoModositasa.xaml
    /// </summary>
    public partial class KonyvesboltJelszoModositasa : Window
    {
        private int ID;
        public KonyvesboltJelszoModositasa(int ID)
        {
            this.ID = ID;
            InitializeComponent();
        }

        private void buttonJelszoModositasa_Click(object sender, RoutedEventArgs e)
        {
            AdatbazisOsztalyDataContext adatbazis = new AdatbazisOsztalyDataContext();
            var felhasznaloAdatai = (from f in adatbazis.Felhasznalos
                                     where f.ID == ID
                                     select f).Single();

            var felhasznaloJelenlegiJelszo = felhasznaloAdatai.Jelszo;

            if (passwordBoxUjJelszo.Password.ToString() != passwordBoxUjJelszoMegint.Password.ToString())
            {
                MessageBox.Show("A megadott jelszavak nem egyeznek!", "A jelszavak nem megfeleloek!", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                var felhasznaloUjJelszo = passwordBoxJelszo.Password;
                var felhasznaloUjJelszoHash = BCrypt.Net.BCrypt.EnhancedHashPassword(felhasznaloUjJelszo);

                KonyvesboltFelhasznaloAdatai konyvesboltFelhasznaloAdatai = new KonyvesboltFelhasznaloAdatai(ID, felhasznaloUjJelszoHash);
                konyvesboltFelhasznaloAdatai.Show();
                this.Close();
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            AdatbazisOsztalyDataContext adatbazis = new AdatbazisOsztalyDataContext();
            var felhasznaloAdatai = (from f in adatbazis.Felhasznalos
                                     where f.ID == ID
                                     select f).Single();

            passwordBoxJelszo.Password = felhasznaloAdatai.Jelszo;
        }
    }
}
