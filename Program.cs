namespace SPReporter
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            // Program Türkçe verilerle çalışıyor: sayı/tarih biçimleri, raporlardaki gösterim ve büyük/küçük harf dönüşümleri
            // bilgisayarın bölge ayarı ne olursa olsun Türkçe kurallarla yapılsın.
            var turkishCulture = new System.Globalization.CultureInfo("tr-TR");
            System.Globalization.CultureInfo.DefaultThreadCurrentCulture = turkishCulture;
            System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = turkishCulture;
            System.Globalization.CultureInfo.CurrentCulture = turkishCulture;
            System.Globalization.CultureInfo.CurrentUICulture = turkishCulture;

            ApplicationConfiguration.Initialize();
            Application.Run(new Login());
        }
    }
}