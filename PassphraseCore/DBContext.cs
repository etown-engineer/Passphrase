using Microsoft.Data.Sqlite;

namespace PassphraseCore
{
    internal class DBContext
    {
        static readonly string ConnectionString =
            $"Data Source={Path.Combine(AppContext.BaseDirectory, "wordlist.db")}";

        internal static int GetWordCount()
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = @"SELECT Count(*) FROM words";
            return Convert.ToInt32(command.ExecuteScalar());
        }

        internal static List<string> GetWords(List<int> wordIDList)
        {
            var wordList = new List<string>();

            if (wordIDList == null || wordIDList.Count == 0)
                return wordList;

            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();

            var parameters = new List<string>();

            for (int i = 0; i < wordIDList.Count; i++)
            {
                string paramName = $"$id{i}";
                parameters.Add($"({paramName})");
                command.Parameters.AddWithValue(paramName, wordIDList[i]);
            }

            // Use VALUES and JOIN to preserve duplicate IDs.
            command.CommandText = $@"
                WITH requested(id) AS (VALUES {string.Join(", ", parameters)})
                SELECT words.word
                FROM requested
                JOIN words ON words.id = requested.id;
            ";

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                wordList.Add(reader.GetString(0));
            }

            return wordList;
        }
    }
}
