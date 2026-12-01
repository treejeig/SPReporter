using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure.Design;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FastReport;
using FastReport.Export.PdfSimple;
using OfficeOpenXml;
using SPReporter.DataAccess;
using SPReporter.DataModel;
using SPReporter.DataModel.ReportModels;
using SPReporter.ExcelDataReader;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskBand;
using static SPReporter.Helpers.StaticValuesAndHelpers;

namespace SPReporter.Helpers
{
    public class ReportDataAnalyzer()
    {
        FarmerDataController _farmerDataController = new FarmerDataController();
        ReportDataController _reportDataController = new ReportDataController();
        DigestionController _digestionController = new DigestionController();

        public void AnalyzePersonalizedReport(ReportRequestModel requestModel)
        {
            var groupNoOrderNoText = requestModel.GroupNoOrderNoMouseNoWeighBridgeOrderIdentityNo?.Split("-");
            int.TryParse(groupNoOrderNoText?[0], out var groupNoInt);
            int.TryParse(groupNoOrderNoText?[1], out var orderNoInt);
            var reportData = _reportDataController.GetReportDataForPersonalizedReport(groupNoInt, orderNoInt);
            DigestionPriceModel digestionPrice = _digestionController.GetDigestionPrice();
            FarmerDataExcelModel farmer = _farmerDataController.GetFarmerWithGroupAndOrderNo(groupNoInt, orderNoInt);
            double? priceTotal = reportData.Sum(x => x.PriceTotal);
            double? withoutWastageTotal = reportData.Sum(x => x.WithoutWastage);
            double? averagePrice = priceTotal / withoutWastageTotal;
            double? withoutWastageTotalInTonnage = withoutWastageTotal / 1000;
            double? punishmentLimit = farmer.CommitmentTonnage * 0.9;
            double? leftToPunishmentLimit = SetToZeroIfNegative(punishmentLimit - withoutWastageTotalInTonnage);
            var fileMainName = $"01_{groupNoInt}_{orderNoInt}_{farmer.NameSurname?.Replace(" ", "_").ToLower()}_{DateTime.Now.ToString("dd_MM_yyyy_HH_mm")}";

            switch (requestModel.ReportFormat)
            {
                case ReportFormats.PDF:
                    Directory.CreateDirectory(_pdfReportsPath);
                    Report report = new Report();
                    report.Load(Application.StartupPath + "ReportsStyles/personalized_report.frx");
                    report.RegisterData(reportData, "PersonalizedReportModelRef");
                    report.SetParameterValue("DigestionPrice", digestionPrice.DigestionPrice);
                    report.SetParameterValue("CommitmentTonnage", farmer.CommitmentTonnage);
                    report.SetParameterValue("PunishmentLimit", punishmentLimit);
                    report.SetParameterValue("LeftToPunishmentLimit", leftToPunishmentLimit);
                    report.SetParameterValue("AveragePrice", averagePrice);
                    report.Prepare();
                    ExportPdf(report, $"{_pdfReportsPath}/{fileMainName}.pdf");
                    break;

                case ReportFormats.Excel:
                    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                    Directory.CreateDirectory(_excelReportsPath);
                    var fileInfo = new FileInfo($"{_excelReportsPath}/{fileMainName}.xlsx");
                    using (var package = new ExcelPackage(fileInfo))
                    {
                        ExcelWorksheet excelWorksheet = package.Workbook.Worksheets.Add(fileMainName);
                        excelWorksheet.Cells.LoadFromCollection<PersonalizedReportModel>(reportData, true);
                        package.Save();
                    }
                    break;
            }
        }

