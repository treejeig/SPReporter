using SPReporter.DataAccess;
using SPReporter.DataModel;

namespace SPReporter.Helpers
{
    public class FarmerDataUpdater(List<FarmerDataExcelModel> farmerData)
    {
        public List<FarmerDataExcelModel> _farmerData { get; set; } = farmerData;
        FarmerDataController _farmerDataController = new FarmerDataController();
        HomeFormController _homeFormController = new HomeFormController();

        public void UpdateFarmerList()
        {
            if (_farmerData.Count == 0)
            {
                // Boş bir dosya mevcut tüm üretici kayıtlarını silmesin.
                throw new ReportGenerationException("Seçilen üretici dosyasında okunacak satır bulunamadı. Mevcut üretici listesi değiştirilmedi.");
            }

            _farmerDataController.ReplaceAll(_farmerData);
            _homeFormController.UpdateFileLastUpdateDate("farmer_file");
        }
    }
}
