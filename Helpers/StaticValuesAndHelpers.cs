using SPReporter.DataModel;

namespace SPReporter.Helpers
{
    public static class StaticValuesAndHelpers
    {
        public static string _loginInformationUserNameOrPasswordEmptyText = "Lütfen Kullanıcı Adı ve Şifre alanlarını doldurunuz.";
        public static string _loginInformationLoginSuccessText = "Giriş onaylandı. Yönlendiriliyorsunuz.";
        public static string _loginInformationLoginFailedText = "Kullanıcı Adı ve/veya Şifre hatalı.";
        public static string _mainLabelText = "Lütfen yapmak istediğiniz işlemi seçiniz.";
        public static string _fileLastUpdateDateText = "Son Güncelleme: ";
        public static string _groupNoOrderNoLabelText = "Grup No - Sıra No Giriniz:";
        public static string _mouseNoOptionalWeighBridgeNoLabelText = "Maus No Giriniz (-Kantar No Opsiyonel):";
        public static string _groupNoLabelText = "Grup No Giriniz:";
        public static string _optionalWeighBridgeNoLabelText = "Kantar No Giriniz (Opsiyonel):";
        public static string _optionalIdentityNoLabelText = "TC Kimlik No Giriniz (Opsiyonel):";
        public static string _includeDatesCheckBoxText = "Tarih Filtresini Dahil Et";
        public static string _includeHasDamageReportCheckBoxText = "Hasar Tespit Raporluları Dahil Et";
        public static string _pdfReportsPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + "/SPRaporları/PDF";
        public static string _excelReportsPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + "/SPRaporları/Excel";
        public static string _customDateTimeFormatOnScreen = "yyyy-MM-dd HH:mm:ss";
        public static string _customDateTimeFormatOnReport = "dd.MM.yyyy HH:mm";

        // Ceza sınırı: taahhüt tonajının bu oranı kadar teslimat yapılmazsa ceza uygulanır.
        // C# hesaplamaları ve SQL sorguları bu tek değeri kullanır.
        public const double _punishmentLimitRate = 0.9;


        public enum ReportTypes
        {
            PersonalizedReport,
            MouseGroupWithDateReport,
            MouseSpecificReport,
            MouseTotalFarmerReport,
            FactoryGroupNoReport,
            FactoryVillageReport,
            DidNotDeliveredFarmersReport,
            FilledPunishmentLimitFarmersReport,
            DidNotFilledPunishmentLimitFarmersReport,
            FilledCommitmentTonnageFarmersReport,
            HasDamageReportFarmersReport,
            FactoryCompareReport
        } 

        public enum ReportFormats
        {
            PDF,
            Excel
        }

        public enum CommitmentTonnageTotalTypes
        {
            Area,
            WeighBridge,
            Village
        }

        public enum MappingTypes
        {
            None,
            WeighBridge,
            Village
        }

        public static List<ReportTypeModel> _reportTypes = new List<ReportTypeModel>()
        {
            new ReportTypeModel{ ReportName = "Kişiye Özel", ReportValue = ReportTypes.PersonalizedReport },
            new ReportTypeModel{ ReportName = "Maus Grup - Tarihli", ReportValue = ReportTypes.MouseGroupWithDateReport },
            new ReportTypeModel{ ReportName = "Maus Özel", ReportValue = ReportTypes.MouseSpecificReport },
            new ReportTypeModel{ ReportName = "Maus Toplam Kişi", ReportValue = ReportTypes.MouseTotalFarmerReport },
            new ReportTypeModel{ ReportName = "Fabrika - Grup No", ReportValue = ReportTypes.FactoryGroupNoReport },
            new ReportTypeModel{ ReportName = "Fabrika - Köy", ReportValue = ReportTypes.FactoryVillageReport },
            new ReportTypeModel{ ReportName = "Tesellüm Yapmayan Çiftçiler", ReportValue = ReportTypes.DidNotDeliveredFarmersReport },
            new ReportTypeModel{ ReportName = "Ceza Sınırını Dolduran Çiftçiler", ReportValue = ReportTypes.FilledPunishmentLimitFarmersReport },
            new ReportTypeModel{ ReportName = "Ceza Sınırını Doldurmayan Çiftçiler", ReportValue = ReportTypes.DidNotFilledPunishmentLimitFarmersReport },
            new ReportTypeModel{ ReportName = "Kotasını Geçen Çiftçiler", ReportValue = ReportTypes.FilledCommitmentTonnageFarmersReport },
            new ReportTypeModel{ ReportName = "Hasar Tespit Raporu Olan Çiftçiler", ReportValue = ReportTypes.HasDamageReportFarmersReport },
            new ReportTypeModel{ ReportName = "Fabrika Karşılaştırması", ReportValue = ReportTypes.FactoryCompareReport },
        };

        public static bool StringsAreSame(string? textToCompareOne, string? textToCompareTwo)
        {
            return string.Equals(NormalizeForCompare(textToCompareOne), NormalizeForCompare(textToCompareTwo));
        }

        private static readonly System.Globalization.CultureInfo _turkishCulture = new System.Globalization.CultureInfo("tr-TR");

        // Boşlukları atar, Türkçe kurallarla küçültür ve ı/i farkını yok sayar.
        // Böylece "KARAPINAR", "Karapınar" ve "Karapinar" aynı kabul edilir; sonuç bilgisayarın dil ayarına bağlı değildir.
        private static string? NormalizeForCompare(string? text)
        {
            return text?.Replace(" ", "").Trim().ToLower(_turkishCulture).Replace('ı', 'i');
        }
    }
}