        public void AnalyzeMouseGroupWithDateReport(ReportRequestModel requestModel)
        {
            var startDate = requestModel.StartDate;
            var endDate = requestModel.EndDate;
            var includeWeighBridge = requestModel.IncludeWeighBridge;
            var weighBridgeOrder = requestModel.WeighBridgeOrder;
            var reportData = _reportDataController.GetReportDataForMouseGroupWithDateReport(startDate, endDate, includeWeighBridge, weighBridgeOrder);
            var weighBridgeName = reportData.Count == 0 ? string.Empty : reportData.First().WeighBridge;
            var weighBridgeSpecificFileText = includeWeighBridge ? $"_{weighBridgeName?.Replace(" ", "_").ToLower()}_kantarı" : string.Empty;
            var dateSpecificFileText = $"_başlangıç_{startDate?.ToString("dd_MM_yyyy")}_bitiş_{endDate?.ToString("dd_MM_yyyy")}_tarih";
            var filteredFileText = includeWeighBridge ? weighBridgeSpecificFileText : string.Empty;
            filteredFileText += dateSpecificFileText + "_filtreli";
            var fileMainName = $"02_maus_dökümü{filteredFileText}_{DateTime.Now.ToString("dd_MM_yyyy_HH_mm")}";

            switch (requestModel.ReportFormat)
            {
                case ReportFormats.PDF:
                    Directory.CreateDirectory(_pdfReportsPath);
                    Report report = new Report();
                    report.Load(Application.StartupPath + "ReportsStyles/mouse_group_with_date_report.frx");
                    report.RegisterData(reportData, "MouseGroupWithDateReportModelRef");
                    report.SetParameterValue("WeighBridgeFiltered", includeWeighBridge);
                    report.SetParameterValue("WeighBridgeName", weighBridgeName);
                    report.SetParameterValue("DateFiltered", true);
                    report.SetParameterValue("StartDate", startDate?.ToString("dd/MM/yyyy"));
                    report.SetParameterValue("EndDate", endDate?.ToString("dd/MM/yyyy"));
                    report.Prepare();
                    ExportPdf(report, $"{_pdfReportsPath}/{fileMainName}.pdf");
                    break;

                case ReportFormats.Excel:
                    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                    Directory.CreateDirectory(_excelReportsPath);
                    var fileInfo = new FileInfo($"{_excelReportsPath}/{fileMainName}.xlsx");
                    using (var package = new ExcelPackage(fileInfo))
                    {
                        ExcelWorksheet excelWorksheet = package.Workbook.Worksheets.Add(fileMainName);
                        excelWorksheet.Cells.LoadFromCollection<MouseGroupWithDateReportModel>(reportData, true);
                        package.Save();
                    }
                    break;
            }
        }

        public void AnalyzeMouseSpecificReport(ReportRequestModel requestModel)
        {
            int.TryParse(requestModel.GroupNoOrderNoMouseNoWeighBridgeOrderIdentityNo, out var mouseNoInt);
            var includeDates = requestModel.IncludeDates;
            var includeWeighBridge = requestModel.IncludeWeighBridge;
            var startDate = requestModel.StartDate;
            var endDate = requestModel.EndDate;
            var weighBridgeOrder = requestModel.WeighBridgeOrder;
            var reportData = _reportDataController.GetReportDataForMouseSpecificReport(mouseNoInt, includeDates, includeWeighBridge, startDate, endDate, weighBridgeOrder);
            var weighBridgeName = reportData.Count == 0 ? string.Empty : reportData.First().WeighBridge;
            var dateSpecificFileText = includeDates ? $"_başlangıç_{startDate?.ToString("dd_MM_yyyy")}_bitiş_{endDate?.ToString("dd_MM_yyyy")}_tarih" : string.Empty;
            var weighBridgeSpecificFileText = includeWeighBridge ? $"_{weighBridgeName?.Replace(" ", "_").ToLower()}_kantarı" : string.Empty;
            var filteredFileText = (includeDates || includeWeighBridge) ? weighBridgeSpecificFileText + dateSpecificFileText + "_filtreli" : string.Empty;
            var fileMainName = $"03_maus_no_{mouseNoInt}_özel_dökümü{filteredFileText}_{DateTime.Now.ToString("dd_MM_yyyy_HH_mm")}";

            switch (requestModel.ReportFormat)
            {
                case ReportFormats.PDF:
                    Directory.CreateDirectory(_pdfReportsPath);
                    Report report = new Report();
                    report.Load(Application.StartupPath + "ReportsStyles/mouse_specific_report.frx");
                    report.RegisterData(reportData, "MouseSpecificReportModelRef");
                    report.SetParameterValue("MouseNo", mouseNoInt);
                    report.SetParameterValue("WeighBridgeFiltered", includeWeighBridge);
                    report.SetParameterValue("WeighBridgeName", weighBridgeName);
                    report.SetParameterValue("DateFiltered", includeDates);
                    report.SetParameterValue("StartDate", startDate != null ? startDate?.ToString("dd/MM/yyyy") : DateTime.Now);
                    report.SetParameterValue("EndDate", endDate != null ? endDate?.ToString("dd/MM/yyyy") : DateTime.Now);
                    report.Prepare();
                    
                    ExportPdf(report, $"{_pdfReportsPath}/{fileMainName}.pdf");
                    break;

                case ReportFormats.Excel:
                    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                    Directory.CreateDirectory(_excelReportsPath);
                    var fileInfo = new FileInfo($"{_excelReportsPath}/{fileMainName}.xlsx");
                    using (var package = new ExcelPackage(fileInfo))
                    {
                        ExcelWorksheet excelWorksheet = package.Workbook.Worksheets.Add(fileMainName);
                        excelWorksheet.Cells.LoadFromCollection<MouseSpecificReportModel>(reportData, true);
                        package.Save();
                    }
                    break;
            }
        }

