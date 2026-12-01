using SPReporter.DataModel;
using SPReporter.Helpers;
using System.Data;
using System.Data.SQLite;

namespace SPReporter.DataAccess
{
    public class LoginFormController
    {
        DataAccessHelpers _dataAccessHelper = new DataAccessHelpers();
        SQLiteConnection _sqliteConnection = new SQLiteConnection(@"data source =|DataDirectory|\SPReporterSQlite.db");

        public bool IsAuthorizedUser(LoginUserModel loginUserModel)
        {
            string query = "select * from users where username = $username and password = $password";
            CheckConnectionState();
            using SQLiteCommand cmd = new SQLiteCommand(query, _sqliteConnection);
            cmd.Parameters.AddWithValue("$username", loginUserModel.Username);
            cmd.Parameters.AddWithValue("$password", loginUserModel.Password);
            string updateDate = string.Empty;
            using (var reader = cmd.ExecuteReader())
            {
                return reader.HasRows;
            }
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
