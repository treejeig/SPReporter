using OfficeOpenXml.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SPReporter.DataModel.ReportModels
{
    public class MouseTotalFarmerReportModel
    {
        [Description("Grup-Sıra No")]
        public string? GroupNoOrderNo => $"{GroupNo}-{OrderNo}";

        [Description("Ad Soyad")]
        public string? NameSurname { get; set; }

        [Description("Araç Sayısı")]
        public int? TruckCount { get; set; }

        [Description("Kota Ton")]
        public double? CommitmentTonnage { get; set; }


        [Description("Tesellüm Edilen")]
        public double? WithoutTareTotal { get; set; }

        [Description("Bedeli Ödenen")]
        public double? WithoutWastageTotal { get; set; }

        [EpplusIgnore]
        public int? MouseNo { get; set; }

        [EpplusIgnore]
        public int? GroupNo { get; set; }

        [EpplusIgnore]
        public int? OrderNo { get; set; }

        [EpplusIgnore]
        public string? WeighBridgeName { get; set; }
        
    }
}
