using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SPReporter.Helpers.StaticValuesAndHelpers;

namespace SPReporter.DataModel
{
    public class ReportTypeModel
    {
        public string? ReportName { get; set; }
        public ReportTypes ReportValue { get; set; }
    }
}
