using ClosedXML.Excel;
using DocumentFormat.OpenXml.Math;
using System;
using System.Data;
using System.Data.SQLite;
using System.IO;

namespace Typing_Test
{
    public enum enMode { Words10 = 10, Words25 = 25, Words50 = 50, Words100 = 100, Time15 = 15,Time30 = 30,Time60 = 60,Time120 = 120};

    public static class Test
    {
        public static string Language { get; set; }

        public static enMode Mode { get; set; }
        public static double WPM { get; set; }
        public static double RawWPM { get; set; }
        public static double Accuracy { get; set; } 
        public static double DurationSeconds { get; set; } 
        public static int CorrectWords { get; set; } 
        public static int WrongWords { get; set; }
        public static int CorrectStrokes { get; set; }
        public static int WrongStrokes { get; set; }
        public static DateTime TestDate { get; set; }


        static Test()
        {
            Language = "English";

            Mode = enMode.Time15;

            WPM = 0.0;
            RawWPM = 0.0;
            Accuracy = 0.0;
            DurationSeconds = 0.0;
            CorrectWords = 0;
            WrongStrokes = 0;
            CorrectStrokes = 0;
            WrongWords = 0;

            TestDate = DateTime.Now;
        }

        public static bool IsTimeMode()
        {
            return Mode.ToString().Contains("Time");
        }

        public static bool IsWordsMode()
        {
            return !IsTimeMode();
        }

        public static void CreateTableIfNotExists()
        {
            using (var conn = new SQLiteConnection(Global.ConnectionString))
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS TypingTests (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Language TEXT,
                Mode TEXT,
                WPM REAL,
                RawWPM REAL,
                Accuracy REAL,
                DurationSeconds REAL,
                CorrectWords INTEGER,
                WrongWords INTEGER,
                CorrectStrokes INTEGER,
                WrongStrokes INTEGER,
                TestDate DATETIME
            );";
                cmd.ExecuteNonQuery();
            }
        }

        public static void AddResult()
        {
            using (var conn = new SQLiteConnection(Global.ConnectionString))
            {
                conn.Open();

                var insertCmd = conn.CreateCommand();
                insertCmd.CommandText = @"
            INSERT INTO TypingTests
            (Language,Mode,WPM,RawWPM, Accuracy, DurationSeconds, CorrectWords, WrongWords, CorrectStrokes, WrongStrokes, TestDate)
            VALUES
            (@Language,@Mode, @WPM,@RawWPM, @Accuracy, @DurationSeconds, @CorrectWords, @WrongWords, @CorrectStrokes, @WrongStrokes, @TestDate);";

                insertCmd.Parameters.AddWithValue("@Language", Language);
                insertCmd.Parameters.AddWithValue("@Mode",Mode.ToString());
                insertCmd.Parameters.AddWithValue("@WPM", WPM);
                insertCmd.Parameters.AddWithValue("@RawWPM", RawWPM);
                insertCmd.Parameters.AddWithValue("@Accuracy", Accuracy);
                insertCmd.Parameters.AddWithValue("@DurationSeconds", DurationSeconds);
                insertCmd.Parameters.AddWithValue("@CorrectWords", CorrectWords);
                insertCmd.Parameters.AddWithValue("@WrongWords", WrongWords);
                insertCmd.Parameters.AddWithValue("@CorrectStrokes", CorrectStrokes);
                insertCmd.Parameters.AddWithValue("@WrongStrokes", WrongStrokes);
                insertCmd.Parameters.AddWithValue("@TestDate", TestDate);

                insertCmd.ExecuteNonQuery();

                conn.Close();

                // Keep only the newest 1000 entries
            //    var deleteCmd = conn.CreateCommand();
            //    deleteCmd.CommandText = @"
            //DELETE FROM TypingTests
            //WHERE Id NOT IN (
            //    SELECT Id FROM TypingTests
            //    ORDER BY Id DESC
            //    LIMIT 1000
            //);";
            //    deleteCmd.ExecuteNonQuery();
            }
        }

