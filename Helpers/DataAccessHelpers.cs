using ExcelDataReader;
using System.Data.SQLite;
using System.Globalization;

namespace SPReporter.Helpers
{
    public class DataAccessHelpers
    {
        // Program Türkiye'de kullanıldığı için sayı ve tarih metinleri her zaman Türkçe kurallarla okunur
        // (ondalık ayırıcı virgül, tarih gg.aa.yyyy). Böylece sonuç bilgisayarın bölge ayarına bağlı değildir.
        private static readonly CultureInfo _turkishCulture = new CultureInfo("tr-TR");

        public string GetStringFromReader(SQLiteDataReader reader, string ordinalName)
        {
            var ordinal = reader.GetOrdinal(ordinalName);
            return reader.GetString(ordinal);
        }
        public long GetLongFromReader(SQLiteDataReader reader, string ordinalName)
        {
            var ordinal = reader.GetOrdinal(ordinalName);
            return reader.GetInt64(ordinal);
        }
        public double GetDoubleFromReader(SQLiteDataReader reader, string ordinalName)
        {
            var ordinal = reader.GetOrdinal(ordinalName);
            return reader.GetDouble(ordinal);
        }
        public bool GetBoolFromReader(SQLiteDataReader reader, string ordinalName)
        {
            var ordinal = reader.GetOrdinal(ordinalName);
            return reader.GetBoolean(ordinal);
        }
        public string? GetNullableStringFromReader(SQLiteDataReader reader, string ordinalName)
        {
            var ordinal = reader.GetOrdinal(ordinalName);
            return CheckAndGetNullString(reader, ordinal);
        }
        public long? GetNullableLongFromReader(SQLiteDataReader reader, string ordinalName)
        {
            var ordinal = reader.GetOrdinal(ordinalName);
            return CheckAndGetNullLong(reader, ordinal);
        }
        public double? GetNullableDoubleFromReader(SQLiteDataReader reader, string ordinalName)
        {
            var ordinal = reader.GetOrdinal(ordinalName);
            return CheckAndGetNullDouble(reader, ordinal);
        }
        public DateTime? GetNullableDateTimeFromReader(SQLiteDataReader reader, string ordinalName)
        {
            var ordinal = reader.GetOrdinal(ordinalName);
            return CheckAndGetNullDateTime(reader, ordinal);
        }
        public bool? GetNullableBoolFromReader(SQLiteDataReader reader, string ordinalName)
        {
            var ordinal = reader.GetOrdinal(ordinalName);
            return CheckAndGetNullBool(reader, ordinal);
        }
        public int?  GetNullableIntFromReader(SQLiteDataReader reader, string ordinalName)
        {
            var ordinal = reader.GetOrdinal(ordinalName);
            return CheckAndGetNullInt(reader, ordinal);
        }
        public string? CheckAndGetNullString(SQLiteDataReader reader, int ordinal)
        {
            return reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);
        }
        public long? CheckAndGetNullLong(SQLiteDataReader reader, int ordinal)
        {
            return reader.IsDBNull(ordinal) ? null : reader.GetInt64(ordinal);
        }
        public double? CheckAndGetNullDouble(SQLiteDataReader reader, int ordinal)
        {
            return reader.IsDBNull(ordinal) ? null : reader.GetDouble(ordinal);
        }
        public DateTime? CheckAndGetNullDateTime(SQLiteDataReader reader, int ordinal)
        {
            if (reader.IsDBNull(ordinal))
            {
                return null;
            }
            // Veritabanındaki tarihler çoğunlukla "yyyy-MM-dd HH:mm:ss" biçiminde; eski kayıtlarda "gg/aa/yyyy" de var.
            var text = reader.GetString(ordinal);
            if (DateTime.TryParse(text, _turkishCulture, DateTimeStyles.None, out var date) ||
                DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            {
                return date;
            }
            return null;
        }
        public bool? CheckAndGetNullBool(SQLiteDataReader reader, int ordinal)
        {
            return reader.IsDBNull(ordinal) ? null : (reader.GetInt64(ordinal) == 1);
        }
        public int? CheckAndGetNullInt(SQLiteDataReader reader, int ordinal)
        {
            return reader.IsDBNull(ordinal) ? null : (reader.GetInt32(ordinal));
        }

        // Excel hücresi sayı/tarih olarak tutuluyorsa değer doğrudan kullanılır; metin olarak tutuluyorsa Türkçe kurallarla okunur.

        public string? GetNullableStringValueFromExcel(IExcelDataReader excelReader, int ordinal)
        {
            return excelReader.GetValue(ordinal) switch
            {
                null => null,
                string text => text,
                DateTime date => date.ToString(_turkishCulture),
                IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
                var other => other.ToString(),
            };
        }

        public int? GetNullableIntValueFromExcel(IExcelDataReader excelReader, int ordinal)
        {
            return excelReader.GetValue(ordinal) switch
            {
                null => null,
                double number when number == Math.Floor(number) && number >= int.MinValue && number <= int.MaxValue => (int)number,
                int number => number,
                long number when number >= int.MinValue && number <= int.MaxValue => (int)number,
                string text => int.TryParse(text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed) ? parsed : null,
                _ => null,
            };
        }

        public double? GetNullableDoubleValueFromExcel(IExcelDataReader excelReader, int ordinal)
        {
            return excelReader.GetValue(ordinal) switch
            {
                null => null,
                string text => double.TryParse(text, NumberStyles.Float | NumberStyles.AllowThousands, _turkishCulture, out var parsed) ? parsed : null,
                IConvertible number and not DateTime and not bool => Convert.ToDouble(number, CultureInfo.InvariantCulture),
                _ => null,
            };
        }

        /// <summary>
        /// Fire ve digestion oranları gibi virgüllü yazılan alanlar için: metin hücrede binlik ayırıcı kabul edilmez.
        /// </summary>
        public double? GetNullableDoubleWithCommaValueFromExcel(IExcelDataReader excelReader, int ordinal)
        {
            return excelReader.GetValue(ordinal) switch
            {
                null => null,
                string text => DoubleTryParseWithComma(text),
                IConvertible number and not DateTime and not bool => Convert.ToDouble(number, CultureInfo.InvariantCulture),
                _ => null,
            };
        }

        public DateTime? GetNullableDateTimeValueFromExcel(IExcelDataReader excelReader, int ordinal)
        {
            DateTime? date = excelReader.GetValue(ordinal) switch
            {
                null => null,
                DateTime value => value,
                double oaDate => DateTime.FromOADate(oaDate),
                string text => DateTime.TryParse(text, _turkishCulture, DateTimeStyles.None, out var parsed) ? parsed : null,
                _ => null,
            };
            // Saniyenin altını at: veritabanında önceden olduğu gibi saniye hassasiyetinde tutulur.
            return date == null ? null : new DateTime(date.Value.Ticks - date.Value.Ticks % TimeSpan.TicksPerSecond, date.Value.Kind);
        }

        /// <summary>
        /// Ondalık ayırıcı olarak virgül bekler (örn. "16,5"). Binlik ayırıcı kabul edilmez; "3.577" geçersiz sayılır.
        /// </summary>
        public double? DoubleTryParseWithComma(string? value)
        {
            return double.TryParse(value?.Trim(), NumberStyles.AllowDecimalPoint, _turkishCulture, out double doubleValue) ? doubleValue : null;
        }

        /// <summary>
        /// Ekranda gösterilecek sayıyı Türkçe biçimde (virgüllü) yazar; DoubleTryParseWithComma ile geri okunabilir.
        /// </summary>
        public string FormatWithComma(double? value)
        {
            return value?.ToString(_turkishCulture) ?? string.Empty;
        }
    }
}
