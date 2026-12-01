using static SPReporter.Helpers.StaticValuesAndHelpers;

namespace SPReporter.DataModel
{
    public class FarmerDataReportDataMappingModel
    {
        public string? FarmerDataValue { get; set; }
        public string? ReportDataValue { get; set; }
        public MappingTypes MappingType { get; set; }
    }
}