        public void AnalyzeMouseTotalFarmerReport(ReportRequestModel requestModel)
        {
            int.TryParse(requestModel.GroupNoOrderNoMouseNoWeighBridgeOrderIdentityNo, out var mouseNoInt);
            var includeDates = requestModel.IncludeDates;
            var includeWeighBridge = requestModel.IncludeWeighBridge;
            var startDate = requestModel.StartDate;
            var endDate = requestModel.EndDate;
            var weighBridgeOrder = requestModel.WeighBridgeOrder;
            var reportData = _reportDataController.GetReportDataForMouseTotalFarmerReport(mouseNoInt, includeDates, includeWeighBridge, startDate, endDate, weighBridgeOrder);
            var weighBridgeName = reportData.Count == 0 ? string.Empty : reportData.First().WeighBridgeName;
            var dateSpecificFileText = includeDates ? $"_başlangıç_{startDate?.ToString("dd_MM_yyyy")}_bitiş_{endDate?.ToString("dd_MM_yyyy")}_tarih" : string.Empty;
            var weighBridgeSpecificFileText = includeWeighBridge ? $"_{weighBridgeName?.Replace(" ", "_").ToLower()}_kantarı" : string.Empty;
            var filteredFileText = (includeDates || includeWeighBridge) ? weighBridgeSpecificFileText + dateSpecificFileText + "_filtreli" : string.Empty;
            var fileMainName = $"04_maus_no_{mouseNoInt}_kişi_gruplu_özel_dökümü{filteredFileText}_{DateTime.Now.ToString("dd_MM_yyyy_HH_mm")}";

            switch (requestModel.ReportFormat)
            {
                case ReportFormats.PDF:
                    Directory.CreateDirectory(_pdfReportsPath);
                    Report report = new Report();
                    report.Load(Application.StartupPath + "ReportsStyles/mouse_total_farmer_report.frx");
                    report.RegisterData(reportData, "MouseTotalFarmerReportModelRef");
                    report.SetParameterValue("MouseNo", mouseNoInt);
                    report.SetParameterValue("WeighBridgeFiltered", includeWeighBridge);
                    report.SetParameterValue("WeighBridgeName", weighBridgeName);
                    report.SetParameterValue("DateFiltered", includeDates);
                    report.SetParameterValue("StartDate", startDate != null ? startDate?.ToString("dd/MM/yyyy") : DateTime.Now);
                    report.SetParameterValue("EndDate", endDate != null ? endDate?.ToString("dd/MM/yyyy") : DateTime.Now);
                    report.Prepare();
                   
                    ExportPdf(report, $"{_pdfReportsPath}/{fileMainName}.pdf");
                    break;

                case ReportFormats.Excel:
                    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                    Directory.CreateDirectory(_excelReportsPath);
                    var fileInfo = new FileInfo($"{_excelReportsPath}/{fileMainName}.xlsx");
                    using (var package = new ExcelPackage(fileInfo))
                    {
                        ExcelWorksheet excelWorksheet = package.Workbook.Worksheets.Add(fileMainName);
                        excelWorksheet.Cells.LoadFromCollection<MouseTotalFarmerReportModel>(reportData, true);
                        package.Save();
                    }
                    break;
            }
        }

        public void AnalyzeFactoryGroupNoReport(ReportRequestModel requestModel)
        {
            int.TryParse(requestModel.GroupNoOrderNoMouseNoWeighBridgeOrderIdentityNo, out var groupNoInt);
            var reportData = _reportDataController.GetReportDataForFactoryGroupNoReport(groupNoInt);
            var weighBridge = reportData.Count == 0 ? string.Empty : reportData.First().WeighBridge;
            var village = reportData.Count == 0 ? string.Empty :  reportData.First().Village;
            var fileMainName = $"05_fabrika_grup_{groupNoInt}_{DateTime.Now.ToString("dd_MM_yyyy_HH_mm")}";

            switch (requestModel.ReportFormat)
            {
                case ReportFormats.PDF:
                    Directory.CreateDirectory(_pdfReportsPath);
                    Report report = new Report();
                    report.Load(Application.StartupPath + "ReportsStyles/factory_group_report.frx");
                    report.RegisterData(reportData, "FactoryGroupNoReportModelRef");
                    report.SetParameterValue("GroupNo", groupNoInt);
                    report.SetParameterValue("WeighBridge", weighBridge);
                    report.SetParameterValue("Village", village);
                    report.Prepare();
                    ExportPdf(report, $"{_pdfReportsPath}/{fileMainName}.pdf");
                    break;

                case ReportFormats.Excel:
                    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                    Directory.CreateDirectory(_excelReportsPath);
                    var fileInfo = new FileInfo($"{_excelReportsPath}/{fileMainName}.xlsx");
                    using (var package = new ExcelPackage(fileInfo))
                    {
                        ExcelWorksheet excelWorksheet = package.Workbook.Worksheets.Add(fileMainName);
                        excelWorksheet.Cells.LoadFromCollection<FactoryGroupNoReportModel>(reportData, true);
                        package.Save();
                    }
                    break;
            }
        }

