using ExcelDataReader;
using SPReporter.DataAccess;
using SPReporter.DataModel;
using SPReporter.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SPReporter.ExcelDataReader
{
    public class ReportDataReader(string filePath)
    {
        DataAccessHelpers _dataAccessHelper = new DataAccessHelpers();
        public string _filePath { get; set; } = filePath;
        DigestionController _digestionController = new DigestionController();
        DigestionPriceModel _digestionPriceModel = new DigestionPriceModel();

        public List<ReportDataExcelModel> ReadFile()
        {
            _digestionPriceModel = _digestionController.GetDigestionPrice();

            if (_digestionPriceModel.DigestionPricePerRate == null || double.IsInfinity(_digestionPriceModel.DigestionPricePerRate.Value) || double.IsNaN(_digestionPriceModel.DigestionPricePerRate.Value))
            {
                throw new ReportGenerationException("Digestion oranı veya fiyatı geçerli değil, bu yüzden fiyatlar hesaplanamaz. Lütfen önce Digestion oranını ve fiyatını güncelleyiniz. Mevcut veriler değiştirilmedi.");
            }

            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            var ReportDataListExcel = new List<ReportDataExcelModel>();
            using FileStream stream = File.Open(_filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using IExcelDataReader excelReader = Path.GetExtension(_filePath).Equals(".XLS", StringComparison.CurrentCultureIgnoreCase)
                ? ExcelReaderFactory.CreateBinaryReader(stream)
                : ExcelReaderFactory.CreateOpenXmlReader(stream);

            int counter = 0;
            try
            {
                while (excelReader.Read())
                {
                    counter++;
                    // İlk 5 satır başlık bilgisi, veriler 6. satırdan başlıyor.
                    if (counter > 5)
                    {
                        var newRow = new ReportDataExcelModel
                        {
                            ReceiptNo = _dataAccessHelper.GetNullableStringValueFromExcel(excelReader, 0),
                            PlateNo = _dataAccessHelper.GetNullableStringValueFromExcel(excelReader, 1),
                            Factory = _dataAccessHelper.GetNullableStringValueFromExcel(excelReader, 2),
                            Area = _dataAccessHelper.GetNullableStringValueFromExcel(excelReader, 3),
                            WeighBridge = _dataAccessHelper.GetNullableStringValueFromExcel(excelReader, 4),
                            Village = _dataAccessHelper.GetNullableStringValueFromExcel(excelReader, 5),
                            GroupNo = _dataAccessHelper.GetNullableIntValueFromExcel(excelReader, 6),
                            OrderNo = _dataAccessHelper.GetNullableIntValueFromExcel(excelReader, 7),
                            NameSurname = _dataAccessHelper.GetNullableStringValueFromExcel(excelReader, 8),
                            EntryDate = DateTime.TryParse(_dataAccessHelper.GetNullableStringValueFromExcel(excelReader, 9), out DateTime entryDate) ? entryDate : null,
                            ExitDate = DateTime.TryParse(_dataAccessHelper.GetNullableStringValueFromExcel(excelReader, 10), out DateTime exitDate) ? exitDate : null,
                            WithTare = _dataAccessHelper.GetNullableDoubleValueFromExcel(excelReader, 11),
                            Tare = _dataAccessHelper.GetNullableDoubleValueFromExcel(excelReader, 12),
                            WithoutTare = _dataAccessHelper.GetNullableDoubleValueFromExcel(excelReader, 13),
                            WastagePercentage = _dataAccessHelper.GetNullableDoubleWithCommaValueFromExcel(excelReader, 14),
                            WithoutWastage = _dataAccessHelper.GetNullableDoubleValueFromExcel(excelReader, 15),
                            DigestionPercentage = _dataAccessHelper.GetNullableDoubleWithCommaValueFromExcel(excelReader, 16),
                            UnloadingType = _dataAccessHelper.GetNullableStringValueFromExcel(excelReader, 17),
                            UnloadingPlace = _dataAccessHelper.GetNullableStringValueFromExcel(excelReader, 18),
                            MouseNo = _dataAccessHelper.GetNullableIntValueFromExcel(excelReader, 19),
                            Correction = _dataAccessHelper.GetNullableStringValueFromExcel(excelReader, 20),
                            MultipleTare = _dataAccessHelper.GetNullableDoubleValueFromExcel(excelReader, 21),
                            Barcode = _dataAccessHelper.GetNullableStringValueFromExcel(excelReader, 22),
                        };
                        // Excel'in sonundaki biçimlendirilmiş ama boş satırları atla.
                        if (string.IsNullOrWhiteSpace(newRow.ReceiptNo) && newRow.GroupNo == null && newRow.OrderNo == null)
                        {
                            continue;
                        }
                        newRow.Price = _digestionPriceModel.DigestionPricePerRate * newRow.DigestionPercentage;
                        newRow.PriceTotal = newRow.Price * newRow.WithoutWastage;
                        ReportDataListExcel.Add(newRow);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ReportGenerationException(
                    $"Tesellüm dosyası okunamadı ({Path.GetFileName(_filePath)}). Hata {counter}. satırda oluştu. Mevcut veriler değiştirilmedi.",
                    new[] { ex.Message });
            }
            return ReportDataListExcel;
        }
    }
}
