using OfficeOpenXml.Attributes;
using System.ComponentModel;

namespace SPReporter.DataModel.ReportModels
{
    public class FactoryGroupNoReportModel
    {
        [Description("Sıra No")]
        public int? OrderNo { get; set; }

        [Description("Ad Soyad")]
        public string? NameSurname { get; set; }

        [Description("Kota Ton")]
        public double? CommitmentTonnage { get; set; }

        [Description("Tesellüm Ton")]
        public double? WithoutTareTotal { get; set; }

        [Description("Bedeli Ödenen Ton")]
        public double? WithoutWastageTotal { get; set; }

        [EpplusIgnore]
        public int? GroupNo { get; set; }

        [EpplusIgnore]
        public string? WeighBridge { get; set; }

        [EpplusIgnore]
        public string? Village { get; set; }
    }
}
