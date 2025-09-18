using eDevletPdfCreator._Classes._Helpers;
using System.Data.SQLite;

namespace eDevletPdfCreator._Classes._Services
{
    internal sealed class LoginService
    {
        internal enum LoginResult
        {
            Success,
            InvalidUserName,
            InvalidPassword
        }

        public LoginResult ValidateCredentials(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return LoginResult.InvalidUserName;

            using (var conn = new SQLiteConnection(DatabaseConnection.ConnectionString))
            using (var cmd = conn.CreateCommand())
            {
                conn.Open();

                // Önce kullanıcı var mı?
                cmd.CommandText = "SELECT Password FROM UserData WHERE UserName = @u LIMIT 1;";
                cmd.Parameters.AddWithValue("@u", username);

                var storedPassword = cmd.ExecuteScalar() as string;

                if (storedPassword == null)
                    return LoginResult.InvalidUserName;

                // Kullanıcı bulundu, şifreyi kontrol et
                return storedPassword == password
                    ? LoginResult.Success
                    : LoginResult.InvalidPassword;
            }
        }
    }
}