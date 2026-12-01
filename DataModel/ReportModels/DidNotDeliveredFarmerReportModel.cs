using OfficeOpenXml.Attributes;
using System.ComponentModel;

namespace SPReporter.DataModel.ReportModels
{
    public class DidNotDeliveredFarmerReportModel
    {
        [Description("Kantar")]
        public string? WeighBridge { get; set; }

        [Description("Köy")]
        public string? Village { get; set; }

        [Description("Grup-Sıra No")]
        public string? GroupNoOrderNo => $"{(HasDamageReport ? "*" : string.Empty)}{GroupNo}-{OrderNo}";

        [Description("Ad Soyad")]
        public string? NameSurname { get; set; }

        [Description("Kota Ton")]
        public double? CommitmentTonnage { get; set; }

        [EpplusIgnore]
        public int? GroupNo { get; set; }

        [EpplusIgnore]
        public int? OrderNo { get; set; }

        [EpplusIgnore]
        public bool HasDamageReport { get; set; }
    }
}