        public void AnalyzeFactoryVillageReport(ReportRequestModel requestModel)
        {
            var includeDates = requestModel.IncludeDates;
            var startDate = requestModel.StartDate;
            var endDate = requestModel.EndDate;
            var reportData = _reportDataController.GetReportDataForFactoryVillageReport(includeDates, startDate, endDate);
            var villageCommitmentTonnageData = _reportDataController.GetCommitmentTonnageTotal(CommitmentTonnageTotalTypes.Village);
            var weighBridgeCommitmentTonnageData = _reportDataController.GetCommitmentTonnageTotal(CommitmentTonnageTotalTypes.WeighBridge);
            var areaCommitmentTonnageData = _reportDataController.GetCommitmentTonnageTotal(CommitmentTonnageTotalTypes.Area);
            var dateSpecificFileText = includeDates ? $"_başlangıç_{startDate?.ToString("dd_MM_yyyy")}_bitiş_{endDate?.ToString("dd_MM_yyyy")}_tarih" : string.Empty;
            var filteredFileText = includeDates ? dateSpecificFileText + "_filtreli" : string.Empty;
            var fileMainName = $"06_fabrika_köy{filteredFileText}_{DateTime.Now.ToString("dd_MM_yyyy_HH_mm")}";
            var reportList = new List<FactoryVillageReportReportModel>();

            // Eşleşmeyen kayıtları ilk hatada durmak yerine topluyoruz; böylece kullanıcı tüm sorunları tek seferde görür.
            var mismatchErrors = new List<string>();

            // Kantar sıralama tablosunda (weigh_bridge_orders) olmayan kantarlar, rapor sorgusundaki inner join yüzünden
            // rapordan sessizce düşüyordu. Bunları da hata olarak bildiriyoruz.
            foreach (var missingWeighBridge in _reportDataController.GetWeighBridgesMissingInWeighBridgeOrders())
            {
                mismatchErrors.Add($"Tesellüm dosyasındaki '{missingWeighBridge}' kantarı, kantar sıralama tablosunda (weigh_bridge_orders) yok. Bu kantarın kayıtları rapora giremiyor.");
            }

            if (reportData.Count == 0 && mismatchErrors.Count == 0)
            {
                throw new ReportGenerationException(includeDates
                    ? $"{startDate:dd.MM.yyyy} - {endDate:dd.MM.yyyy} tarihleri arasında tesellüm kaydı bulunamadı."
                    : "Raporlanacak tesellüm kaydı bulunamadı. Lütfen önce Excel (tesellüm) dosyasını yükleyiniz.");
            }

            foreach (var area in reportData.GroupBy(x => x.Area))
            {
                var areaName = area.Key;
                var areaCommitmentTonnage = areaCommitmentTonnageData.FirstOrDefault(x => StringsAreSame(x.Area, areaName));
                if (areaCommitmentTonnage == null)
                {
                    mismatchErrors.Add($"Bölge '{areaName}': Tesellüm dosyasında var ama üretici listesinde bu isimde bir bölge yok.");
                    continue;
                }

                var areaItem = new FactoryVillageReportReportModel
                {
                    Area = areaName,
                    CommitmentTonnageTotalArea = areaCommitmentTonnage.CommitmentTonnageTotal,
                    WeighBridges = new List<FactoryVillageReportWeighBridgeModel>(),
                };
                reportList.Add(areaItem);

                foreach (var weighBridge in area.GroupBy(z => z.WeighBridge))
                {
                    var weighBridgeName = weighBridge.Key;
                    var weighBridgeCommitmentTonnage = weighBridgeCommitmentTonnageData.FirstOrDefault(x => StringsAreSame(x.Area, areaName) && StringsAreSame(x.WeighBridge, weighBridgeName));
                    if (weighBridgeCommitmentTonnage == null)
                    {
                        var otherAreas = weighBridgeCommitmentTonnageData.Where(x => StringsAreSame(x.WeighBridge, weighBridgeName)).Select(x => x.Area).Distinct().ToList();
                        var hint = otherAreas.Count > 0
                            ? $" (Üretici listesinde bu kantar '{string.Join("', '", otherAreas)}' bölgesinde görünüyor.)"
                            : string.Empty;
                        mismatchErrors.Add($"Bölge '{areaName}' / Kantar '{weighBridgeName}': Üretici listesinde bu bölgeye ait böyle bir kantar yok.{hint}");
                        continue;
                    }

                    var weighBridgeItem = new FactoryVillageReportWeighBridgeModel
                    {
                        WeighBridge = weighBridgeName,
                        CommitmentTonnageTotalWeighBridge = weighBridgeCommitmentTonnage.CommitmentTonnageTotal,
                        Villages = new List<FactoryVillageReportVillageModel>(),
                    };
                    areaItem.WeighBridges.Add(weighBridgeItem);

                    foreach (var village in weighBridge)
                    {
                        if (weighBridgeItem.Villages.Any(a => a.Village == village.Village))
                        {
                            continue;
                        }

                        var villageCommitmentTonnage = villageCommitmentTonnageData.FirstOrDefault(x => StringsAreSame(x.Area, areaName) && StringsAreSame(x.WeighBridge, weighBridgeName) && StringsAreSame(x.Village, village.Village));
                        if (villageCommitmentTonnage == null)
                        {
                            var otherWeighBridges = villageCommitmentTonnageData.Where(x => StringsAreSame(x.Village, village.Village)).Select(x => $"{x.Area} / {x.WeighBridge}").Distinct().ToList();
                            var hint = otherWeighBridges.Count > 0
                                ? $" (Üretici listesinde bu köy '{string.Join("', '", otherWeighBridges)}' altında görünüyor.)"
                                : string.Empty;
                            mismatchErrors.Add($"Bölge '{areaName}' / Kantar '{weighBridgeName}' / Köy '{village.Village}': Üretici listesinde bu kantara ait böyle bir köy yok.{hint}");
                            continue;
                        }

                        weighBridgeItem.Villages.Add(new FactoryVillageReportVillageModel
                        {
                            Village = village.Village,
                            CommitmentTonnageTotalVillage = villageCommitmentTonnage.CommitmentTonnageTotal,
                            WithoutTareTotal = village.WithoutTareTotal,
                            WithoutWastageTotal = village.WithoutWastageTotal,
                            WastagePercentage = village.WastagePercentage,
                            DigestionPercentageAverage = village.DigestionPercentageAverage,
                        });
                    }
                }
            }

            if (mismatchErrors.Count > 0)
            {
                throw new ReportGenerationException(
                    "Fabrika - Köy raporu oluşturulamadı. Tesellüm (Excel) dosyası ile üretici listesi arasında eşleşmeyen kayıtlar var:",
                    mismatchErrors,
                    "Çözüm: İsimleri iki dosyada aynı yazın ya da farmer_data_report_data_mappings tablosuna eşleştirme ekleyip üretici listesini tekrar yükleyin.");
            }

            Directory.CreateDirectory(_pdfReportsPath);
            Report report = new Report();
            report.Load(Application.StartupPath + "ReportsStyles/factory_village_report.frx");
            report.RegisterData(reportList, "FactoryVillageReportReportModelRef");
            report.SetParameterValue("DateFiltered", includeDates);
            report.SetParameterValue("StartDate", startDate != null ? startDate?.ToString("dd/MM/yyyy") : DateTime.Now);
            report.SetParameterValue("EndDate", endDate != null ? endDate?.ToString("dd/MM/yyyy") : DateTime.Now);
            report.Prepare();
            ExportPdf(report, $"{_pdfReportsPath}/{fileMainName}.pdf");
        }

