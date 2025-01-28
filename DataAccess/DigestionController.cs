using SPReporter.DataModel;
using SPReporter.Helpers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SPReporter.Helpers.StaticValuesAndHelpers;

namespace SPReporter.DataAccess
{
    public class DigestionController
    {
        DataAccessHelpers _dataAccessHelper = new DataAccessHelpers();
        SQLiteConnection _sqliteConnection = new SQLiteConnection(@"data source =|DataDirectory|\SPReporterSQlite.db");

        public DigestionPriceModel GetDigestionPrice()
        {
            DigestionPriceModel digestionPrice = new DigestionPriceModel();
            string query = "select guid, digestion_rate, digestion_price, last_update from digestion";
            CheckConnectionState();
            SQLiteCommand cmd = new SQLiteCommand(query, _sqliteConnection);
            using (var reader = cmd.ExecuteReader())
            {
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        digestionPrice = ReadDigestionFromReader(reader);
                    }
                }
            }
            return digestionPrice;
        }

        public bool UpdateDigestionPrice(DigestionPriceModel digestionPrice)
        {
            string query = "update digestion set digestion_rate = $digestionRate, digestion_price = $digestionPrice, last_update = $lastUpdate where guid = $guid";
            CheckConnectionState();
            SQLiteCommand cmd = new SQLiteCommand(query, _sqliteConnection);
            cmd.Parameters.AddWithValue("$guid", digestionPrice.Guid);
            cmd.Parameters.AddWithValue("$digestionRate", digestionPrice.DigestionRate);
            cmd.Parameters.AddWithValue("$digestionPrice", digestionPrice.DigestionPrice);
            cmd.Parameters.AddWithValue("$lastUpdate", DateTime.Now.ToString(_customDateTimeFormatOnScreen));
            int result = cmd.ExecuteNonQuery();
            if (result == 0)
            {
                return false;
            }
            return true;
        }

        private DigestionPriceModel ReadDigestionFromReader(SQLiteDataReader reader)
        {
            return new DigestionPriceModel
            {
                Guid = _dataAccessHelper.GetNullableStringFromReader(reader, "guid"),
                DigestionRate = _dataAccessHelper.GetNullableDoubleFromReader(reader, "digestion_rate"),
                DigestionPrice = _dataAccessHelper.GetNullableDoubleFromReader(reader, "digestion_price"),
                LastUpdate = _dataAccessHelper.GetNullableDateTimeFromReader(reader, "last_update")
            };
        }

        private void CheckConnectionState()
        {
            if (_sqliteConnection.State != ConnectionState.Open)
            {
                _sqliteConnection.Open();
            }
        }
    }
}
