using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SPReporter.Helpers.StaticValuesAndHelpers;

namespace SPReporter.DataModel.ReportModels
{
    public class FactoryVillageReportReportModel
    {
        public string? Area { get; set; }
        public double? CommitmentTonnageTotalArea { get; set; }
        public double? WithoutTareTotalArea => WeighBridges.Sum(x => x.WithoutTareTotalWeighBridge);
        public double? WithoutWastageTotalArea => WeighBridges.Sum(x => x.WithoutWastageTotalWeighBridge);
        public double? WastagePercentageArea => (1 - (WithoutWastageTotalArea / WithoutTareTotalArea)) * 100;
        public double? DigestionPercentageArea => WeighBridges.Average(x => x.DigestionPercentageWeightBridge);

        public List<FactoryVillageReportWeighBridgeModel> WeighBridges { get; set; }

    }

    public class FactoryVillageReportWeighBridgeModel
    {
        public string? WeighBridge { get; set; }
        public double? CommitmentTonnageTotalWeighBridge { get; set; }
        public double? WithoutTareTotalWeighBridge => Villages.Sum(x => x.WithoutTareTotal);
        public double? WithoutWastageTotalWeighBridge => Villages.Sum(x => x.WithoutWastageTotal);
        public double? WastagePercentageWeighBridge => (1- (WithoutWastageTotalWeighBridge/WithoutTareTotalWeighBridge)) * 100;
        public double? DigestionPercentageWeightBridge => Villages.Average(x=> x.DigestionPercentageAverage);

        public List<FactoryVillageReportVillageModel> Villages { get; set; }
    }

    public class FactoryVillageReportVillageModel
    {
        public string? Village { get; set; }
        public double? CommitmentTonnageTotalVillage { get; set; }
        public double? WithoutTareTotal { get; set; }
        public double? WithoutWastageTotal { get; set; }
        public double? WastagePercentage { get; set; }
        public double? DigestionPercentageAverage { get; set; }
    }

    public class CommitmentTonnageTotalModel
    {
        public CommitmentTonnageTotalTypes CommitmentTonnageTotalType { get; set; }
        public string? Area { get; set; }
        public string? WeighBridge { get; set; }
        public string? Village { get; set; }
        public double? CommitmentTonnageTotal { get; set; }
    }
}
