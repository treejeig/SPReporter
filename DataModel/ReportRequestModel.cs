using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SPReporter.Helpers.StaticValuesAndHelpers;

namespace SPReporter.DataModel
{
    public class ReportRequestModel
    {
        public string? GroupNoOrderNoMouseNoWeighBridgeOrderIdentityNo { get; set; }
        public int? WeighBridgeOrder { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IncludeDates { get; set; }
        public bool IncludeWeighBridge { get; set; }
        public ReportFormats ReportFormat { get; set; }
        public bool IncludeHasDamageReport { get; set; }
        public bool IncludeIdentityNo { get; set; }

    }
}
