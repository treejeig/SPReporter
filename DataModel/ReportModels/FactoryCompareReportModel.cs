using OfficeOpenXml.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace SPReporter.DataModel.ReportModels
{
    public class FactoryCompareReportModel
    {
        [Description("TC Kimlik No")]
        public string? IdentityNo { get; set; }

        [Description("Grup-Sıra No")]
        public string? GroupNoOrderNo => $"{GroupNo}-{OrderNo}";

        [Description("Ad Soyad")]
        public string? NameSurname { get; set; }

        [Description("Kantar")]
        public string? WeighBridge { get; set; }

        [Description("Köy")]
        public string? Village { get; set; }

        [Description("Kota Ton")]
        public double? CommitmentTonnage { get; set; }

        [Description("Tesellüm Edilen")]
        public double? WithoutTareTotal { get; set; }

        [Description("Fire (%)")]
        public double? WastagePercentage { get; set; }

        [Description("Polar (%)")]
        public double? DigestionPercentageAverage { get; set; }

        [Description("Bedeli Ödenen")]
        public double? WithoutWastageTotal { get; set; }

        [Description("Ceza Sınırı Ton")]
        public double? PunishmentLimit { get; set; }

        [Description("Ceza Sınırına Kalan Ton")]
        public double? LeftToPunishmentLimit { get; set; }

        [EpplusIgnore]
        public int? GroupNo { get; set; }

        [EpplusIgnore]
        public int? OrderNo { get; set; }

    }
}
