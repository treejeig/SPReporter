using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
