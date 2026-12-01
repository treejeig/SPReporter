using SPReporter.ExcelDataReader;
using SPReporter.Helpers;
using SPReporter.DataAccess;
using SPReporter.DataModel;
using static SPReporter.Helpers.StaticValuesAndHelpers;

namespace SPReporter
{
    public partial class Home : Form
    {
        HomeFormController _homeFormController = new HomeFormController();
        DigestionController _digestionController = new DigestionController();
        DigestionPriceModel _digestionPriceModel = new DigestionPriceModel();
        DataAccessHelpers _dataAccessHelpers = new DataAccessHelpers();
        ReportDataAnalyzer _reportDataAnalyzer = new ReportDataAnalyzer();
        // Arka planda bir işlem (Excel yükleme, rapor üretme) sürerken true olur; aynı anda ikinci bir işlem başlatılmasını engeller.
        private bool _isBusy;

        public Home()
        {
            InitializeComponent();
            FormClosing += Home_FormClosing;
            PrepareHomeForm();
        }

        private void Home_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (_isBusy)
            {
                // İşlem yarıda kesilirse dosya yarım yazılabilir; bitmesini bekletiyoruz.
                MessageBox.Show(this, "Devam eden bir işlem var. Lütfen işlem bitene kadar bekleyiniz.", "İşlem Devam Ediyor", MessageBoxButtons.OK, MessageBoxIcon.Information);
                e.Cancel = true;
            }
        }

