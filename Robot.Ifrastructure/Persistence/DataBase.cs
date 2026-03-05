using System.Data;
using Microsoft.Data.Sqlite;
using Dapper;
using Robot.Domain.Entities;

namespace Robot.Infrastructure.Persistence
{
    public class DataBase
    {
        private readonly string? connectionString;

        public DataBase(string dataPath = "robot_logs.db")
        {
            connectionString = $"Data Source={dataPath}";
            InitDatabase();
        }

        private void InitDatabase()
        {
            using var connection = new SqliteConnection(connectionString);
            var sql = @"
            CREATE TABLE IF NOT EXISTS logs (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                timestamp DATETIME NOT NULL,
                scenarioName TEXT,
                message TEXT,
                status TEXT
            );";
            connection.Execute(sql);
        }

        public void InsertLog(ExecutionLog log)
        {
            using var con = new SqliteConnection(connectionString);

            var sql = "insert into logs (timestamp, scenarioName, message, status) values (@Timestamp, @ScenarioName, @Message, @Status)";
            con.Execute(sql, log);
        }
    }
}