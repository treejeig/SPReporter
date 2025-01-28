using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SPReporter.Helpers.StaticValuesAndHelpers;

namespace SPReporter.DataModel
{
    public class ReportDataExcelModel
    {
        public string? ReceiptNo { get; set; }

        public string? PlateNo { get; set; }

        public string? Factory { get; set; }

        public string? Area { get; set; }

        public string? WeighBridge { get; set; }

        public string? Village { get; set; }

        public int? GroupNo { get; set; }

        public int? OrderNo { get; set; }

        public string? NameSurname { get; set; }

        public DateTime? EntryDate { get; set; }

        public DateTime? ExitDate { get; set; }

        public double? WithTare { get; set; }

        public double? Tare { get; set; }

        public double? WithoutTare { get; set; }

        public double? WastagePercentage { get; set; }

        public double? WithoutWastage { get; set; }

        public double? DigestionPercentage { get; set; }

        public string? UnloadingType { get; set; }

        public string? UnloadingPlace { get; set; }

        public int? MouseNo { get; set; }

        public string? Correction { get; set; }

        public double? MultipleTare { get; set; }

        public string? Barcode { get; set; }

        public double? Price { get; set; }

        public double? PriceTotal { get; set; }

        public string? GroupNoOrderNo => $"{GroupNo}-{OrderNo}";

        public string? ExitDateTimeOnReport => ExitDate?.ToString(_customDateTimeFormatOnReport);
    }
}
