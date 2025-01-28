using SPReporter.DataAccess;
using SPReporter.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SPReporter.Helpers
{
    public class FarmerDataUpdater(List<FarmerDataExcelModel> farmerData)
    {
        public List<FarmerDataExcelModel> _farmerData { get; set; } = farmerData;
        FarmerDataController _farmerDataController = new FarmerDataController();
        HomeFormController _homeFormController = new HomeFormController();

        public void UpdateFarmerList()
        {
            if(!HasFarmerRecord() || UpdateIsLatestFlag())
            {
                if (_farmerDataController.BulkInsert(_farmerData, 0))
                {
                    _farmerDataController.DeleteWithCondition("is_latest = 0");
                    _homeFormController.UpdateFileLastUpdateDate("farmer_file");
                }
            }
        }

        private bool UpdateIsLatestFlag()
        {
            return _farmerDataController.UpdateIsLatestFlag();
        }

        private bool HasFarmerRecord()
        {
            return _farmerDataController.GetFarmerCount() > 0;
        }

    }
}
