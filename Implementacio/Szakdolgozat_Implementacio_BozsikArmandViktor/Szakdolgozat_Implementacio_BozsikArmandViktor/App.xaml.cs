using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace Szakdolgozat_Implementacio_BozsikArmandViktor
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            // Pick the interface language before the first window is created.
            string language = UiLanguage.Resolve(
                e.Args,
                ConfigurationManager.AppSettings["UiLanguage"],
                CultureInfo.CurrentUICulture);
            CultureInfo uiCulture = new CultureInfo(language);
            Szakdolgozat_Implementacio_BozsikArmandViktor.Properties.Strings.Culture = uiCulture;
            Thread.CurrentThread.CurrentUICulture = uiCulture;
            CultureInfo.DefaultThreadCurrentUICulture = uiCulture;

            base.OnStartup(e);
        }
    }
}