        public static double GetMaxWPM(string LanguageName,enMode Mode)
        {
            using (var conn = new SQLiteConnection(Global.ConnectionString))
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT IFNULL(MAX(WPM), 0) FROM TypingTests " +
                    "Where Language = @LanguageName AND Mode = @Mode;";
                cmd.Parameters.AddWithValue("@LanguageName", LanguageName);
                cmd.Parameters.AddWithValue("@Mode", Mode.ToString());
                return Convert.ToDouble(cmd.ExecuteScalar());
            }
        }

        public static (double,double) GetMaxWPMAndHisAccuracy(string LanguageName, enMode Mode)
        {
            double WPM = 0, Accuracy = 0;

            string command = @"SELECT IFNULL(WPM,0),IFNULL(Accuracy,0) FROM TypingTests WHERE
                    Language = @LanguageName AND Mode = @Mode 
                    ORDER BY WPM DESC
                    LIMIT 1";

            var conn = new SQLiteConnection(Global.ConnectionString);
            var cmd = new SQLiteCommand(command,conn);

            cmd.Parameters.AddWithValue("@LanguageName", LanguageName);
            cmd.Parameters.AddWithValue("@Mode", Mode.ToString());

            conn.Open();
            using (var reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    WPM = (double)reader[0];
                    Accuracy = (double)reader[1];
                }

                reader.Close();
                conn.Close();

                return (WPM, Accuracy);
            }
        }

        /// <summary>
        /// Limit = Number of last tests to include,<br/>
        /// -1 for overall.
        /// </summary>
        public static double GetAverageWPM(string LanguageName,int Limit = -1)
        {
            double AvgWPM = 0.0;

            string command = 
                @"SELECT AVG(IFNULL(WPM,0)) 
                FROM(
                        SELECT WPM FROM TypingTests WHERE
                        Language = @LanguageName
                        ORDER BY Id DESC
                        LIMIT @Limit
                    )";

            var conn = new SQLiteConnection(Global.ConnectionString);
            var cmd = new SQLiteCommand(command, conn);

            cmd.Parameters.AddWithValue("@LanguageName", LanguageName);
            cmd.Parameters.AddWithValue("@Limit", Limit);

            conn.Open();

            AvgWPM = (double)cmd.ExecuteScalar();

            conn.Close();

            return AvgWPM;
        }

        /// <summary>
        /// Limit = Number of last tests to include,<br/>
        /// -1 for overall.
        /// </summary>
        public static double GetAverageAccuracy(string LanguageName, int Limit = -1)
        {
            double AvgAccuracy = 0.0;

            string command =
                @"SELECT AVG(IFNULL(Accuracy,0)) 
                FROM(
                        SELECT Accuracy FROM TypingTests WHERE
                        Language = @LanguageName
                        ORDER BY Id DESC
                        LIMIT @Limit
                    )";

            var conn = new SQLiteConnection(Global.ConnectionString);
            var cmd = new SQLiteCommand(command, conn);

            cmd.Parameters.AddWithValue("@LanguageName", LanguageName);
            cmd.Parameters.AddWithValue("@Limit", Limit);

            conn.Open();

            AvgAccuracy = (double)cmd.ExecuteScalar();

            conn.Close();

            return AvgAccuracy;
        }

        public static int TestsCount(string LanguageName)
        {
            int Count = 0;

            string command =
                @"SELECT COUNT(Id) from TypingTests WHERE
                    Language = @LanguageName";

            var conn = new SQLiteConnection(Global.ConnectionString);
            var cmd = new SQLiteCommand(command, conn);

            cmd.Parameters.AddWithValue("@LanguageName", LanguageName);

            conn.Open();

            Count = int.Parse(cmd.ExecuteScalar().ToString());

            conn.Close();

            return Count;
        }

        public static DataTable GetTypingTests()
        {
            DataTable dt = new DataTable();
            using (var conn = new SQLiteConnection(Global.ConnectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand("SELECT * FROM TypingTests ORDER BY Id ASC", conn))
                using (var adapter = new SQLiteDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }

            return dt;
        }

        public static DataTable GetTypingTestsForShowing()
        {
            DataTable dt = new DataTable();
            using (var conn = new SQLiteConnection(Global.ConnectionString))
            {
                conn.Open();
                string Query = @"SELECT WPM,RawWPM as Raw,Accuracy || '%' AS Accuracy,Mode,Language,
                            DurationSeconds || 's' AS Seconds,CorrectWords || '/' || WrongWords AS Words,
                            CorrectStrokes || '/'  || WrongStrokes as Strokes,
                            TestDate AS Date FROM TypingTests ORDER BY TestDate DESC";
                using (var cmd = new SQLiteCommand(Query, conn))
                using (var adapter = new SQLiteDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }

            return dt;
        }

        public static void ExportTypingTestsToExcel(string FilePath)
        {
            DataTable dt = GetTypingTests();

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("TypingTests");

                // Add column headers
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    worksheet.Cell(1, i + 1).Value = dt.Columns[i].ColumnName;
                    worksheet.Cell(1, i + 1).Style.Font.Bold = true;
                }

                // Add rows
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    for (int j = 0; j < dt.Columns.Count; j++)
                    {
                        worksheet.Cell(i + 2, j + 1).Value = dt.Rows[i][j]?.ToString() ?? string.Empty;
                    }
                }

                // Auto-fit columns
                worksheet.Columns().AdjustToContents();

                workbook.SaveAs(FilePath);
            }
        }

        public static void ClearTypingTestsResultsTable()
        {
            DropTypingTestsResultsTable();
            CreateTableIfNotExists();
        }

        private static void DropTypingTestsResultsTable()
        {
            if (!File.Exists(Global.LocalAppDataDbPath))
                return;

            using (var conn = new SQLiteConnection(Global.ConnectionString))
            {
                conn.Open();

                using (var cmd = new SQLiteCommand("DROP TABLE IF EXISTS TypingTests;", conn))
                {
                    int rowsAffected = cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