        public void AnalyzeDidNotDeliveredFarmersReport(ReportRequestModel requestModel)
        {
            int.TryParse(requestModel.GroupNoOrderNoMouseNoWeighBridgeOrderIdentityNo, out var weighBridgeOrderInt);
            var includeWeighBridge = requestModel.IncludeWeighBridge;
            var includeHasDamageReport = requestModel.IncludeHasDamageReport;
            var reportData = _farmerDataController.GetReportDataForDidNotDeliveredFarmersReport(weighBridgeOrderInt, includeWeighBridge, includeHasDamageReport);
            var weighBridgeName = reportData.Count == 0 ? string.Empty : reportData.First().WeighBridge;
            var weighBridgeFileText = includeWeighBridge ? $"_{weighBridgeName?.Replace(" ", ("_")).ToLower()}_kantarı_filtreli" : string.Empty;
            var damageReportFileText = $"_hasar_tespit_raporlular_{(includeHasDamageReport ? "dahil" : "hariç")}";
            var fileMainName = $"07_tesellüm_yapmayan_çiftçiler{damageReportFileText}{weighBridgeFileText}_{DateTime.Now.ToString("dd_MM_yyyy_HH_mm")}";

            switch (requestModel.ReportFormat)
            {
                case ReportFormats.PDF:
                    Directory.CreateDirectory(_pdfReportsPath);
                    Report report = new Report();
                    report.Load(Application.StartupPath + "ReportsStyles/did_not_delivered_farmers_report.frx");
                    report.RegisterData(reportData, "DidNotDeliveredFarmerReportModelRef");
                    report.SetParameterValue("WeighBridgeFiltered", includeWeighBridge);
                    report.SetParameterValue("WeighBridgeName", weighBridgeName);
                    report.SetParameterValue("IncludeHasDamageReport", includeHasDamageReport);
                    report.Prepare();
                    
                    ExportPdf(report, $"{_pdfReportsPath}/{fileMainName}.pdf");
                    break;

                case ReportFormats.Excel:
                    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                    Directory.CreateDirectory(_excelReportsPath);
                    var fileInfo = new FileInfo($"{_excelReportsPath}/{fileMainName}.xlsx");
                    using (var package = new ExcelPackage(fileInfo))
                    {
                        ExcelWorksheet excelWorksheet = package.Workbook.Worksheets.Add(fileMainName);
                        excelWorksheet.Cells.LoadFromCollection<DidNotDeliveredFarmerReportModel>(reportData, true);
                        package.Save();
                    }
                    break;
            }
        }

