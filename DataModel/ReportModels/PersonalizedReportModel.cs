using OfficeOpenXml.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SPReporter.Helpers.StaticValuesAndHelpers;

namespace SPReporter.DataModel.ReportModels
{
    public class PersonalizedReportModel
    {
        [Description("Çıkış Tarihi")]
        public string? ExitDateTimeOnReport => ExitDate?.ToString(_customDateTimeFormatOnReport);

        [Description("Fiş No")]
        public string? ReceiptNo { get; set; }

        [Description("Plaka")]
        public string? PlateNo { get; set; }

        [Description("Grup-Sıra No")]
        public string? GroupNoOrderNo => $"{GroupNo}-{OrderNo}";

        [Description("Ad Soyad")]
        public string? NameSurname { get; set; }

        [Description("Fire (%)")]
        public double? WastagePercentage { get; set; }

        [Description("Digestion (%)")]
        public double? DigestionPercentage { get; set; }

        [Description("Darasız")]
        public double? WithoutTare { get; set; }

        [Description("Firesiz")]
        public double? WithoutWastage { get; set; }

        [Description("Fiyatı")]
        public double? Price { get; set; }

        [Description("Ödenecek Tutar")]
        public double? PriceTotal { get; set; }

        [EpplusIgnore]
        public DateTime? ExitDate { get; set; }

        [EpplusIgnore]
        public int? GroupNo { get; set; }

        [EpplusIgnore]
        public int? OrderNo { get; set; }

    }
}
