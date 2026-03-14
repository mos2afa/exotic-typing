using ClosedXML.Excel;
using DocumentFormat.OpenXml.Math;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace Typing_Test
{
    public static class TestRepository
    {
        public static void AddTest(TestInfo Test)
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

                insertCmd.Parameters.AddWithValue("@Language", Test.Language);
                insertCmd.Parameters.AddWithValue("@Mode", Test.Mode.ToString());
                insertCmd.Parameters.AddWithValue("@WPM", Test.WPM);
                insertCmd.Parameters.AddWithValue("@RawWPM", Test.RawWPM);
                insertCmd.Parameters.AddWithValue("@Accuracy", Test.Accuracy);
                insertCmd.Parameters.AddWithValue("@DurationSeconds", Test.DurationSeconds);
                insertCmd.Parameters.AddWithValue("@CorrectWords", Test.CorrectWords);
                insertCmd.Parameters.AddWithValue("@WrongWords", Test.WrongWords);
                insertCmd.Parameters.AddWithValue("@CorrectStrokes", Test.CorrectStrokes);
                insertCmd.Parameters.AddWithValue("@WrongStrokes", Test.WrongStrokes);
                insertCmd.Parameters.AddWithValue("@TestDate", Test.TestDate);

                insertCmd.ExecuteNonQuery();

                conn.Close();
            }
        }

        public static double GetMaxWPM(string LanguageName, enMode Mode)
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

        public static (double, double) GetMaxWPMAndHisAccuracy(string LanguageName, enMode Mode)
        {
            double WPM = 0, Accuracy = 0;

            string command = @"SELECT IFNULL(WPM,0),IFNULL(Accuracy,0) FROM TypingTests WHERE
                    Language = @LanguageName AND Mode = @Mode 
                    ORDER BY WPM DESC
                    LIMIT 1";

            var conn = new SQLiteConnection(Global.ConnectionString);
            var cmd = new SQLiteCommand(command, conn);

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
        /// Language: null for all.<br/>
        /// Column: WPM or Accuracy or RawWPM.<br/>
        /// Limit: number of last tests (-1 for all).
        /// </summary>
        /// <exception cref="ArgumentException"></exception>
        public static double GetAverage(string Language, string Column, int limit = -1)
        {
            if (Column != "WPM" && Column != "Accuracy" && Column != "RawWPM")
                throw new ArgumentException("Invalid column name");

            string command = $@"
                SELECT IFNULL(AVG({Column}), 0)
                FROM (
                    SELECT {Column}
                    FROM TypingTests
                    WHERE Language = @Language
                    ORDER BY Id DESC
                    LIMIT @Limit
                )";

            using (var conn = new SQLiteConnection(Global.ConnectionString))
            using (var cmd = new SQLiteCommand(command, conn))
            {
                cmd.Parameters.AddWithValue("@Language", Language);
                cmd.Parameters.AddWithValue("@Limit", limit);

                conn.Open();
                return Convert.ToDouble(cmd.ExecuteScalar() ?? 0);
            }
        }

        /// <summary>
        /// null for all languages / modes.
        /// </summary>
        public static int TestsCompletedCount(string Language, enMode? Mode)
        {
            string query =
                @"SELECT COUNT(Id) FROM TypingTests WHERE 1=1";

            using (var conn = new SQLiteConnection(Global.ConnectionString))
            using (var cmd = new SQLiteCommand())
            {
                cmd.Connection = conn;

                if (!string.IsNullOrEmpty(Language))
                {
                    query += " AND Language = @Language";
                    cmd.Parameters.AddWithValue("@Language", Language);
                }

                if (Mode.HasValue)
                {
                    query += " AND Mode = @Mode";
                    cmd.Parameters.AddWithValue("@Mode", Mode.ToString());
                }

                cmd.CommandText = query;

                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar() ?? 0);
            }
        }


        public static void IncrementTestsStarted()
        {
            string command =
                @"UPDATE statistics
                SET value = value + 1
                WHERE key = 'tests_started'; ";

            using (var conn = new SQLiteConnection(Global.ConnectionString))
            {
                using (var cmd = new SQLiteCommand(command, conn))
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
            }
        }

        public static int TestsStartedCount()
        {
            int Count = 0;

            string command =
                @"SELECT value FROM statistics 
                WHERE key = 'tests_started'";

            var conn = new SQLiteConnection(Global.ConnectionString);
            var cmd = new SQLiteCommand(command, conn);

            conn.Open();

            Count = int.Parse(cmd.ExecuteScalar().ToString());

            conn.Close();

            return Count;
        }

        public static TimeSpan TotalTimeTyping()
        {
            string command = @"select * from total_time_typing";

            var conn = new SQLiteConnection(Global.ConnectionString);

            try
            {
                using (var cmd = new SQLiteCommand(command, conn))
                {
                    conn.Open();

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int H = Convert.ToInt32(reader[0]);
                            int M = Convert.ToInt32(reader[1]);
                            int S = Convert.ToInt32(reader[2]);

                            return new TimeSpan(H, M, S);
                        }
                    }
                    conn.Close();
                }

                return new TimeSpan(0, 0, 0);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
                return new TimeSpan(0,0,0);
            }
            finally
            {
                conn.Close();
            }
        }

        /// <summary>
        /// returns distinct days that played in.
        /// </summary>
        /// <returns></returns>
        private static HashSet<DateTime> _DaysPlayedIn()
        {
            HashSet<DateTime> hashSetDays = new HashSet<DateTime>();

            string command = @"select TestDate from TypingTests";

            var conn = new SQLiteConnection(Global.ConnectionString);
            try
            {
                using (var cmd = new SQLiteCommand(command, conn))
                {
                    conn.Open();

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DateTime fullDate = (DateTime)reader[0];

                            DateTime day = new DateTime(fullDate.Year, fullDate.Month, fullDate.Day);

                            hashSetDays.Add(day);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
            finally { conn.Close(); }

            return hashSetDays;
        }

        public static int CurrentStreak()
        {
            HashSet<DateTime> distinctDays = _DaysPlayedIn();

            int counter = 0;

            if (distinctDays.Contains(DateTime.Today))
                counter++;

            DateTime Yesterday = DateTime.Today.AddDays(-1);// Starting from yesterday.

            for( int i = 0 ;i < distinctDays.Count;i++ )
            {
                if (distinctDays.Contains(Yesterday))
                    counter++;
                else
                    return counter;

                Yesterday = Yesterday.AddDays(-1);
            }

            return counter;
        }

        public static bool ClaimedTodayStreak()
        {
            return _DaysPlayedIn().Contains(DateTime.Today);
        }

        /// <returns>
        /// Zero if null, otherwise the value.
        /// </returns>
        public static int ExecuteScalarInt(string query)
        {
            using (SQLiteConnection con = new SQLiteConnection(Global.ConnectionString))
            using (SQLiteCommand cmd = new SQLiteCommand(query, con))
            {
                con.Open();

                object result = cmd.ExecuteScalar();

                if (result == DBNull.Value)
                    return 0;
                else
                    return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public static int TotalCharactersTyped()
        {
            string Query = "SELECT SUM(CorrectStrokes+WrongStrokes) FROM TypingTests;";
            return ExecuteScalarInt(Query);
        }
        public static int CorrectCharactersTyped()
        {
            string Query = "SELECT SUM(CorrectStrokes) FROM TypingTests;";
            return ExecuteScalarInt(Query);
        }
        public static int WrongCharactersTyped()
        {
            string Query = "SELECT SUM(WrongStrokes) FROM TypingTests;";
            return ExecuteScalarInt(Query);
        }


        public static int TotalWordsTyped()
        {
            string Query = "SELECT SUM(CorrectWords+WrongWords) FROM TypingTests;";
            return ExecuteScalarInt(Query);
        }
        public static int CorrectWordsTyped()
        {
            string Query = "SELECT SUM(CorrectWords) FROM TypingTests;";
            return ExecuteScalarInt(Query);
        }
        public static int WrongWordsTyped()
        {
            string Query = "SELECT SUM(WrongWords) FROM TypingTests;";
            return ExecuteScalarInt(Query);
        }


        public static List<TestInfo> GetTests(string Language, bool DESC, int Limit = -1)
        {
            List<TestInfo> Tests = new List<TestInfo>();

            string query =
                @"select * from TypingTests 
                    WHERE 1=1 ";

            using (var conn = new SQLiteConnection(Global.ConnectionString))
            using (var cmd = new SQLiteCommand())
            {
                cmd.Connection = conn;

                if (!string.IsNullOrEmpty(Language))
                {
                    query += " AND Language = @Language";
                    cmd.Parameters.AddWithValue("@Language", Language);
                }

                query += $"ORDER BY Id {(DESC ? "DESC" : "ASC")} ";

                if (Limit != -1)
                {
                    query += $" Limit @Limit";
                    cmd.Parameters.AddWithValue("@Limit", Limit);
                }


                cmd.CommandText = query;

                conn.Open();

                SQLiteDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    TestInfo test = new TestInfo
                    {
                        Language = reader["Language"].ToString(),
                        Mode = AppSettingsHelper.Mode(reader["Mode"].ToString()),
                        WPM = Convert.ToDouble(reader["WPM"]),
                        RawWPM = Convert.ToDouble(reader["RawWPM"]),
                        Accuracy = Convert.ToDouble(reader["Accuracy"]),
                        DurationSeconds = Convert.ToDouble(reader["DurationSeconds"]),
                        CorrectWords = Convert.ToInt32(reader["CorrectWords"]),
                        WrongWords = Convert.ToInt32(reader["WrongWords"]),
                        CorrectStrokes = Convert.ToInt32(reader["CorrectStrokes"]),
                        WrongStrokes = Convert.ToInt32(reader["WrongStrokes"]),
                        TestDate = Convert.ToDateTime(reader["TestDate"])
                    };
                    Tests.Add(test);
                }

                return Tests;
            }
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

        public static List<double> ListWPM(int Limit = -1)
        {
            List<double> listWPM = new List<double>();

            string command = @"select WPM from TypingTests LIMIT @Limit";

            var conn = new SQLiteConnection(Global.ConnectionString);
            try
            {
                using (var cmd = new SQLiteCommand(command, conn))
                {
                    cmd.Parameters.AddWithValue("@Limit", Limit);
                    conn.Open();

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listWPM.Add(Convert.ToDouble(reader[0]));
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }

            return listWPM;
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