        public void AnalyzeFilledPunishmentLimitFarmersReport(ReportRequestModel requestModel)
        {
            int.TryParse(requestModel.GroupNoOrderNoMouseNoWeighBridgeOrderIdentityNo, out var weighBridgeOrderInt);
            var includeWeighBridge = requestModel.IncludeWeighBridge;
            var reportData = _reportDataController.GetReportDataForFilledPunishmentLimitFarmersReport(weighBridgeOrderInt, includeWeighBridge);
            var weighBridgeName = reportData.Count == 0 ? string.Empty : reportData.First().WeighBridge;
            var weighBridgeFileText = includeWeighBridge ? $"_{weighBridgeName?.Replace(" ", ("_")).ToLower()}_kantarı_filtreli" : string.Empty;
            var fileMainName = $"08_ceza_sınırını_dolduran_çiftçiler{weighBridgeFileText}_{DateTime.Now.ToString("dd_MM_yyyy_HH_mm")}";

            switch (requestModel.ReportFormat)
            {
                case ReportFormats.PDF:
                    Directory.CreateDirectory(_pdfReportsPath);
                    Report report = new Report();
                    report.Load(Application.StartupPath + "ReportsStyles/filled_punishment_limit_farmers_report.frx");
                    report.RegisterData(reportData, "FilledPunishmentLimitFarmersReportModelRef");
                    report.SetParameterValue("WeighBridgeFiltered", includeWeighBridge);
                    report.SetParameterValue("WeighBridgeName", weighBridgeName);
                    report.SetParameterValue("TotalFarmerCount", _farmerDataController.GetFarmerCount(weighBridgeOrderInt, includeWeighBridge));
                    report.Prepare();
                    
                    ExportPdf(report, $"{_pdfReportsPath}/{fileMainName}.pdf");
                    break;

                case ReportFormats.Excel:
                    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                    Directory.CreateDirectory(_excelReportsPath);
                    var fileInfo = new FileInfo($"{_excelReportsPath}/{fileMainName}.xlsx");
                    using (var package = new ExcelPackage(fileInfo))
                    {
                        ExcelWorksheet excelWorksheet = package.Workbook.Worksheets.Add(fileMainName);
                        excelWorksheet.Cells.LoadFromCollection<FilledPunishmentLimitFarmersReportModel>(reportData, true);
                        package.Save();
                    }
                    break;
            }
        }

