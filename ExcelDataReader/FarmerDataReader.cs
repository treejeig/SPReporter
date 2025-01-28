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
            FileStream stream = File.Open(_filePath, FileMode.Open, FileAccess.Read);
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            IExcelDataReader excelReader;
            var FarmerDataListExcel = new List<FarmerDataExcelModel>();
            if (Path.GetExtension(_filePath).Equals(".XLS", StringComparison.CurrentCultureIgnoreCase))
            {
                excelReader = ExcelReaderFactory.CreateBinaryReader(stream);
            }
            else
            {
                excelReader = ExcelReaderFactory.CreateOpenXmlReader(stream);
            }

            try
            {
                int counter = 0;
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
                            CommitmentTonnage = excelReader.GetDouble(9),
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

                        FarmerDataListExcel.Add(newRow);
                    }
                }
                excelReader.Close();
            }
            catch(Exception ex)
            {
                excelReader.Close();
                throw new Exception($"There was an error while reading {_filePath} excel file.\n{ex.Message}");
            }
            return FarmerDataListExcel;
        }
    }
}
