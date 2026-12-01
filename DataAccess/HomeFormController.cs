using SPReporter.Helpers;
using System.Data;
using System.Data.SQLite;
using static SPReporter.Helpers.StaticValuesAndHelpers;

namespace SPReporter.DataAccess
{
    public class HomeFormController
    {
        DataAccessHelpers _dataAccessHelper = new DataAccessHelpers();
        SQLiteConnection _sqliteConnection = new SQLiteConnection(@"data source =|DataDirectory|\SPReporterSQlite.db");

        public string GetFileLastUpdateDate(string fileName)
        {
            string query = "select last_update from file_version where file_name = $fileName";
            CheckConnectionState();
            using SQLiteCommand cmd = new SQLiteCommand(query, _sqliteConnection);
            cmd.Parameters.AddWithValue("$fileName", fileName);
            string updateDate = string.Empty;
            using (var reader = cmd.ExecuteReader())
            {
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        updateDate = reader.GetString(0);
                    }
                }
            }
            return updateDate;
        }

        public bool UpdateFileLastUpdateDate(string fileName)
        {
            string query = "update file_version set last_update = $lastUpdate where file_name = $fileName";
            CheckConnectionState();
            using SQLiteCommand cmd = new SQLiteCommand(query, _sqliteConnection);
            cmd.Parameters.AddWithValue("$fileName", fileName);
            cmd.Parameters.AddWithValue("$lastUpdate", DateTime.Now.ToString(_customDateTimeFormatOnScreen));
            int result = cmd.ExecuteNonQuery();
            if (result == 0)
            {
                return false;
            }
            return true;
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
