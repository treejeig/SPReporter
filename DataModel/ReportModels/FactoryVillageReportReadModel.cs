using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SPReporter.DataModel.ReportModels
{
    public class FactoryVillageReportReadModel
    {
        public string? Area { get; set; }
        public string? WeighBridge { get; set; }
        public string? Village { get; set; }
        public double? WithoutTareTotal { get; set; }
        public double? WithoutWastageTotal { get; set; }
        public double? WastagePercentage { get; set; }
        public double? DigestionPercentageAverage { get; set; }
    }
}
