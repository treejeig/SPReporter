using FastReport;
using FastReport.Export.PdfSimple;
using OfficeOpenXml;
using SPReporter.DataAccess;
using SPReporter.DataModel;
using SPReporter.DataModel.ReportModels;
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
            double? punishmentLimit = farmer.CommitmentTonnage * _punishmentLimitRate;
            double? leftToPunishmentLimit = SetToZeroIfNegative(punishmentLimit - withoutWastageTotalInTonnage);
            var fileMainName = $"01_{groupNoInt}_{orderNoInt}_{ToFileNamePart(farmer.NameSurname)}_{Timestamp()}";

            ExportReport(requestModel.ReportFormat, reportData, fileMainName, "personalized_report.frx", "PersonalizedReportModelRef", () => new()
            {
                ["DigestionPrice"] = digestionPrice.DigestionPrice,
                ["CommitmentTonnage"] = farmer.CommitmentTonnage,
                ["PunishmentLimit"] = punishmentLimit,
                ["LeftToPunishmentLimit"] = leftToPunishmentLimit,
                ["AveragePrice"] = averagePrice,
            });
        }

        public void AnalyzeMouseGroupWithDateReport(ReportRequestModel requestModel)
        {
            var startDate = requestModel.StartDate;
            var endDate = requestModel.EndDate;
            var includeWeighBridge = requestModel.IncludeWeighBridge;
            var weighBridgeOrder = requestModel.WeighBridgeOrder;
            var reportData = _reportDataController.GetReportDataForMouseGroupWithDateReport(startDate, endDate, includeWeighBridge, weighBridgeOrder);
            var weighBridgeName = reportData.Count == 0 ? string.Empty : reportData.First().WeighBridge;
            var weighBridgeSpecificFileText = includeWeighBridge ? $"_{ToFileNamePart(weighBridgeName)}_kantarı" : string.Empty;
            var filteredFileText = weighBridgeSpecificFileText + DateRangeFileText(startDate, endDate) + "_filtreli";
            var fileMainName = $"02_maus_dökümü{filteredFileText}_{Timestamp()}";

            ExportReport(requestModel.ReportFormat, reportData, fileMainName, "mouse_group_with_date_report.frx", "MouseGroupWithDateReportModelRef", () => new()
            {
                ["WeighBridgeFiltered"] = includeWeighBridge,
                ["WeighBridgeName"] = weighBridgeName,
                ["DateFiltered"] = true,
                ["StartDate"] = startDate?.ToString("dd/MM/yyyy"),
                ["EndDate"] = endDate?.ToString("dd/MM/yyyy"),
            });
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
            var fileMainName = $"03_maus_no_{mouseNoInt}_özel_dökümü{MouseFilterFileText(includeDates, includeWeighBridge, weighBridgeName, startDate, endDate)}_{Timestamp()}";

            ExportReport(requestModel.ReportFormat, reportData, fileMainName, "mouse_specific_report.frx", "MouseSpecificReportModelRef", () => new()
            {
                ["MouseNo"] = mouseNoInt,
                ["WeighBridgeFiltered"] = includeWeighBridge,
                ["WeighBridgeName"] = weighBridgeName,
                ["DateFiltered"] = includeDates,
                ["StartDate"] = DateParameter(startDate),
                ["EndDate"] = DateParameter(endDate),
            });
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
            var fileMainName = $"04_maus_no_{mouseNoInt}_kişi_gruplu_özel_dökümü{MouseFilterFileText(includeDates, includeWeighBridge, weighBridgeName, startDate, endDate)}_{Timestamp()}";

            ExportReport(requestModel.ReportFormat, reportData, fileMainName, "mouse_total_farmer_report.frx", "MouseTotalFarmerReportModelRef", () => new()
            {
                ["MouseNo"] = mouseNoInt,
                ["WeighBridgeFiltered"] = includeWeighBridge,
                ["WeighBridgeName"] = weighBridgeName,
                ["DateFiltered"] = includeDates,
                ["StartDate"] = DateParameter(startDate),
                ["EndDate"] = DateParameter(endDate),
            });
        }

        public void AnalyzeFactoryGroupNoReport(ReportRequestModel requestModel)
        {
            int.TryParse(requestModel.GroupNoOrderNoMouseNoWeighBridgeOrderIdentityNo, out var groupNoInt);
            var reportData = _reportDataController.GetReportDataForFactoryGroupNoReport(groupNoInt);
            var weighBridge = reportData.Count == 0 ? string.Empty : reportData.First().WeighBridge;
            var village = reportData.Count == 0 ? string.Empty : reportData.First().Village;
            var fileMainName = $"05_fabrika_grup_{groupNoInt}_{Timestamp()}";

            ExportReport(requestModel.ReportFormat, reportData, fileMainName, "factory_group_report.frx", "FactoryGroupNoReportModelRef", () => new()
            {
                ["GroupNo"] = groupNoInt,
                ["WeighBridge"] = weighBridge,
                ["Village"] = village,
            });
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
            var filteredFileText = includeDates ? DateRangeFileText(startDate, endDate) + "_filtreli" : string.Empty;
            var fileMainName = $"06_fabrika_köy{filteredFileText}_{Timestamp()}";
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

            // Bu rapor iç içe (bölge > kantar > köy) olduğu için sadece PDF olarak üretiliyor.
            ExportPdfReport(reportList, fileMainName, "factory_village_report.frx", "FactoryVillageReportReportModelRef", new()
            {
                ["DateFiltered"] = includeDates,
                ["StartDate"] = DateParameter(startDate),
                ["EndDate"] = DateParameter(endDate),
            });
        }

        public void AnalyzeDidNotDeliveredFarmersReport(ReportRequestModel requestModel)
        {
            int.TryParse(requestModel.GroupNoOrderNoMouseNoWeighBridgeOrderIdentityNo, out var weighBridgeOrderInt);
            var includeWeighBridge = requestModel.IncludeWeighBridge;
            var includeHasDamageReport = requestModel.IncludeHasDamageReport;
            var reportData = _farmerDataController.GetReportDataForDidNotDeliveredFarmersReport(weighBridgeOrderInt, includeWeighBridge, includeHasDamageReport);
            var weighBridgeName = reportData.Count == 0 ? string.Empty : reportData.First().WeighBridge;
            var fileMainName = $"07_tesellüm_yapmayan_çiftçiler{DamageReportFileText(includeHasDamageReport)}{WeighBridgeFilterFileText(includeWeighBridge, weighBridgeName)}_{Timestamp()}";

            ExportReport(requestModel.ReportFormat, reportData, fileMainName, "did_not_delivered_farmers_report.frx", "DidNotDeliveredFarmerReportModelRef", () => new()
            {
                ["WeighBridgeFiltered"] = includeWeighBridge,
                ["WeighBridgeName"] = weighBridgeName,
                ["IncludeHasDamageReport"] = includeHasDamageReport,
            });
        }

        public void AnalyzeFilledPunishmentLimitFarmersReport(ReportRequestModel requestModel)
        {
            int.TryParse(requestModel.GroupNoOrderNoMouseNoWeighBridgeOrderIdentityNo, out var weighBridgeOrderInt);
            var includeWeighBridge = requestModel.IncludeWeighBridge;
            var reportData = _reportDataController.GetReportDataForFilledPunishmentLimitFarmersReport(weighBridgeOrderInt, includeWeighBridge);
            var weighBridgeName = reportData.Count == 0 ? string.Empty : reportData.First().WeighBridge;
            var fileMainName = $"08_ceza_sınırını_dolduran_çiftçiler{WeighBridgeFilterFileText(includeWeighBridge, weighBridgeName)}_{Timestamp()}";

            ExportReport(requestModel.ReportFormat, reportData, fileMainName, "filled_punishment_limit_farmers_report.frx", "FilledPunishmentLimitFarmersReportModelRef", () => new()
            {
                ["WeighBridgeFiltered"] = includeWeighBridge,
                ["WeighBridgeName"] = weighBridgeName,
                ["TotalFarmerCount"] = _farmerDataController.GetFarmerCount(weighBridgeOrderInt, includeWeighBridge),
            });
        }

        public void AnalyzeDidNotFilledPunishmentLimitFarmersReport(ReportRequestModel requestModel)
        {
            int.TryParse(requestModel.GroupNoOrderNoMouseNoWeighBridgeOrderIdentityNo, out var weighBridgeOrderInt);
            var includeWeighBridge = requestModel.IncludeWeighBridge;
            var includeHasDamageReport = requestModel.IncludeHasDamageReport;
            var reportData = _reportDataController.GetReportDataForNotFilledPunishmentLimitFarmersReport(weighBridgeOrderInt, includeWeighBridge, includeHasDamageReport);
            var weighBridgeName = reportData.Count == 0 ? string.Empty : reportData.First().WeighBridge;
            var fileMainName = $"09_ceza_sınırını_doldurmayan_çiftçiler{DamageReportFileText(includeHasDamageReport)}{WeighBridgeFilterFileText(includeWeighBridge, weighBridgeName)}_{Timestamp()}";

            ExportReport(requestModel.ReportFormat, reportData, fileMainName, "did_not_filled_punishment_limit_farmers_report.frx", "NotFilledPunishmentLimitFarmersReportModelRef", () => new()
            {
                ["WeighBridgeFiltered"] = includeWeighBridge,
                ["WeighBridgeName"] = weighBridgeName,
                ["IncludeHasDamageReport"] = includeHasDamageReport,
                ["TotalFarmerCount"] = _farmerDataController.GetFarmerCount(weighBridgeOrderInt, includeWeighBridge),
            });
        }

        public void AnalyzeFilledCommitmentTonnageFarmersReport(ReportRequestModel requestModel)
        {
            int.TryParse(requestModel.GroupNoOrderNoMouseNoWeighBridgeOrderIdentityNo, out var weighBridgeOrderInt);
            var includeWeighBridge = requestModel.IncludeWeighBridge;
            var reportData = _reportDataController.GetReportDataForFilledCommitmentTonnageFarmersReport(weighBridgeOrderInt, includeWeighBridge);
            var weighBridgeName = reportData.Count == 0 ? string.Empty : reportData.First().WeighBridge;
            var fileMainName = $"10_kotasını_geçen_çiftçiler{WeighBridgeFilterFileText(includeWeighBridge, weighBridgeName)}_{Timestamp()}";

            ExportReport(requestModel.ReportFormat, reportData, fileMainName, "filled_commitment_tonnage_farmers_report.frx", "FilledCommitmentTonnageFarmersReportModelRef", () => new()
            {
                ["WeighBridgeFiltered"] = includeWeighBridge,
                ["WeighBridgeName"] = weighBridgeName,
                ["TotalFarmerCount"] = _farmerDataController.GetFarmerCount(weighBridgeOrderInt, includeWeighBridge),
            });
        }

        public void AnalyzeHasDamageReportFarmersReport(ReportRequestModel requestModel)
        {
            int.TryParse(requestModel.GroupNoOrderNoMouseNoWeighBridgeOrderIdentityNo, out var weighBridgeOrderInt);
            var includeWeighBridge = requestModel.IncludeWeighBridge;
            var reportData = _farmerDataController.GetReportDataForHasDamageReportFarmersReport(weighBridgeOrderInt, includeWeighBridge);
            var weighBridgeName = reportData.Count == 0 ? string.Empty : reportData.First().WeighBridge;
            var fileMainName = $"11_hasar_tespit_raporu_olan_çiftçiler{WeighBridgeFilterFileText(includeWeighBridge, weighBridgeName)}_{Timestamp()}";

            ExportReport(requestModel.ReportFormat, reportData, fileMainName, "has_damage_report_farmers_report.frx", "DidNotDeliveredFarmerReportModelRef", () => new()
            {
                ["WeighBridgeFiltered"] = includeWeighBridge,
                ["WeighBridgeName"] = weighBridgeName,
            });
        }

        public void AnalyzeFactoryCompareReport(ReportRequestModel requestModel)
        {
            var includeIdentityNo = requestModel.IncludeIdentityNo;
            var reportData = _farmerDataController.GetReportDataForFactoryCompareReport(requestModel.GroupNoOrderNoMouseNoWeighBridgeOrderIdentityNo, includeIdentityNo);
            var identityNo = reportData.Count == 0 ? string.Empty : reportData.First().IdentityNo;
            var nameSurname = reportData.Count == 0 ? string.Empty : reportData.First().NameSurname;
            var identityNoFilteredFileText = includeIdentityNo ? $"_{identityNo}_{ToFileNamePart(nameSurname)}" : string.Empty;
            var fileMainName = $"12_fabrika_karşılaştırması{identityNoFilteredFileText}_{Timestamp()}";

            ExportReport(requestModel.ReportFormat, reportData, fileMainName, "factory_compare_report.frx", "FactoryCompareReportModelRef", () => new()
            {
                ["IncludeIdentityNo"] = includeIdentityNo,
                ["IdentityNo"] = identityNo,
                ["NameSurname"] = nameSurname,
            });
        }

        /// <summary>
        /// Raporu seçilen formatta (PDF veya Excel) dışa aktarır.
        /// PDF parametreleri sadece PDF istendiğinde hesaplanır (bazıları veritabanı sorgusu içeriyor).
        /// </summary>
        private void ExportReport<T>(ReportFormats format, List<T> reportData, string fileMainName, string reportStyleFileName, string reportDataRefName, Func<Dictionary<string, object?>> pdfParameters)
        {
            switch (format)
            {
                case ReportFormats.PDF:
                    ExportPdfReport(reportData, fileMainName, reportStyleFileName, reportDataRefName, pdfParameters());
                    break;

                case ReportFormats.Excel:
                    ExportExcelReport(reportData, fileMainName);
                    break;
            }
        }

        private void ExportPdfReport<T>(List<T> reportData, string fileMainName, string reportStyleFileName, string reportDataRefName, Dictionary<string, object?> parameters)
        {
            Directory.CreateDirectory(_pdfReportsPath);
            using Report report = new Report();
            report.Load(Application.StartupPath + "ReportsStyles/" + reportStyleFileName);
            report.RegisterData(reportData, reportDataRefName);
            foreach (var parameter in parameters)
            {
                report.SetParameterValue(parameter.Key, parameter.Value);
            }
            report.Prepare();

            using PDFSimpleExport pdfExport = new PDFSimpleExport();
            pdfExport.Export(report, $"{_pdfReportsPath}/{fileMainName}.pdf");
        }

        private void ExportExcelReport<T>(List<T> reportData, string fileMainName)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            Directory.CreateDirectory(_excelReportsPath);
            var fileInfo = new FileInfo($"{_excelReportsPath}/{fileMainName}.xlsx");
            using var package = new ExcelPackage(fileInfo);
            // Excel sayfa adı en fazla 31 karakter olabilir; EPPlus fazlasını kendisi kesiyor.
            ExcelWorksheet excelWorksheet = package.Workbook.Worksheets.Add(fileMainName);
            excelWorksheet.Cells.LoadFromCollection(reportData, true);
            package.Save();
        }

        private static string Timestamp() => DateTime.Now.ToString("dd_MM_yyyy_HH_mm");

        private static string? ToFileNamePart(string? text) => text?.Replace(" ", "_").ToLower(new System.Globalization.CultureInfo("tr-TR"));

        private static string DateRangeFileText(DateTime? startDate, DateTime? endDate) =>
            $"_başlangıç_{startDate?.ToString("dd_MM_yyyy")}_bitiş_{endDate?.ToString("dd_MM_yyyy")}_tarih";

        private static object? DateParameter(DateTime? date) => date != null ? date?.ToString("dd/MM/yyyy") : DateTime.Now;

        private static string WeighBridgeFilterFileText(bool includeWeighBridge, string? weighBridgeName) =>
            includeWeighBridge ? $"_{ToFileNamePart(weighBridgeName)}_kantarı_filtreli" : string.Empty;

        private static string DamageReportFileText(bool includeHasDamageReport) =>
            $"_hasar_tespit_raporlular_{(includeHasDamageReport ? "dahil" : "hariç")}";

        private static string MouseFilterFileText(bool includeDates, bool includeWeighBridge, string? weighBridgeName, DateTime? startDate, DateTime? endDate)
        {
            if (!includeDates && !includeWeighBridge)
            {
                return string.Empty;
            }
            var weighBridgeText = includeWeighBridge ? $"_{ToFileNamePart(weighBridgeName)}_kantarı" : string.Empty;
            var dateText = includeDates ? DateRangeFileText(startDate, endDate) : string.Empty;
            return weighBridgeText + dateText + "_filtreli";
        }

        private static double? SetToZeroIfNegative(double? value)
        {
            return value <= 0 ? 0 : value;
        }
    }
}
