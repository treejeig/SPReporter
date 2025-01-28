using ExcelDataReader;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SPReporter.Helpers
{
    public class DataAccessHelpers
    {
        CultureInfo _commaCulture =  new CultureInfo("en")
        {
            NumberFormat = 
            {
                NumberDecimalSeparator = ","
            }
        };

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
            return reader.IsDBNull(ordinal) ? null : DateTime.Parse(reader.GetString(ordinal));
        }
        public bool? CheckAndGetNullBool(SQLiteDataReader reader, int ordinal)
        {
            return reader.IsDBNull(ordinal) ? null : (reader.GetInt64(ordinal) == 1);
        }
        public int? CheckAndGetNullInt(SQLiteDataReader reader, int ordinal)
        {
            return reader.IsDBNull(ordinal) ? null : (reader.GetInt32(ordinal));
        }

        public string? GetNullableStringValueFromExcel(IExcelDataReader excelReader, int ordinal)
        {
            if (excelReader.GetValue(ordinal) == null)
            {
                return null;
            }
            return Convert.ChangeType(excelReader.GetValue(ordinal), excelReader.GetFieldType(ordinal))?.ToString();
        }

        public int? GetNullableIntValueFromExcel(IExcelDataReader excelReader, int ordinal)
        {
            if (excelReader.GetValue(ordinal) == null)
            {
                return null;
            }
            return int.TryParse(excelReader.GetValue(ordinal).ToString(), out var excelValueInt) ? excelValueInt : null;
        }

        public double? GetNullableDoubleValueFromExcel(IExcelDataReader excelReader, int ordinal)
        {
            return double.TryParse(GetNullableStringValueFromExcel(excelReader, ordinal),  out double doubleValue) ? doubleValue : null;
        }

        public double? GetNullableDoubleWithCommaValueFromExcel(IExcelDataReader excelReader, int ordinal)
        {
            return DoubleTryParseWithComma(GetNullableStringValueFromExcel(excelReader, ordinal));
        }

        public double? DoubleTryParseWithComma(string? value)
        {
            return double.TryParse(value, NumberStyles.AllowDecimalPoint, _commaCulture, out double doubleValue) ? doubleValue : null;
        }
    }
}
