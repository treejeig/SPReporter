namespace SPReporter
{
    partial class Home
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            UpdateExcelFileButton = new Button();
            UpdateFarmerListButton = new Button();
            InformationLabel = new Label();
            ExcelFileLastUpdateLabel = new Label();
            FarmerListLastUpdateLabel = new Label();
            DigestionRateLabel = new Label();
            DigestionRateTextBox = new TextBox();
            DigestionPriceLabel = new Label();
            DigestionPriceTextBox = new TextBox();
            UpdateDigestionPriceButton = new Button();
            digestionLastUpdateLabel = new Label();
            reportOptionsLabel = new Label();
            ReportOptionsComboBox = new ComboBox();
            ReportRequestInputLabel = new Label();
            GenerateReportButton = new Button();
            ReportRequestInputTextBox = new TextBox();
            ReportRequestStartDateDateTimePicker = new DateTimePicker();
            ReportRequestStartDateLabel = new Label();
            ReportRequestEndDateLabel = new Label();
            ReportRequestEndDateDateTimePicker = new DateTimePicker();
            ReportRequestIncludeDatesOrHasDamageReportCheckBox = new CheckBox();
            ReportRequestPDFRadioButton = new RadioButton();
            ReportRequestExcelRadioButton = new RadioButton();
            ReportRequestReportFormatLabel = new Label();
            SuspendLayout();
            // 
            // UpdateExcelFileButton
            // 
            UpdateExcelFileButton.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            UpdateExcelFileButton.Location = new Point(10, 200);
            UpdateExcelFileButton.Name = "UpdateExcelFileButton";
            UpdateExcelFileButton.Size = new Size(220, 50);
            UpdateExcelFileButton.TabIndex = 1;
            UpdateExcelFileButton.Text = "Excel Dosyasını Güncelle";
            UpdateExcelFileButton.UseVisualStyleBackColor = true;
            UpdateExcelFileButton.Click += UpdateExcelFileButton_Click;
            // 
            // UpdateFarmerListButton
            // 
            UpdateFarmerListButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            UpdateFarmerListButton.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            UpdateFarmerListButton.Location = new Point(250, 200);
            UpdateFarmerListButton.Name = "UpdateFarmerListButton";
            UpdateFarmerListButton.Size = new Size(220, 50);
            UpdateFarmerListButton.TabIndex = 2;
            UpdateFarmerListButton.Text = "Üretici Listesini Güncelle";
            UpdateFarmerListButton.UseVisualStyleBackColor = true;
            UpdateFarmerListButton.Click += UpdateFarmerListButton_Click;
            // 
            // InformationLabel
            // 
            InformationLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            InformationLabel.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold | FontStyle.Italic);
            InformationLabel.Location = new Point(10, 300);
            InformationLabel.Margin = new Padding(3);
            InformationLabel.Name = "InformationLabel";
            InformationLabel.Size = new Size(230, 150);
            InformationLabel.TabIndex = 0;
            InformationLabel.Text = "InformationLabel";
            InformationLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ExcelFileLastUpdateLabel
            // 
            ExcelFileLastUpdateLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            ExcelFileLastUpdateLabel.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            ExcelFileLastUpdateLabel.Location = new Point(10, 270);
            ExcelFileLastUpdateLabel.Name = "ExcelFileLastUpdateLabel";
            ExcelFileLastUpdateLabel.Size = new Size(220, 25);
            ExcelFileLastUpdateLabel.TabIndex = 3;
            ExcelFileLastUpdateLabel.Text = "ExcelFileLastUpdate";
            ExcelFileLastUpdateLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FarmerListLastUpdateLabel
            // 
            FarmerListLastUpdateLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            FarmerListLastUpdateLabel.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            FarmerListLastUpdateLabel.Location = new Point(250, 270);
            FarmerListLastUpdateLabel.Name = "FarmerListLastUpdateLabel";
            FarmerListLastUpdateLabel.Size = new Size(220, 25);
            FarmerListLastUpdateLabel.TabIndex = 4;
            FarmerListLastUpdateLabel.Text = "FarmerListLastUpdate";
            FarmerListLastUpdateLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // DigestionRateLabel
            // 
            DigestionRateLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            DigestionRateLabel.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DigestionRateLabel.Location = new Point(250, 310);
            DigestionRateLabel.Margin = new Padding(3);
            DigestionRateLabel.Name = "DigestionRateLabel";
            DigestionRateLabel.Size = new Size(90, 25);
            DigestionRateLabel.TabIndex = 5;
            DigestionRateLabel.Text = "Digestion Oranı";
            DigestionRateLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // DigestionRateTextBox
            // 
            DigestionRateTextBox.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            DigestionRateTextBox.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DigestionRateTextBox.Location = new Point(360, 310);
            DigestionRateTextBox.Name = "DigestionRateTextBox";
            DigestionRateTextBox.Size = new Size(100, 25);
            DigestionRateTextBox.TabIndex = 6;
            // 
            // DigestionPriceLabel
            // 
            DigestionPriceLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            DigestionPriceLabel.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DigestionPriceLabel.Location = new Point(250, 340);
            DigestionPriceLabel.Margin = new Padding(3);
            DigestionPriceLabel.Name = "DigestionPriceLabel";
            DigestionPriceLabel.Size = new Size(90, 25);
            DigestionPriceLabel.TabIndex = 7;
            DigestionPriceLabel.Text = "Digestion Fiyatı";
            DigestionPriceLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // DigestionPriceTextBox
            // 
            DigestionPriceTextBox.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            DigestionPriceTextBox.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DigestionPriceTextBox.Location = new Point(360, 340);
            DigestionPriceTextBox.Name = "DigestionPriceTextBox";
            DigestionPriceTextBox.Size = new Size(100, 25);
            DigestionPriceTextBox.TabIndex = 8;
            // 
            // UpdateDigestionPriceButton
            // 
            UpdateDigestionPriceButton.Location = new Point(250, 405);
            UpdateDigestionPriceButton.Name = "UpdateDigestionPriceButton";
            UpdateDigestionPriceButton.Size = new Size(210, 40);
            UpdateDigestionPriceButton.TabIndex = 9;
            UpdateDigestionPriceButton.Text = "Digestion Fiyatını Güncelle";
            UpdateDigestionPriceButton.UseVisualStyleBackColor = true;
            UpdateDigestionPriceButton.Click += UpdateDigestionPriceButton_Click;
            // 
            // digestionLastUpdateLabel
            // 
            digestionLastUpdateLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            digestionLastUpdateLabel.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            digestionLastUpdateLabel.Location = new Point(250, 375);
            digestionLastUpdateLabel.Margin = new Padding(3);
            digestionLastUpdateLabel.Name = "digestionLastUpdateLabel";
            digestionLastUpdateLabel.Size = new Size(210, 25);
            digestionLastUpdateLabel.TabIndex = 10;
            digestionLastUpdateLabel.Text = "DigestionLastUpdate";
            digestionLastUpdateLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // reportOptionsLabel
            // 
            reportOptionsLabel.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            reportOptionsLabel.Location = new Point(10, 10);
            reportOptionsLabel.Margin = new Padding(3);
            reportOptionsLabel.Name = "reportOptionsLabel";
            reportOptionsLabel.Size = new Size(120, 25);
            reportOptionsLabel.TabIndex = 11;
            reportOptionsLabel.Text = "Rapor Seçenekleri";
            // 
            // ReportOptionsComboBox
            // 
            ReportOptionsComboBox.FormattingEnabled = true;
            ReportOptionsComboBox.Location = new Point(10, 40);
            ReportOptionsComboBox.Name = "ReportOptionsComboBox";
            ReportOptionsComboBox.Size = new Size(220, 23);
            ReportOptionsComboBox.TabIndex = 14;
            ReportOptionsComboBox.SelectedIndexChanged += ReportOptionsComboBox_SelectedIndexChanged;
            // 
            // ReportRequestInputLabel
            // 
            ReportRequestInputLabel.Location = new Point(250, 10);
            ReportRequestInputLabel.Name = "ReportRequestInputLabel";
            ReportRequestInputLabel.Size = new Size(220, 20);
            ReportRequestInputLabel.TabIndex = 15;
            ReportRequestInputLabel.Text = "Grup - Sıra No Giriniz:";
            // 
            // GenerateReportButton
            // 
            GenerateReportButton.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            GenerateReportButton.Location = new Point(10, 133);
            GenerateReportButton.Name = "GenerateReportButton";
            GenerateReportButton.Size = new Size(220, 50);
            GenerateReportButton.TabIndex = 16;
            GenerateReportButton.Text = "Rapor Hazırla";
            GenerateReportButton.UseVisualStyleBackColor = true;
            GenerateReportButton.Click += GenerateReportButton_Click;
            // 
            // ReportRequestInputTextBox
            // 
            ReportRequestInputTextBox.Location = new Point(250, 40);
            ReportRequestInputTextBox.Name = "ReportRequestInputTextBox";
            ReportRequestInputTextBox.Size = new Size(220, 23);
            ReportRequestInputTextBox.TabIndex = 17;
            ReportRequestInputTextBox.KeyUp += ReportRequestInputTextBox_KeyUp;
            // 
            // ReportRequestStartDateDateTimePicker
            // 
            ReportRequestStartDateDateTimePicker.Location = new Point(250, 100);
            ReportRequestStartDateDateTimePicker.Name = "ReportRequestStartDateDateTimePicker";
            ReportRequestStartDateDateTimePicker.Size = new Size(220, 23);
            ReportRequestStartDateDateTimePicker.TabIndex = 18;
            // 
            // ReportRequestStartDateLabel
            // 
            ReportRequestStartDateLabel.Location = new Point(250, 75);
            ReportRequestStartDateLabel.Name = "ReportRequestStartDateLabel";
            ReportRequestStartDateLabel.Size = new Size(220, 20);
            ReportRequestStartDateLabel.TabIndex = 19;
            ReportRequestStartDateLabel.Text = "Başlangıç Tarihi Seçiniz:";
            // 
            // ReportRequestEndDateLabel
            // 
            ReportRequestEndDateLabel.Location = new Point(250, 135);
            ReportRequestEndDateLabel.Name = "ReportRequestEndDateLabel";
            ReportRequestEndDateLabel.Size = new Size(220, 20);
            ReportRequestEndDateLabel.TabIndex = 20;
            ReportRequestEndDateLabel.Text = "Bitiş Tarihi Seçiniz:";
            // 
            // ReportRequestEndDateDateTimePicker
            // 
            ReportRequestEndDateDateTimePicker.Location = new Point(250, 160);
            ReportRequestEndDateDateTimePicker.Name = "ReportRequestEndDateDateTimePicker";
            ReportRequestEndDateDateTimePicker.Size = new Size(220, 23);
            ReportRequestEndDateDateTimePicker.TabIndex = 21;
            // 
            // ReportRequestIncludeDatesOrHasDamageReportCheckBox
            // 
            ReportRequestIncludeDatesOrHasDamageReportCheckBox.Location = new Point(10, 75);
            ReportRequestIncludeDatesOrHasDamageReportCheckBox.Name = "ReportRequestIncludeDatesOrHasDamageReportCheckBox";
            ReportRequestIncludeDatesOrHasDamageReportCheckBox.Size = new Size(220, 23);
            ReportRequestIncludeDatesOrHasDamageReportCheckBox.TabIndex = 22;
            ReportRequestIncludeDatesOrHasDamageReportCheckBox.Text = "Tarih Filtresini Dahil Et";
            ReportRequestIncludeDatesOrHasDamageReportCheckBox.UseVisualStyleBackColor = true;
            // 
            // ReportRequestPDFRadioButton
            // 
            ReportRequestPDFRadioButton.Location = new Point(115, 100);
            ReportRequestPDFRadioButton.Name = "ReportRequestPDFRadioButton";
            ReportRequestPDFRadioButton.Size = new Size(50, 23);
            ReportRequestPDFRadioButton.TabIndex = 23;
            ReportRequestPDFRadioButton.TabStop = true;
            ReportRequestPDFRadioButton.Text = "PDF";
            ReportRequestPDFRadioButton.UseVisualStyleBackColor = true;
            // 
            // ReportRequestExcelRadioButton
            // 
            ReportRequestExcelRadioButton.Location = new Point(175, 100);
            ReportRequestExcelRadioButton.Name = "ReportRequestExcelRadioButton";
            ReportRequestExcelRadioButton.Size = new Size(55, 23);
            ReportRequestExcelRadioButton.TabIndex = 24;
            ReportRequestExcelRadioButton.TabStop = true;
            ReportRequestExcelRadioButton.Text = "Excel";
            ReportRequestExcelRadioButton.UseVisualStyleBackColor = true;
            // 
            // ReportRequestReportFormatLabel
            // 
            ReportRequestReportFormatLabel.Location = new Point(10, 100);
            ReportRequestReportFormatLabel.Name = "ReportRequestReportFormatLabel";
            ReportRequestReportFormatLabel.Size = new Size(95, 23);
            ReportRequestReportFormatLabel.TabIndex = 25;
            ReportRequestReportFormatLabel.Text = "Rapor Formatı";
            ReportRequestReportFormatLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Home
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 461);
            Controls.Add(ReportRequestReportFormatLabel);
            Controls.Add(ReportRequestExcelRadioButton);
            Controls.Add(ReportRequestPDFRadioButton);
            Controls.Add(ReportRequestIncludeDatesOrHasDamageReportCheckBox);
            Controls.Add(ReportRequestEndDateDateTimePicker);
            Controls.Add(ReportRequestEndDateLabel);
            Controls.Add(ReportRequestStartDateLabel);
            Controls.Add(ReportRequestStartDateDateTimePicker);
            Controls.Add(ReportRequestInputTextBox);
            Controls.Add(GenerateReportButton);
            Controls.Add(ReportRequestInputLabel);
            Controls.Add(ReportOptionsComboBox);
            Controls.Add(reportOptionsLabel);
            Controls.Add(digestionLastUpdateLabel);
            Controls.Add(UpdateDigestionPriceButton);
            Controls.Add(DigestionPriceTextBox);
            Controls.Add(DigestionPriceLabel);
            Controls.Add(DigestionRateTextBox);
            Controls.Add(DigestionRateLabel);
            Controls.Add(FarmerListLastUpdateLabel);
            Controls.Add(ExcelFileLastUpdateLabel);
            Controls.Add(InformationLabel);
            Controls.Add(UpdateFarmerListButton);
            Controls.Add(UpdateExcelFileButton);
            Name = "Home";
            Text = "SPReporter";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button UpdateExcelFileButton;
        private Button UpdateFarmerListButton;
        private Label InformationLabel;
        private Label ExcelFileLastUpdateLabel;
        private Label FarmerListLastUpdateLabel;
        private Label DigestionRateLabel;
        private TextBox DigestionRateTextBox;
        private Label DigestionPriceLabel;
        private TextBox DigestionPriceTextBox;
        private Button UpdateDigestionPriceButton;
        private Label digestionLastUpdateLabel;
        private Label reportOptionsLabel;
        private ComboBox ReportOptionsComboBox;
        private Label ReportRequestInputLabel;
        private Button GenerateReportButton;
        private TextBox ReportRequestInputTextBox;
        private DateTimePicker ReportRequestStartDateDateTimePicker;
        private Label ReportRequestStartDateLabel;
        private Label ReportRequestEndDateLabel;
        private DateTimePicker ReportRequestEndDateDateTimePicker;
        private CheckBox ReportRequestIncludeDatesOrHasDamageReportCheckBox;
        private RadioButton ReportRequestPDFRadioButton;
        private RadioButton ReportRequestExcelRadioButton;
        private Label ReportRequestReportFormatLabel;
    }
}
