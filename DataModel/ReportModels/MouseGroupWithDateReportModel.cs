using OfficeOpenXml.Attributes;
using System.ComponentModel;

namespace SPReporter.DataModel.ReportModels
{
    public class MouseGroupWithDateReportModel
    {
        [Description("Maus No")]
        public int? MouseNo { get; set; }

        [Description("Tesellüm Ton")]
        public double? WithoutTareTotal { get; set; }

        [Description("Bedeli Ödenen Ton")]
        public double? WithoutWastageTotal { get; set; }

        [Description("Araç Sayısı")]
        public int? TruckCount { get; set; }

        [EpplusIgnore]
        public string? WeighBridge { get; set; }
    }
}
