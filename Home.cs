using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Windows.Forms;
using System.Data;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.DirectoryServices;
using ExcelDataReader;
using System.Data.OleDb;
using System.Collections.Generic;
using SPReporter.ExcelDataReader;
using SPReporter.Helpers;
using SPReporter.DataAccess;
using SPReporter.DataModel;
using System.Globalization;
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
        public Home()
        {
            InitializeComponent();
            PrepareHomeForm();
        }

        private void UpdateExcelFileButton_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Excel Files |*.xlsx;*.xls;.*.xlsm",
                Title = "Rapor Dosyasını Seçiniz"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    ChangeInformationLabelAndButtons("Excel dosyası güncelleniyor.\nLütfen bekleyiniz...", false);
                    var filePath = openFileDialog.FileName;
                    var fileName = openFileDialog.SafeFileName;
                    var reportDataReader = new ReportDataReader(filePath);
                    var reportData = reportDataReader.ReadFile();
                    var reportDataUpdater = new ReportDataUpdater(reportData);
                    reportDataUpdater.UpdateReportData();
                    EndOfProcessInformation("Excel dosyası güncellendi.");
                }
                catch (Exception ex)
                {
                    File.WriteAllText("000_GenerateReportError.txt", ex.Message);
                    EndOfProcessInformation("Bir hata oluştu.\nLütfen bekleyiniz...", 3000);
                }
            }
        }

        private void UpdateFarmerListButton_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Excel Files |*.xlsx;*.xls;.*.xlsm",
                Title = "Üretici Dosyasını Seçiniz"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    ChangeInformationLabelAndButtons("Üretici listesi güncelleniyor.\nLütfen bekleyiniz...", false);
                    var filePath = openFileDialog.FileName;
                    var fileName = openFileDialog.SafeFileName;
                    var farmerDataReader = new FarmerDataReader(filePath);
                    var farmerData = farmerDataReader.ReadFile();
                    var farmerDataUpdater = new FarmerDataUpdater(farmerData);
                    farmerDataUpdater.UpdateFarmerList();
                    EndOfProcessInformation("Üretici Listesi güncellendi.");
                }
                catch (Exception ex)
                {
                    File.WriteAllText("000_UpdateFarmerListError.txt", ex.Message);
                    EndOfProcessInformation("Bir hata oluştu.\nLütfen bekleyiniz...", 3000);
                }

            }
        }

        private void UpdateDigestionPriceButton_Click(object sender, EventArgs e)
        {
            if (DigestionPriceTextBox.Enabled && DigestionRateTextBox.Enabled)
            {
                ChangeInformationLabelAndButtons("Digestion fiyatı güncelleniyor.\n Lütfen bekleyiniz...", false);
                _digestionPriceModel.DigestionRate = _dataAccessHelpers.DoubleTryParseWithComma(DigestionRateTextBox.Text);
                _digestionPriceModel.DigestionPrice = _dataAccessHelpers.DoubleTryParseWithComma(DigestionPriceTextBox.Text);
                if (_digestionController.UpdateDigestionPrice(_digestionPriceModel))
                {
                    EndOfProcessInformation("Digestion Fiyatı güncellendi.");
                    PrepareHomeForm();
                }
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

        public void EndOfProcessInformation(string message, int sleepTimeInMilliseconds = 1000)
        {
            ChangeInformationLabelAndButtons(message, false);
            Thread.Sleep(sleepTimeInMilliseconds);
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
            DigestionRateTextBox.Text = _digestionPriceModel.DigestionRate.ToString();
            DigestionPriceTextBox.Text = _digestionPriceModel.DigestionPrice.ToString();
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

        private void GenerateReportButton_Click(object sender, EventArgs e)
        {
            ReportTypeModel selectedReportType = _reportTypes[ReportOptionsComboBox.SelectedIndex];
            ReportRequestModel reportRequestModel = new ReportRequestModel();
            reportRequestModel.ReportFormat = ReportRequestPDFRadioButton.Checked ? ReportFormats.PDF : ReportFormats.Excel;
            switch (selectedReportType.ReportValue)
            {
                case ReportTypes.PersonalizedReport:
                    var inputTextGroupNoOrderNo = ReportRequestInputTextBox.Text;
                    var groupNoOrderNoText = inputTextGroupNoOrderNo?.Split("-");
                    if (string.IsNullOrEmpty(inputTextGroupNoOrderNo) || groupNoOrderNoText?.Length != 2)
                    {
                        EndOfProcessInformation("Lütfen Grup No - Sıra No giriniz.");
                    }
                    else
                    {
                        ChangeInformationLabelAndButtons("Rapor hazırlanıyor.\nLütfen bekleyiniz...", false);
                        reportRequestModel.GroupNoOrderNoMouseNoWeighBridgeOrderIdentityNo = inputTextGroupNoOrderNo;
                        _reportDataAnalyzer.AnalyzePersonalizedReport(reportRequestModel);
                        EndOfProcessInformation("Rapor hazırlandı.");
                    }
                    break;

                case ReportTypes.MouseGroupWithDateReport:
                    var inputTextWeighBridgeNo = ReportRequestInputTextBox.Text;
                    reportRequestModel.IncludeWeighBridge = !string.IsNullOrEmpty(inputTextWeighBridgeNo);
                    ChangeInformationLabelAndButtons("Rapor hazırlanıyor.\nLütfen bekleyiniz...", false);
                    reportRequestModel.StartDate = ReportRequestStartDateDateTimePicker.Value;
                    reportRequestModel.EndDate = ReportRequestEndDateDateTimePicker.Value;
                    reportRequestModel.WeighBridgeOrder = int.TryParse(inputTextWeighBridgeNo, out var weighBridgeOrderNoInt) ? weighBridgeOrderNoInt : null;
                    _reportDataAnalyzer.AnalyzeMouseGroupWithDateReport(reportRequestModel);
                    EndOfProcessInformation("Rapor hazırlandı.");
                    break;

                case ReportTypes.MouseSpecificReport:
                    var inputTextMouseNo = ReportRequestInputTextBox.Text;
                    var inputTextMouseNoText = inputTextMouseNo?.Split("-");
                    var includeWeighBridgeFilterMouseSpecific = inputTextMouseNoText?.Length > 1;
                    if (string.IsNullOrEmpty(inputTextMouseNo))
                    {
                        EndOfProcessInformation("Lütfen Maus No giriniz.");
                    }
                    else
                    {
                        ChangeInformationLabelAndButtons("Rapor hazırlanıyor.\nLütfen bekleyiniz...", false);
                        reportRequestModel.IncludeDates = ReportRequestIncludeDatesOrHasDamageReportCheckBox.Checked;
                        reportRequestModel.GroupNoOrderNoMouseNoWeighBridgeOrderIdentityNo = inputTextMouseNoText?[0];
                        if (reportRequestModel.IncludeDates)
                        {
                            reportRequestModel.StartDate = ReportRequestStartDateDateTimePicker.Value;
                            reportRequestModel.EndDate = ReportRequestEndDateDateTimePicker.Value;
                        }
                        reportRequestModel.IncludeWeighBridge = includeWeighBridgeFilterMouseSpecific;
                        if (reportRequestModel.IncludeWeighBridge)
                        {
                            reportRequestModel.WeighBridgeOrder = int.TryParse(inputTextMouseNoText?[1], out var weighBridgeOrderMouseSpecificInt) ? weighBridgeOrderMouseSpecificInt : null;
                        }
                        _reportDataAnalyzer.AnalyzeMouseSpecificReport(reportRequestModel);
                        EndOfProcessInformation("Rapor hazırlandı.");
                    }
                    break;

                case ReportTypes.MouseTotalFarmerReport:
                    var inputTextMouseNoForTotalFarmer = ReportRequestInputTextBox.Text;
                    var inputTextMouseNoForTotalFarmerText = inputTextMouseNoForTotalFarmer?.Split("-");
                    var includeWeighBridgeFilterMouseTotal = inputTextMouseNoForTotalFarmerText?.Length > 1;
                    if (string.IsNullOrEmpty(inputTextMouseNoForTotalFarmer))
                    {
                        EndOfProcessInformation("Lütfen Maus No giriniz.");
                    }
                    else
                    {
                        ChangeInformationLabelAndButtons("Rapor hazırlanıyor.\nLütfen bekleyiniz...", false);
                        reportRequestModel.IncludeDates = ReportRequestIncludeDatesOrHasDamageReportCheckBox.Checked;
                        reportRequestModel.GroupNoOrderNoMouseNoWeighBridgeOrderIdentityNo = inputTextMouseNoForTotalFarmerText?[0];
                        if (reportRequestModel.IncludeDates)
                        {
                            reportRequestModel.StartDate = ReportRequestStartDateDateTimePicker.Value;
                            reportRequestModel.EndDate = ReportRequestEndDateDateTimePicker.Value;
                        }
                        reportRequestModel.IncludeWeighBridge = includeWeighBridgeFilterMouseTotal;
                        if (reportRequestModel.IncludeWeighBridge)
                        {
                            reportRequestModel.WeighBridgeOrder = int.TryParse(inputTextMouseNoForTotalFarmerText?[1], out var weighBridgeOrderMouseTotalInt) ? weighBridgeOrderMouseTotalInt : null;
                        }
                        _reportDataAnalyzer.AnalyzeMouseTotalFarmerReport(reportRequestModel);
                        EndOfProcessInformation("Rapor hazırlandı.");
                    }
                    break;

                case ReportTypes.FactoryGroupNoReport:
                    var inputTextGroupNo = ReportRequestInputTextBox.Text;
                    if (string.IsNullOrEmpty(inputTextGroupNo))
                    {
                        EndOfProcessInformation("Lütfen Grup No giriniz.");
                    }
                    else
                    {
                        ChangeInformationLabelAndButtons("Rapor hazırlanıyor.\nLütfen bekleyiniz...", false);
                        reportRequestModel.GroupNoOrderNoMouseNoWeighBridgeOrderIdentityNo = inputTextGroupNo;
                        _reportDataAnalyzer.AnalyzeFactoryGroupNoReport(reportRequestModel);
                        EndOfProcessInformation("Rapor hazırlandı.");
                    }
                    break;

                case ReportTypes.FactoryVillageReport:
                    reportRequestModel.IncludeDates = ReportRequestIncludeDatesOrHasDamageReportCheckBox.Checked;
                    if (reportRequestModel.IncludeDates)
                    {
                        reportRequestModel.StartDate = ReportRequestStartDateDateTimePicker.Value;
                        reportRequestModel.EndDate = ReportRequestEndDateDateTimePicker.Value;
                    }
                    ChangeInformationLabelAndButtons("Rapor hazırlanıyor.\nLütfen bekleyiniz...", false);
                    _reportDataAnalyzer.AnalyzeFactoryVillageReport(reportRequestModel);
                    EndOfProcessInformation("Rapor hazırlandı.");
                    break;

                case ReportTypes.DidNotDeliveredFarmersReport:
                    var inputTextWeighBridgeOrder = ReportRequestInputTextBox.Text;
                    reportRequestModel.IncludeWeighBridge = !string.IsNullOrEmpty(inputTextWeighBridgeOrder);
                    reportRequestModel.GroupNoOrderNoMouseNoWeighBridgeOrderIdentityNo = inputTextWeighBridgeOrder;
                    reportRequestModel.IncludeHasDamageReport = ReportRequestIncludeDatesOrHasDamageReportCheckBox.Checked;
                    ChangeInformationLabelAndButtons("Rapor hazırlanıyor.\nLütfen bekleyiniz...", false);
                    _reportDataAnalyzer.AnalyzeDidNotDeliveredFarmersReport(reportRequestModel);
                    EndOfProcessInformation("Rapor hazırlandı.");
                    break;

                case ReportTypes.FilledPunishmentLimitFarmersReport:
                    var inputTextWeighBridgeOrderForFilled = ReportRequestInputTextBox.Text;
                    reportRequestModel.IncludeWeighBridge = !string.IsNullOrEmpty(inputTextWeighBridgeOrderForFilled);
                    reportRequestModel.GroupNoOrderNoMouseNoWeighBridgeOrderIdentityNo = inputTextWeighBridgeOrderForFilled;
                    ChangeInformationLabelAndButtons("Rapor hazırlanıyor.\nLütfen bekleyiniz...", false);
                    _reportDataAnalyzer.AnalyzeFilledPunishmentLimitFarmersReport(reportRequestModel);
                    EndOfProcessInformation("Rapor hazırlandı.");
                    break;

                case ReportTypes.DidNotFilledPunishmentLimitFarmersReport:
                    var inputTextWeighBridgeOrderForNotFilled = ReportRequestInputTextBox.Text;
                    reportRequestModel.IncludeWeighBridge = !string.IsNullOrEmpty(inputTextWeighBridgeOrderForNotFilled);
                    reportRequestModel.GroupNoOrderNoMouseNoWeighBridgeOrderIdentityNo = inputTextWeighBridgeOrderForNotFilled;
                    reportRequestModel.IncludeHasDamageReport = ReportRequestIncludeDatesOrHasDamageReportCheckBox.Checked;
                    ChangeInformationLabelAndButtons("Rapor hazırlanıyor.\nLütfen bekleyiniz...", false);
                    _reportDataAnalyzer.AnalyzeDidNotFilledPunishmentLimitFarmersReport(reportRequestModel);
                    EndOfProcessInformation("Rapor hazırlandı.");
                    break;

                case ReportTypes.FilledCommitmentTonnageFarmersReport:
                    var inputTextWeighBridgeOrderForFilledCommitment = ReportRequestInputTextBox.Text;
                    reportRequestModel.IncludeWeighBridge = !string.IsNullOrEmpty(inputTextWeighBridgeOrderForFilledCommitment);
                    reportRequestModel.GroupNoOrderNoMouseNoWeighBridgeOrderIdentityNo = inputTextWeighBridgeOrderForFilledCommitment;
                    ChangeInformationLabelAndButtons("Rapor hazırlanıyor.\nLütfen bekleyiniz...", false);
                    _reportDataAnalyzer.AnalyzeFilledCommitmentTonnageFarmersReport(reportRequestModel);
                    EndOfProcessInformation("Rapor hazırlandı.");
                    break;

                case ReportTypes.HasDamageReportFarmersReport:
                    var inputTextWeighBridgeOrderForDamageReport = ReportRequestInputTextBox.Text;
                    reportRequestModel.IncludeWeighBridge = !string.IsNullOrEmpty(inputTextWeighBridgeOrderForDamageReport);
                    reportRequestModel.GroupNoOrderNoMouseNoWeighBridgeOrderIdentityNo = inputTextWeighBridgeOrderForDamageReport;
                    ChangeInformationLabelAndButtons("Rapor hazırlanıyor.\nLütfen bekleyiniz...", false);
                    _reportDataAnalyzer.AnalyzeHasDamageReportFarmersReport(reportRequestModel);
                    EndOfProcessInformation("Rapor hazırlandı.");
                    break;

                case ReportTypes.FactoryCompareReport:
                    var inputTextIdentityNo = ReportRequestInputTextBox.Text;
                    reportRequestModel.IncludeIdentityNo = !string.IsNullOrEmpty(inputTextIdentityNo);
                    reportRequestModel.GroupNoOrderNoMouseNoWeighBridgeOrderIdentityNo = inputTextIdentityNo;
                    ChangeInformationLabelAndButtons("Rapor hazırlanıyor.\nLütfen bekleyiniz...", false);
                    _reportDataAnalyzer.AnalyzeFactoryCompareReport(reportRequestModel);
                    EndOfProcessInformation("Rapor hazırlandı.");
                    break;
            }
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
