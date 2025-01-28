using SPReporter.DataAccess;
using SPReporter.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SPReporter.Helpers
{
    public class ReportDataUpdater(List<ReportDataExcelModel> reportData)
    {
        public List<ReportDataExcelModel> _reportData { get; set; } = reportData;
        ReportDataController _reportDataController = new ReportDataController();
        HomeFormController _homeFormController = new HomeFormController();

        public void UpdateReportData()
        {
            if (!HasReportDataRecord() || UpdateIsLatestFlag())
            {
                if (_reportDataController.BulkInsert(_reportData, 0))
                {
                    _reportDataController.DeleteWithCondition("is_latest = 0");
                    _homeFormController.UpdateFileLastUpdateDate("excel_file");
                }
            }
        }


        private bool UpdateIsLatestFlag()
        {
            return _reportDataController.UpdateIsLatestFlag();
        }

        private bool HasReportDataRecord()
        {
            return _reportDataController.GetReportDataCount() > 0;
        }
    }
}
