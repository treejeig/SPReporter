using SPReporter.DataAccess;
using SPReporter.DataModel;

namespace SPReporter.Helpers
{
    public class ReportDataUpdater(List<ReportDataExcelModel> reportData)
    {
        public List<ReportDataExcelModel> _reportData { get; set; } = reportData;
        ReportDataController _reportDataController = new ReportDataController();
        HomeFormController _homeFormController = new HomeFormController();

        public void UpdateReportData()
        {
            if (_reportData.Count == 0)
            {
                // Boş bir dosya mevcut tüm tesellüm kayıtlarını silmesin.
                throw new ReportGenerationException("Seçilen tesellüm dosyasında okunacak satır bulunamadı. Mevcut veriler değiştirilmedi.");
            }

            _reportDataController.ReplaceAll(_reportData);
            _homeFormController.UpdateFileLastUpdateDate("excel_file");
        }
    }
}
