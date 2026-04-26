using Npgsql;

namespace _1С_Спутник
{
    internal static class Database
    {
        private const string ConnectionString =
            "Host=localhost;Port=5432;Username=postgres;Password=1234;Database=1CDB";

        public static NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(ConnectionString);
        }

        public static bool TestConnection(out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    return true;
                }
            }
            catch (NpgsqlException ex)
            {
                errorMessage = $"Ошибка подключения к PostgreSQL: {ex.Message}";
                return false;
            }
            catch (System.Exception ex)
            {
                errorMessage = $"Общая ошибка подключения: {ex.Message}";
                return false;
            }
        }
    }
}