        public void AnalyzeDidNotFilledPunishmentLimitFarmersReport(ReportRequestModel requestModel)
        {
            int.TryParse(requestModel.GroupNoOrderNoMouseNoWeighBridgeOrderIdentityNo, out var weighBridgeOrderInt);
            var includeWeighBridge = requestModel.IncludeWeighBridge;
            var includeHasDamageReport = requestModel.IncludeHasDamageReport;
            var reportData = _reportDataController.GetReportDataForNotFilledPunishmentLimitFarmersReport(weighBridgeOrderInt, includeWeighBridge, includeHasDamageReport);
            var weighBridgeName = reportData.Count == 0 ? string.Empty : reportData.First().WeighBridge;
            var weighBridgeFileText = includeWeighBridge ? $"_{weighBridgeName?.Replace(" ", ("_")).ToLower()}_kantarı_filtreli" : string.Empty;
            var damageReportFileText = $"_hasar_tespit_raporlular_{(includeHasDamageReport ? "dahil" : "hariç")}";
            var fileMainName = $"09_ceza_sınırını_doldurmayan_çiftçiler{damageReportFileText}{weighBridgeFileText}_{DateTime.Now.ToString("dd_MM_yyyy_HH_mm")}";

            switch (requestModel.ReportFormat)
            {
                case ReportFormats.PDF:
                    Directory.CreateDirectory(_pdfReportsPath);
                    Report report = new Report();
                    report.Load(Application.StartupPath + "ReportsStyles/did_not_filled_punishment_limit_farmers_report.frx");
                    report.RegisterData(reportData, "NotFilledPunishmentLimitFarmersReportModelRef");
                    report.SetParameterValue("WeighBridgeFiltered", includeWeighBridge);
                    report.SetParameterValue("WeighBridgeName", weighBridgeName);
                    report.SetParameterValue("IncludeHasDamageReport", includeHasDamageReport);
                    report.SetParameterValue("TotalFarmerCount", _farmerDataController.GetFarmerCount(weighBridgeOrderInt, includeWeighBridge));
                    report.Prepare();
                    
                    ExportPdf(report, $"{_pdfReportsPath}/{fileMainName}.pdf");
                    break;

                case ReportFormats.Excel:
                    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                    Directory.CreateDirectory(_excelReportsPath);
                    var fileInfo = new FileInfo($"{_excelReportsPath}/{fileMainName}.xlsx");
                    using (var package = new ExcelPackage(fileInfo))
                    {
                        ExcelWorksheet excelWorksheet = package.Workbook.Worksheets.Add(fileMainName);
                        excelWorksheet.Cells.LoadFromCollection<NotFilledPunishmentLimitFarmersReportModel>(reportData, true);
                        package.Save();
                    }
                    break;
            }
        }

        public void AnalyzeFilledCommitmentTonnageFarmersReport(ReportRequestModel requestModel)
        {
            int.TryParse(requestModel.GroupNoOrderNoMouseNoWeighBridgeOrderIdentityNo, out var weighBridgeOrderInt);
            var includeWeighBridge = requestModel.IncludeWeighBridge;
            var reportData = _reportDataController.GetReportDataForFilledCommitmentTonnageFarmersReport(weighBridgeOrderInt, includeWeighBridge);
            var weighBridgeName = reportData.Count == 0 ? string.Empty : reportData.First().WeighBridge;
            var weighBridgeFileText = includeWeighBridge ? $"_{weighBridgeName?.Replace(" ", ("_")).ToLower()}_kantarı_filtreli" : string.Empty;
            var fileMainName = $"10_kotasını_geçen_çiftçiler{weighBridgeFileText}_{DateTime.Now.ToString("dd_MM_yyyy_HH_mm")}";

            switch (requestModel.ReportFormat)
            {
                case ReportFormats.PDF:
                    Directory.CreateDirectory(_pdfReportsPath);
                    Report report = new Report();
                    report.Load(Application.StartupPath + "ReportsStyles/filled_commitment_tonnage_farmers_report.frx");
                    report.RegisterData(reportData, "FilledCommitmentTonnageFarmersReportModelRef");
                    report.SetParameterValue("WeighBridgeFiltered", includeWeighBridge);
                    report.SetParameterValue("WeighBridgeName", weighBridgeName);
                    report.SetParameterValue("TotalFarmerCount", _farmerDataController.GetFarmerCount(weighBridgeOrderInt, includeWeighBridge));
                    report.Prepare();

                    ExportPdf(report, $"{_pdfReportsPath}/{fileMainName}.pdf");
                    break;

                case ReportFormats.Excel:
                    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                    Directory.CreateDirectory(_excelReportsPath);
                    var fileInfo = new FileInfo($"{_excelReportsPath}/{fileMainName}.xlsx");
                    using (var package = new ExcelPackage(fileInfo))
                    {
                        ExcelWorksheet excelWorksheet = package.Workbook.Worksheets.Add(fileMainName);
                        excelWorksheet.Cells.LoadFromCollection<FilledCommitmentTonnageFarmersReportModel>(reportData, true);
                        package.Save();
                    }
                    break;
            }
        }

