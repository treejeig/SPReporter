using ExcelDataReader;
using SPReporter.DataModel;
using SPReporter.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace SPReporter.ExcelDataReader
{
    public class FarmerDataReader(string filePath)
    {
        DataAccessHelpers _dataAccessHelper = new DataAccessHelpers();
        public string _filePath { get; set; } = filePath;

        public List<FarmerDataExcelModel> ReadFile()
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            var FarmerDataListExcel = new List<FarmerDataExcelModel>();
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
                    //first row is headers, start reading from second row
                    if (counter > 1)
                    {
                        var newRow = new FarmerDataExcelModel
                        {
                            Period = _dataAccessHelper.GetNullableStringValueFromExcel(excelReader, 0),
                            Factory = _dataAccessHelper.GetNullableStringValueFromExcel(excelReader, 1),
                            Area = _dataAccessHelper.GetNullableStringValueFromExcel(excelReader, 2),
                            WeighBridge = _dataAccessHelper.GetNullableStringValueFromExcel(excelReader, 3),
                            Village = _dataAccessHelper.GetNullableStringValueFromExcel(excelReader, 4),
                            GroupNo = _dataAccessHelper.GetNullableIntValueFromExcel(excelReader, 5),
                            OrderNo = _dataAccessHelper.GetNullableIntValueFromExcel(excelReader, 6),
                            IdentityNo = _dataAccessHelper.GetNullableStringValueFromExcel(excelReader, 7),
                            NameSurname = _dataAccessHelper.GetNullableStringValueFromExcel(excelReader, 8),
                            // Boş ya da metin içeren hücre artık tüm içe aktarmayı bozmuyor, null olarak kaydediliyor.
                            CommitmentTonnage = _dataAccessHelper.GetNullableDoubleValueFromExcel(excelReader, 9),
                            Gender = _dataAccessHelper.GetNullableStringValueFromExcel(excelReader, 10),
                            FatherName = _dataAccessHelper.GetNullableStringValueFromExcel(excelReader, 11),
                            BirthDate = DateTime.TryParse(_dataAccessHelper.GetNullableStringValueFromExcel(excelReader, 12), out DateTime birthDate) ? birthDate : null,
                            BirthPlace = _dataAccessHelper.GetNullableStringValueFromExcel(excelReader, 13),
                            IBAN = _dataAccessHelper.GetNullableStringValueFromExcel(excelReader, 14),
                            Bank = _dataAccessHelper.GetNullableStringValueFromExcel(excelReader, 15),
                            AccountNo = _dataAccessHelper.GetNullableStringValueFromExcel(excelReader, 16),
                            Phone1 = _dataAccessHelper.GetNullableStringValueFromExcel(excelReader, 17),
                            Phone2 = _dataAccessHelper.GetNullableStringValueFromExcel(excelReader, 18),
                            Explanation = _dataAccessHelper.GetNullableStringValueFromExcel(excelReader, 19),
                            HasDamageReport = _dataAccessHelper.GetNullableIntValueFromExcel(excelReader, 20) == 1,
                        };

                        // Excel'in sonundaki biçimlendirilmiş ama boş satırları atla.
                        if (newRow.GroupNo == null && newRow.OrderNo == null && string.IsNullOrWhiteSpace(newRow.NameSurname))
                        {
                            continue;
                        }

                        FarmerDataListExcel.Add(newRow);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ReportGenerationException(
                    $"Üretici dosyası okunamadı ({Path.GetFileName(_filePath)}). Hata {counter}. satırda oluştu. Mevcut üretici listesi değiştirilmedi.",
                    new[] { ex.Message });
            }
            return FarmerDataListExcel;
        }
    }
}
