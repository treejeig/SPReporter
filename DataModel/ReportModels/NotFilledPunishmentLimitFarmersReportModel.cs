using OfficeOpenXml.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SPReporter.DataModel.ReportModels
{
    public class NotFilledPunishmentLimitFarmersReportModel
    {
        [Description("Grup-Sıra No")]
        public string? GroupNoOrderNo => $"{(HasReportData ? "*" : string.Empty)}{GroupNo}-{OrderNo}";

        [Description("Kantar")]
        public string? WeighBridge { get; set; }

        [Description("Köy")]
        public string? Village { get; set; }

        [Description("Ad Soyad")]
        public string? NameSurname { get; set; }

        [Description("Kota Ton")]
        public double? CommitmentTonnage { get; set; }

        [Description("Ceza Sınırı Ton")]
        public double? PunishmentLimit { get; set; }

        [Description("Firesiz Toplam Ton")]
        public double? WithoutWastageTotal { get; set; }

        [Description("Ceza Sınırına Kalan Ton")]
        public double? LeftToPunishmentLimit => PunishmentLimit - WithoutWastageTotal;

        [EpplusIgnore]
        public int? GroupNo { get; set; }

        [EpplusIgnore]
        public int? OrderNo { get; set; }

        public bool HasReportData { get; set; }
    }
}
