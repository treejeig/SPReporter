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
    public class FilledCommitmentTonnageFarmersReportModel
    {
        [Description("Grup-Sıra No")]
        public string? GroupNoOrderNo => $"{GroupNo}-{OrderNo}";

        [Description("Kantar")]
        public string? WeighBridge { get; set; }

        [Description("Köy")]
        public string? Village { get; set; }

        [Description("Ad Soyad")]
        public string? NameSurname { get; set; }

        [Description("Kota Ton")]
        public double? CommitmentTonnage { get; set; }

        [Description("Firesiz Toplam Ton")]
        public double? WithoutWastageTotal { get; set; }

        [Description("Kota Fazlası Ton")]
        public double? AboveCommitmentTonnage => WithoutWastageTotal - CommitmentTonnage;

        [EpplusIgnore]
        public int? GroupNo { get; set; }

        [EpplusIgnore]
        public int? OrderNo { get; set; }
    }
}