        private async void UpdateExcelFileButton_Click(object sender, EventArgs e)
        {
            if (_isBusy)
            {
                return;
            }

            using OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Excel Files |*.xlsx;*.xls;.*.xlsm",
                Title = "Rapor Dosyasını Seçiniz"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                var filePath = openFileDialog.FileName;
                await RunBusyAsync(
                    "Excel dosyası güncelleniyor.\nLütfen bekleyiniz...",
                    () =>
                    {
                        var reportData = new ReportDataReader(filePath).ReadFile();
                        new ReportDataUpdater(reportData).UpdateReportData();
                    },
                    "Excel dosyası güncellendi.",
                    "Excel Dosyası Güncellenemedi",
                    "Excel (tesellüm) dosyası güncellenirken beklenmeyen bir hata oluştu. Mevcut veriler değiştirilmedi.");
            }
        }

        private async void UpdateFarmerListButton_Click(object sender, EventArgs e)
        {
            if (_isBusy)
            {
                return;
            }

            using OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Excel Files |*.xlsx;*.xls;.*.xlsm",
                Title = "Üretici Dosyasını Seçiniz"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                var filePath = openFileDialog.FileName;
                await RunBusyAsync(
                    "Üretici listesi güncelleniyor.\nLütfen bekleyiniz...",
                    () =>
                    {
                        var farmerData = new FarmerDataReader(filePath).ReadFile();
                        new FarmerDataUpdater(farmerData).UpdateFarmerList();
                    },
                    "Üretici Listesi güncellendi.",
                    "Üretici Listesi Güncellenemedi",
                    "Üretici listesi güncellenirken beklenmeyen bir hata oluştu. Mevcut üretici listesi değiştirilmedi.");
            }
        }

        private async void UpdateDigestionPriceButton_Click(object sender, EventArgs e)
        {
            if (_isBusy)
            {
                return;
            }

            if (DigestionPriceTextBox.Enabled && DigestionRateTextBox.Enabled)
            {
                var digestionRate = _dataAccessHelpers.DoubleTryParseWithComma(DigestionRateTextBox.Text);
                var digestionPrice = _dataAccessHelpers.DoubleTryParseWithComma(DigestionPriceTextBox.Text);

                // Geçersiz değer kaydedilirse sonraki Excel yüklemesinde tüm fiyatlar boş hesaplanır; bu yüzden kaydetmeden önce kontrol ediyoruz.
                // Kutular açık kalır, kullanıcı düzeltip tekrar deneyebilir.
                if (digestionRate == null || digestionRate <= 0)
                {
                    MessageBox.Show(this, "Digestion oranı geçerli bir sayı olmalı ve 0'dan büyük olmalı.\nOndalık ayırıcı olarak virgül kullanınız (örn. 16,5).", "Geçersiz Değer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    DigestionRateTextBox.Focus();
                    return;
                }
                if (digestionPrice == null || digestionPrice <= 0)
                {
                    MessageBox.Show(this, "Digestion fiyatı geçerli bir sayı olmalı ve 0'dan büyük olmalı.\nOndalık ayırıcı olarak virgül kullanınız, binlik ayırıcı kullanmayınız (örn. 2262,5).", "Geçersiz Değer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    DigestionPriceTextBox.Focus();
                    return;
                }

                _digestionPriceModel.DigestionRate = digestionRate;
                _digestionPriceModel.DigestionPrice = digestionPrice;
                var digestionPriceModel = _digestionPriceModel;
                await RunBusyAsync(
                    "Digestion fiyatı güncelleniyor.\n Lütfen bekleyiniz...",
                    () =>
                    {
                        if (!new DigestionController().UpdateDigestionPrice(digestionPriceModel))
                        {
                            // Önceden bu durumda butonlar kapalı kalıyordu ve program yeniden açılmadan bir şey yapılamıyordu.
                            throw new ReportGenerationException("Digestion fiyatı kaydedilemedi: veritabanında güncellenecek digestion kaydı bulunamadı.");
                        }
                    },
                    "Digestion Fiyatı güncellendi.",
                    "Digestion Fiyatı Güncellenemedi",
                    "Digestion fiyatı güncellenirken beklenmeyen bir hata oluştu.");
            }
            else
            {
                DigestionRateTextBox.Enabled = true;
                DigestionPriceTextBox.Enabled = true;
                UpdateFarmerListButton.Enabled = false;
                UpdateExcelFileButton.Enabled = false;
                GenerateReportButton.Enabled = false;
                ChangeEnableAllReportRequestFields(false);
                Refresh();
            }
        }

        /// <summary>
        /// Uzun süren bir işi arka planda çalıştırır; bu sırada ekran donmaz ama butonlar ve giriş alanları kapalı kalır.
        /// İş bitince başarı mesajını gösterir, hata olursa HandleError ile kullanıcıya bildirir.
        /// </summary>
        private async Task RunBusyAsync(string busyMessage, Action work, string successMessage, string errorTitle, string unexpectedErrorMessage)
        {
            _isBusy = true;
            try
            {
                ChangeInformationLabelAndButtons(busyMessage, false);
                ChangeEnableAllReportRequestFields(false);
                await Task.Run(work);
                await EndOfProcessInformationAsync(successMessage);
            }
            catch (Exception ex)
            {
                HandleError(ex, errorTitle, unexpectedErrorMessage);
            }
            finally
            {
                _isBusy = false;
            }
        }

        public async Task EndOfProcessInformationAsync(string message, int waitTimeInMilliseconds = 1000)
        {
            ChangeInformationLabelAndButtons(message, false);
            await Task.Delay(waitTimeInMilliseconds);
            ChangeInformationLabelAndButtons(_mainLabelText, true);
            PrepareHomeForm();
        }

        private void ChangeInformationLabelAndButtons(string message, bool activate)
        {
            InformationLabel.Text = message;
            UpdateFarmerListButton.Enabled = activate;
            UpdateExcelFileButton.Enabled = activate;
            UpdateDigestionPriceButton.Enabled = activate;
            GenerateReportButton.Enabled = activate;
            UpdateFileUpdateTexts();
            Refresh();
        }

        private void PrepareHomeForm()
        {
            InformationLabel.Text = _mainLabelText;
            DigestionRateTextBox.Enabled = false;
            DigestionPriceTextBox.Enabled = false;
            UpdateFarmerListButton.Enabled = true;
            UpdateExcelFileButton.Enabled = true;
            GenerateReportButton.Enabled = true;
            ReportRequestPDFRadioButton.Checked = true;
            ReportRequestExcelRadioButton.Checked = false;
            PrepareReportTypesComboBox();
            UpdateFileUpdateTexts();
            SetDigestionTexts();
            ChangeEnableAllReportRequestFields(true);
            Refresh();
        }

        private void PrepareReportTypesComboBox()
        {
            ReportOptionsComboBox.DisplayMember = "ReportName";
            ReportOptionsComboBox.ValueMember = "ReportValue";
            ReportOptionsComboBox.DataSource = _reportTypes;
            ReportOptionsComboBox.SelectedIndex = 0;
        }

        private void UpdateFileUpdateTexts()
        {
            ExcelFileLastUpdateLabel.Text = GenerateLastUpdateText(_homeFormController.GetFileLastUpdateDate("excel_file"));
            FarmerListLastUpdateLabel.Text = GenerateLastUpdateText(_homeFormController.GetFileLastUpdateDate("farmer_file"));
        }

        private void SetDigestionTexts()
        {
            _digestionPriceModel = _digestionController.GetDigestionPrice();
            DigestionRateTextBox.Text = _dataAccessHelpers.FormatWithComma(_digestionPriceModel.DigestionRate);
            DigestionPriceTextBox.Text = _dataAccessHelpers.FormatWithComma(_digestionPriceModel.DigestionPrice);
            digestionLastUpdateLabel.Text = GenerateLastUpdateText(_digestionPriceModel.LastUpdate?.ToString(_customDateTimeFormatOnScreen));
        }

        private string GenerateLastUpdateText(string? lastUpdateText)
        {
            return _fileLastUpdateDateText + lastUpdateText;
        }

        private void ReportOptionsComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ReportTypeModel selectedReportType = _reportTypes[ReportOptionsComboBox.SelectedIndex];
            switch (selectedReportType.ReportValue)
            {
                case ReportTypes.PersonalizedReport:
                    ReportRequestInputVisibleChangerWithText(_groupNoOrderNoLabelText, true);
                    ReportRequestIncludeDateTimeOrHasDamageReportVisibleChanger(false);
                    ReportRequestDateTimePickerVisibleChanger(false);
                    ReportRequestReportTypeRadioButtonVisibleChanger(true);
                    break;

                case ReportTypes.MouseGroupWithDateReport:
                    ReportRequestInputVisibleChangerWithText(_optionalWeighBridgeNoLabelText, true);
                    ReportRequestIncludeDateTimeOrHasDamageReportVisibleChanger(false);
                    ReportRequestDateTimePickerVisibleChanger(true);
                    ReportRequestReportTypeRadioButtonVisibleChanger(true);
                    break;

                case ReportTypes.MouseSpecificReport:
                case ReportTypes.MouseTotalFarmerReport:
                    ReportRequestInputVisibleChangerWithText(_mouseNoOptionalWeighBridgeNoLabelText, true);
                    ReportRequestIncludeDateTimeOrHasDamageReportVisibleChanger(true);
                    ChangeReportRequestIncludeDateTimeOrHasDamageReportCheckBoxText(_includeDatesCheckBoxText);
                    ReportRequestDateTimePickerVisibleChanger(true);
                    ReportRequestReportTypeRadioButtonVisibleChanger(true);
                    break;

                case ReportTypes.FactoryGroupNoReport:
                    ReportRequestInputVisibleChangerWithText(_groupNoLabelText, true);
                    ReportRequestIncludeDateTimeOrHasDamageReportVisibleChanger(false);
                    ReportRequestDateTimePickerVisibleChanger(false);
                    ReportRequestReportTypeRadioButtonVisibleChanger(true);
                    break;

                case ReportTypes.FactoryVillageReport:
                    ReportRequestInputVisibleChangerWithText(string.Empty, false);
                    ReportRequestIncludeDateTimeOrHasDamageReportVisibleChanger(true);
                    ChangeReportRequestIncludeDateTimeOrHasDamageReportCheckBoxText(_includeDatesCheckBoxText);
                    ReportRequestDateTimePickerVisibleChanger(true);
                    ReportRequestReportTypeRadioButtonVisibleChanger(false);
                    break;

                case ReportTypes.FilledPunishmentLimitFarmersReport:
                case ReportTypes.FilledCommitmentTonnageFarmersReport:
                case ReportTypes.HasDamageReportFarmersReport:
                    ReportRequestInputVisibleChangerWithText(_optionalWeighBridgeNoLabelText, true);
                    ReportRequestIncludeDateTimeOrHasDamageReportVisibleChanger(false);
                    ReportRequestDateTimePickerVisibleChanger(false);
                    ReportRequestReportTypeRadioButtonVisibleChanger(true);
                    break;

                case ReportTypes.DidNotDeliveredFarmersReport:
                case ReportTypes.DidNotFilledPunishmentLimitFarmersReport:
                    ReportRequestInputVisibleChangerWithText(_optionalWeighBridgeNoLabelText, true);
                    ReportRequestIncludeDateTimeOrHasDamageReportVisibleChanger(true);
                    ChangeReportRequestIncludeDateTimeOrHasDamageReportCheckBoxText(_includeHasDamageReportCheckBoxText);
                    ChangeReportRequestIncludeDateTimeOrHasDamageReportCheckBoxCheck(true);
                    ReportRequestDateTimePickerVisibleChanger(false);
                    ReportRequestReportTypeRadioButtonVisibleChanger(true);
                    break;

                case ReportTypes.FactoryCompareReport:
                    ReportRequestInputVisibleChangerWithText(_optionalIdentityNoLabelText, true);
                    ReportRequestIncludeDateTimeOrHasDamageReportVisibleChanger(false);
                    ChangeReportRequestIncludeDateTimeOrHasDamageReportCheckBoxCheck(false);
                    ReportRequestDateTimePickerVisibleChanger(false);
                    ReportRequestReportTypeRadioButtonVisibleChanger(true);
                    break;
            }
            Refresh();
        }

        private void ReportRequestInputVisibleChangerWithText(string text, bool visible)
        {
            ReportRequestInputLabel.Text = text;
            ReportRequestInputTextBox.Text = string.Empty;
            ReportRequestInputLabel.Visible = visible;
            ReportRequestInputTextBox.Visible = visible;
        }

        private void ReportRequestDateTimePickerVisibleChanger(bool visible)
        {
            ReportRequestStartDateLabel.Visible = visible;
            ReportRequestEndDateLabel.Visible = visible;
            ReportRequestStartDateDateTimePicker.Visible = visible;
            ReportRequestEndDateDateTimePicker.Visible = visible;
            if (visible)
            {
                ReportRequestStartDateDateTimePicker.Value = DateTime.Now.AddMonths(-1);
                ReportRequestEndDateDateTimePicker.Value = DateTime.Now;
            }
        }

        private void ReportRequestIncludeDateTimeOrHasDamageReportVisibleChanger(bool visible)
        {
            ReportRequestIncludeDatesOrHasDamageReportCheckBox.Visible = visible;
            ChangeReportRequestIncludeDateTimeOrHasDamageReportCheckBoxCheck(false);
        }

        private void ChangeReportRequestIncludeDateTimeOrHasDamageReportCheckBoxText(string text)
        {
            ReportRequestIncludeDatesOrHasDamageReportCheckBox.Text = text;
        }

        private void ChangeReportRequestIncludeDateTimeOrHasDamageReportCheckBoxCheck(bool check)
        {
            ReportRequestIncludeDatesOrHasDamageReportCheckBox.Checked = check;
        }

        private void ReportRequestReportTypeRadioButtonVisibleChanger(bool visible)
        {
            ReportRequestReportFormatLabel.Visible = visible;
            ReportRequestPDFRadioButton.Visible = visible;
            ReportRequestExcelRadioButton.Visible = visible;
            if (visible)
            {
                ReportRequestPDFRadioButton.Checked = visible;
                ReportRequestExcelRadioButton.Checked = !visible;
            }
        }

        private async void GenerateReportButton_Click(object sender, EventArgs e)
        {
            if (_isBusy)
            {
                return;
            }

            var selectedReportType = _reportTypes[ReportOptionsComboBox.SelectedIndex].ReportValue;
            var inputText = ReportRequestInputTextBox.Text;

            var validationError = ValidateReportInput(selectedReportType, inputText);
            if (validationError != null)
            {
                _isBusy = true;
                try
                {
                    await EndOfProcessInformationAsync(validationError);
                }
                finally
                {
                    _isBusy = false;
                }
                return;
            }

            // Ekrandaki değerler arka plana geçmeden önce okunur; rapor üretimi arka planda çalışır.
            var reportRequestModel = BuildReportRequest(selectedReportType, inputText);
            var generateReport = GetReportGenerator(selectedReportType);
            await RunBusyAsync(
                "Rapor hazırlanıyor.\nLütfen bekleyiniz...",
                () => generateReport(reportRequestModel),
                "Rapor hazırlandı.",
                "Rapor Oluşturulamadı",
                "Rapor oluşturulurken beklenmeyen bir hata oluştu.");
        }

        /// <summary>
        /// Hatayı kullanıcıya anlaşılır şekilde gösterir, ayrıntısını Masaüstü\SPRaporları\Hatalar klasörüne yazar
        /// ve ekranı tekrar kullanılabilir hale getirir.
        /// </summary>
        private void HandleError(Exception ex, string title, string unexpectedErrorMessage)
        {
            string shortText;
            string fullText;
            if (ex is ReportGenerationException reportException)
            {
                shortText = reportException.ToShortText(10);
                fullText = reportException.ToFullText();
            }
            else
            {
                shortText = $"{unexpectedErrorMessage}{Environment.NewLine}{ex.Message}";
                fullText = $"{unexpectedErrorMessage}{Environment.NewLine}{ex}";
            }

            var logPath = WriteErrorLog(fullText);
            var logText = logPath != null ? $"{Environment.NewLine}{Environment.NewLine}Ayrıntılar şu dosyaya kaydedildi:{Environment.NewLine}{logPath}" : string.Empty;
            MessageBox.Show(this, shortText + logText, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            ChangeInformationLabelAndButtons(_mainLabelText, true);
            PrepareHomeForm();
        }

        private static string? WriteErrorLog(string text)
        {
            try
            {
                var logDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "SPRaporları", "Hatalar");
                Directory.CreateDirectory(logDirectory);
                var logPath = Path.Combine(logDirectory, $"hata_{DateTime.Now:dd_MM_yyyy_HH_mm_ss}.txt");
                File.WriteAllText(logPath, text);
                return logPath;
            }
            catch
            {
                return null;
            }
        }

        private static string? ValidateReportInput(ReportTypes reportType, string inputText)
        {
            return reportType switch
            {
                ReportTypes.PersonalizedReport when string.IsNullOrEmpty(inputText) || inputText.Split("-").Length != 2 => "Lütfen Grup No - Sıra No giriniz.",
                ReportTypes.MouseSpecificReport or ReportTypes.MouseTotalFarmerReport when string.IsNullOrEmpty(inputText) => "Lütfen Maus No giriniz.",
                ReportTypes.FactoryGroupNoReport when string.IsNullOrEmpty(inputText) => "Lütfen Grup No giriniz.",
                _ => null,
            };
        }

        private ReportRequestModel BuildReportRequest(ReportTypes reportType, string inputText)
        {
            var reportRequestModel = new ReportRequestModel
            {
                ReportFormat = ReportRequestPDFRadioButton.Checked ? ReportFormats.PDF : ReportFormats.Excel,
            };
            var checkBoxChecked = ReportRequestIncludeDatesOrHasDamageReportCheckBox.Checked;
            var hasInput = !string.IsNullOrEmpty(inputText);

            switch (reportType)
            {
                case ReportTypes.PersonalizedReport:
                case ReportTypes.FactoryGroupNoReport:
                    reportRequestModel.GroupNoOrderNoMouseNoWeighBridgeOrderIdentityNo = inputText;
                    break;

                case ReportTypes.MouseGroupWithDateReport:
                    // Kantar no opsiyonel.
                    reportRequestModel.IncludeWeighBridge = hasInput;
                    reportRequestModel.WeighBridgeOrder = int.TryParse(inputText, out var weighBridgeOrder) ? weighBridgeOrder : null;
                    SetReportDates(reportRequestModel);
                    break;

                case ReportTypes.MouseSpecificReport:
                case ReportTypes.MouseTotalFarmerReport:
                    // Giriş "MausNo" ya da "MausNo-KantarNo" şeklinde.
                    var mouseNoParts = inputText.Split("-");
                    reportRequestModel.GroupNoOrderNoMouseNoWeighBridgeOrderIdentityNo = mouseNoParts[0];
                    reportRequestModel.IncludeDates = checkBoxChecked;
                    if (reportRequestModel.IncludeDates)
                    {
                        SetReportDates(reportRequestModel);
                    }
                    reportRequestModel.IncludeWeighBridge = mouseNoParts.Length > 1;
                    if (reportRequestModel.IncludeWeighBridge)
                    {
                        reportRequestModel.WeighBridgeOrder = int.TryParse(mouseNoParts[1], out var mouseWeighBridgeOrder) ? mouseWeighBridgeOrder : null;
                    }
                    break;

                case ReportTypes.FactoryVillageReport:
                    reportRequestModel.IncludeDates = checkBoxChecked;
                    if (reportRequestModel.IncludeDates)
                    {
                        SetReportDates(reportRequestModel);
                    }
                    break;

                case ReportTypes.DidNotDeliveredFarmersReport:
                case ReportTypes.DidNotFilledPunishmentLimitFarmersReport:
                    // Kantar no opsiyonel; checkbox burada "Hasar tespit raporluları dahil et" anlamında.
                    reportRequestModel.IncludeWeighBridge = hasInput;
                    reportRequestModel.GroupNoOrderNoMouseNoWeighBridgeOrderIdentityNo = inputText;
                    reportRequestModel.IncludeHasDamageReport = checkBoxChecked;
                    break;

                case ReportTypes.FilledPunishmentLimitFarmersReport:
                case ReportTypes.FilledCommitmentTonnageFarmersReport:
                case ReportTypes.HasDamageReportFarmersReport:
                    // Kantar no opsiyonel.
                    reportRequestModel.IncludeWeighBridge = hasInput;
                    reportRequestModel.GroupNoOrderNoMouseNoWeighBridgeOrderIdentityNo = inputText;
                    break;

                case ReportTypes.FactoryCompareReport:
                    // TC kimlik no opsiyonel.
                    reportRequestModel.IncludeIdentityNo = hasInput;
                    reportRequestModel.GroupNoOrderNoMouseNoWeighBridgeOrderIdentityNo = inputText;
                    break;
            }
            return reportRequestModel;
        }

        private void SetReportDates(ReportRequestModel reportRequestModel)
        {
            reportRequestModel.StartDate = ReportRequestStartDateDateTimePicker.Value;
            reportRequestModel.EndDate = ReportRequestEndDateDateTimePicker.Value;
        }

        private Action<ReportRequestModel> GetReportGenerator(ReportTypes reportType)
        {
            return reportType switch
            {
                ReportTypes.PersonalizedReport => _reportDataAnalyzer.AnalyzePersonalizedReport,
                ReportTypes.MouseGroupWithDateReport => _reportDataAnalyzer.AnalyzeMouseGroupWithDateReport,
                ReportTypes.MouseSpecificReport => _reportDataAnalyzer.AnalyzeMouseSpecificReport,
                ReportTypes.MouseTotalFarmerReport => _reportDataAnalyzer.AnalyzeMouseTotalFarmerReport,
                ReportTypes.FactoryGroupNoReport => _reportDataAnalyzer.AnalyzeFactoryGroupNoReport,
                ReportTypes.FactoryVillageReport => _reportDataAnalyzer.AnalyzeFactoryVillageReport,
                ReportTypes.DidNotDeliveredFarmersReport => _reportDataAnalyzer.AnalyzeDidNotDeliveredFarmersReport,
                ReportTypes.FilledPunishmentLimitFarmersReport => _reportDataAnalyzer.AnalyzeFilledPunishmentLimitFarmersReport,
                ReportTypes.DidNotFilledPunishmentLimitFarmersReport => _reportDataAnalyzer.AnalyzeDidNotFilledPunishmentLimitFarmersReport,
                ReportTypes.FilledCommitmentTonnageFarmersReport => _reportDataAnalyzer.AnalyzeFilledCommitmentTonnageFarmersReport,
                ReportTypes.HasDamageReportFarmersReport => _reportDataAnalyzer.AnalyzeHasDamageReportFarmersReport,
                ReportTypes.FactoryCompareReport => _reportDataAnalyzer.AnalyzeFactoryCompareReport,
                _ => throw new ArgumentOutOfRangeException(nameof(reportType), reportType, "Bilinmeyen rapor türü."),
            };
        }

        private void ReportRequestInputTextBox_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.Enter)
            {
                GenerateReportButton_Click(sender, e);
            }
        }

        private void ChangeEnableAllReportRequestFields(bool enable)
        {
            ReportOptionsComboBox.Enabled = enable;
            ReportRequestInputTextBox.Enabled = enable;
            ReportRequestStartDateDateTimePicker.Enabled = enable;
            ReportRequestEndDateDateTimePicker.Enabled = enable;
            ReportRequestIncludeDatesOrHasDamageReportCheckBox.Enabled = enable;
        }
    }
}