        public void AnalyzeHasDamageReportFarmersReport(ReportRequestModel requestModel)
        {
            int.TryParse(requestModel.GroupNoOrderNoMouseNoWeighBridgeOrderIdentityNo, out var weighBridgeOrderInt);
            var includeWeighBridge = requestModel.IncludeWeighBridge;
            var reportData = _farmerDataController.GetReportDataForHasDamageReportFarmersReport(weighBridgeOrderInt, includeWeighBridge);
            var weighBridgeName = reportData.Count == 0 ? string.Empty : reportData.First().WeighBridge;
            var weighBridgeFileText = includeWeighBridge ? $"_{weighBridgeName?.Replace(" ", ("_")).ToLower()}_kantarı_filtreli" : string.Empty;
            var fileMainName = $"11_hasar_tespit_raporu_olan_çiftçiler{weighBridgeFileText}_{DateTime.Now.ToString("dd_MM_yyyy_HH_mm")}";

            switch (requestModel.ReportFormat)
            {
                case ReportFormats.PDF:
                    Directory.CreateDirectory(_pdfReportsPath);
                    Report report = new Report();
                    report.Load(Application.StartupPath + "ReportsStyles/has_damage_report_farmers_report.frx");
                    report.RegisterData(reportData, "DidNotDeliveredFarmerReportModelRef");
                    report.SetParameterValue("WeighBridgeFiltered", includeWeighBridge);
                    report.SetParameterValue("WeighBridgeName", weighBridgeName);
                    report.Prepare();

                    ExportPdf(report, $"{_pdfReportsPath}/{fileMainName}.pdf");
                    break;

                case ReportFormats.Excel:
                    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                    Directory.CreateDirectory(_excelReportsPath);
                    var fileInfo = new FileInfo($"{_excelReportsPath}/{fileMainName}.xlsx");
                    using (var package = new ExcelPackage(fileInfo))
                    {
                        ExcelWorksheet excelWorksheet = package.Workbook.Worksheets.Add(fileMainName);
                        excelWorksheet.Cells.LoadFromCollection<DidNotDeliveredFarmerReportModel>(reportData, true);
                        package.Save();
                    }
                    break;
            }
        }

        public void AnalyzeFactoryCompareReport(ReportRequestModel requestModel)
        {
            var includeIdentityNo = requestModel.IncludeIdentityNo;
            var reportData = _farmerDataController.GetReportDataForFactoryCompareReport(requestModel.GroupNoOrderNoMouseNoWeighBridgeOrderIdentityNo, includeIdentityNo);
            var identityNo = reportData.Count == 0 ? string.Empty : reportData.First().IdentityNo;
            var nameSurname = reportData.Count == 0 ? string.Empty : reportData.First().NameSurname;
            var identityNoFilteredFileText = includeIdentityNo ? $"_{identityNo}_{nameSurname?.Replace(" ", "_").ToLower()}" : string.Empty;
            var fileMainName = $"12_fabrika_karşılaştırması{identityNoFilteredFileText}_{DateTime.Now.ToString("dd_MM_yyyy_HH_mm")}";

            switch (requestModel.ReportFormat)
            {
                case ReportFormats.PDF:
                    Directory.CreateDirectory(_pdfReportsPath);
                    Report report = new Report();
                    report.Load(Application.StartupPath + "ReportsStyles/factory_compare_report.frx");
                    report.RegisterData(reportData, "FactoryCompareReportModelRef");
                    report.SetParameterValue("IncludeIdentityNo", includeIdentityNo);
                    report.SetParameterValue("IdentityNo", identityNo);
                    report.SetParameterValue("NameSurname", nameSurname);
                    report.Prepare();

                    ExportPdf(report, $"{_pdfReportsPath}/{fileMainName}.pdf");
                    break;

                case ReportFormats.Excel:
                    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                    Directory.CreateDirectory(_excelReportsPath);
                    var fileInfo = new FileInfo($"{_excelReportsPath}/{fileMainName}.xlsx");
                    using (var package = new ExcelPackage(fileInfo))
                    {
                        ExcelWorksheet excelWorksheet = package.Workbook.Worksheets.Add(fileMainName);
                        excelWorksheet.Cells.LoadFromCollection<FactoryCompareReportModel>(reportData, true);
                        package.Save();
                    }
                    break;
            }
        }
        private void ExportPdf(Report report, string filePath)
        {
            PDFSimpleExport pdfExport = new PDFSimpleExport();
            pdfExport.Export(report, filePath);
            pdfExport.Dispose();
        }

        private static double? SetToZeroIfNegative(double? value)
        {
            return value <= 0 ? 0 : value;
        }
    }
}
