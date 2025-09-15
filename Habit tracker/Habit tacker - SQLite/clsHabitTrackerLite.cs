using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Habit_tracker.Habit_tacker___SQLite
{
    public class HabitDTO
    {
        public int? HabitID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Color { get; set; }
        public int? GroupID { get; set; }
        public TimeSpan? ReminderTime { get; set; }
        public bool HasReminder { get; set; }
        public string Ringtone { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }


        public HabitDTO(int habitID, string name, string description, string color, int groupID, TimeSpan? reminderTime, bool hasReminder, string ringtone, DateTime createdAt, bool isActive, DateTime startDate, DateTime endDate)
        {
            HabitID = habitID;
            Name = name;
            Description = description;
            Color = color;
            GroupID = groupID;
            ReminderTime = reminderTime;
            HasReminder = hasReminder;
            Ringtone = ringtone;
            CreatedAt = createdAt;
            IsActive = isActive;
            StartDate = startDate;
            EndDate = endDate;
        }


        public HabitDTO()
        {
            HabitID = null;
            Name = null;
            Description = null;
            Color = null;
            GroupID = null;
            ReminderTime = null;
            HasReminder = false;
            Ringtone = null;
            CreatedAt = DateTime.Now; ;
            IsActive = false;
            StartDate = DateTime.Now;
            EndDate = DateTime.Now; ;


        }
    }
    internal class clsHabitTrackerLite
    {
      

        private static string _dbPath = Path.Combine(FileSystem.AppDataDirectory, "HabitTracker.db");
        public static string connectionString = $"Data Source={_dbPath};";

        private static void InitializeDatabase()
        {
            InitializeDatabaseForHabits();
           // InitializeDatabaseForLookupTables();
        }

        private static void InitializeDatabaseForHabits()
        {
            if (TableExists("Habits")) return;

            using var connection = new SqliteConnection(connectionString);
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Habits (
                    HabitID INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT,
                    Description TEXT,
                    Color TEXT,
                    GroupID INTEGER,
                    ReminderTime TEXT,
                    HasReminder INTEGER,
                    Ringtone TEXT,
                    CreatedAt TEXT,
                    IsActive INTEGER,
                    StartDate TEXT,
                    EndDate TEXT
                )";
            command.ExecuteNonQuery();
        }

        private static void InitializeDatabaseForLookupTables()
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Values (
                    ValueID INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL
                );
                CREATE TABLE IF NOT EXISTS Groups (
                    GroupID INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL
                );
                CREATE TABLE IF NOT EXISTS TimeRanges (
                    TimeRangeID INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL
                );";
            command.ExecuteNonQuery();
        }

        private static bool TableExists(string tableName)
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT name FROM sqlite_master WHERE type='table' AND name=$tableName";
            command.Parameters.AddWithValue("$tableName", tableName);
            using var reader = command.ExecuteReader();
            return reader.Read();
        }

        public static bool AddHabit(HabitDTO habit)
        {
            InitializeDatabase();

            try
            {
                using var connection = new SqliteConnection(connectionString);
                connection.Open();
                using var command = connection.CreateCommand();
                command.CommandText = @"
                    INSERT INTO Habits
                    (Name, Description, Color, GroupID, ReminderTime, HasReminder, Ringtone, CreatedAt, IsActive, StartDate, EndDate)
                    VALUES
                    ($Name, $Description, $Color,  $GroupID, $ReminderTime, $HasReminder, $Ringtone, $CreatedAt, $IsActive, $StartDate, $EndDate)";

                command.Parameters.AddWithValue("$Name", habit.Name);
                command.Parameters.AddWithValue("$Description", habit.Description);
                command.Parameters.AddWithValue("$Color", habit.Color);
                command.Parameters.AddWithValue("$GroupID", habit.GroupID);
                command.Parameters.AddWithValue("$ReminderTime", habit.ReminderTime?.ToString() ?? "");
                command.Parameters.AddWithValue("$HasReminder", habit.HasReminder ? 1 : 0);
                command.Parameters.AddWithValue("$Ringtone", habit.Ringtone);
                command.Parameters.AddWithValue("$CreatedAt", habit.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"));
                command.Parameters.AddWithValue("$IsActive", habit.IsActive ? 1 : 0);
                command.Parameters.AddWithValue("$StartDate", habit.StartDate.ToString("yyyy-MM-dd"));
                command.Parameters.AddWithValue("$EndDate", habit.EndDate.ToString("yyyy-MM-dd"));

                int rowsAffected = command.ExecuteNonQuery();
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        public static async Task<List<HabitDTO>> GetAllHabitsAsync()
        {
            var habits = new List<HabitDTO>();
            InitializeDatabase();

            try
            {
                using var connection = new SqliteConnection(connectionString);
                await connection.OpenAsync();
                string query = "SELECT * FROM Habits ORDER BY CreatedAt DESC";

                using var command = new SqliteCommand(query, connection);
                using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    habits.Add(new HabitDTO
                    {
                        HabitID = reader.GetInt32(reader.GetOrdinal("HabitID")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Description = reader.GetString(reader.GetOrdinal("Description")),
                        Color = reader.GetString(reader.GetOrdinal("Color")),
                        GroupID = reader.GetInt32(reader.GetOrdinal("GroupID")),
                        ReminderTime = TimeSpan.TryParse(reader.GetString(reader.GetOrdinal("ReminderTime")), out var time) ? time : (TimeSpan?)null,
                        HasReminder = reader.GetInt32(reader.GetOrdinal("HasReminder")) == 1,
                        Ringtone = reader.GetString(reader.GetOrdinal("Ringtone")),
                        CreatedAt = DateTime.Parse(reader.GetString(reader.GetOrdinal("CreatedAt"))),
                        IsActive = reader.GetInt32(reader.GetOrdinal("IsActive")) == 1,
                        StartDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("StartDate"))),
                        EndDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("EndDate")))
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return habits;
        }

        public static List<HabitDTO> GetHabitsByGroupID(int groupId)
        {
            var habits = new List<HabitDTO>();

            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM Habits WHERE GroupID = $GroupID";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("$GroupID", groupId);

                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                habits.Add(new HabitDTO
                                {
                                    HabitID = reader.GetInt32(reader.GetOrdinal("HabitID")),
                                    Name = reader.GetString(reader.GetOrdinal("Name")),
                                    Description = reader.GetString(reader.GetOrdinal("Description")),
                                    Color = reader.GetString(reader.GetOrdinal("Color")),
                                    GroupID = reader.GetInt32(reader.GetOrdinal("GroupID")),
                                    ReminderTime = reader.IsDBNull(reader.GetOrdinal("ReminderTime")) ? null : TimeSpan.Parse(reader.GetString(reader.GetOrdinal("ReminderTime"))),
                                    HasReminder = reader.GetInt32(reader.GetOrdinal("HasReminder")) == 1,
                                    Ringtone = reader.GetString(reader.GetOrdinal("Ringtone")),
                                    CreatedAt = DateTime.Parse(reader.GetString(reader.GetOrdinal("CreatedAt"))),
                                    IsActive = reader.GetInt32(reader.GetOrdinal("IsActive")) == 1,
                                    StartDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("StartDate"))),
                                    EndDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("EndDate")))
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error reading habits: " + ex.Message);
            }

            return habits;
        }

        public static async Task SetHabitActiveAsync(int habitId)
        {
            InitializeDatabase();

            try
            {
                using var connection = new SqliteConnection(connectionString);
                await connection.OpenAsync();

                string query = "UPDATE Habits SET IsActive = 1 WHERE HabitID = @habitId";

                using var command = new SqliteCommand(query, connection);
                command.Parameters.AddWithValue("@habitId", habitId);

                await command.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error activating habit: {ex.Message}");
            }
        }

        public static async Task SetHabitInactiveAsync(int habitId)
        {
            InitializeDatabase();

            try
            {
                using var connection = new SqliteConnection(connectionString);
                await connection.OpenAsync();

                string query = "UPDATE Habits SET IsActive = 0 WHERE HabitID = @habitId";

                using var command = new SqliteCommand(query, connection);
                command.Parameters.AddWithValue("@habitId", habitId);

                await command.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deactivating habit: {ex.Message}");
            }
        }

        public static  List<HabitDTO> GetAllHabits()
        {
            var habits = new List<HabitDTO>();
            InitializeDatabase();

            try
            {
                using var connection = new SqliteConnection(connectionString);
                 connection.Open();
                string query = "SELECT * FROM Habits ORDER BY CreatedAt DESC";

                using var command = new SqliteCommand(query, connection);
                using var reader =  command.ExecuteReader();
                while ( reader.Read())
                {
                    habits.Add(new HabitDTO
                    {
                        HabitID = reader.GetInt32(reader.GetOrdinal("HabitID")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Description = reader.GetString(reader.GetOrdinal("Description")),
                        Color = reader.GetString(reader.GetOrdinal("Color")),
                        GroupID = reader.GetInt32(reader.GetOrdinal("GroupID")),
                        ReminderTime = TimeSpan.TryParse(reader.GetString(reader.GetOrdinal("ReminderTime")), out var time) ? time : (TimeSpan?)null,
                        HasReminder = reader.GetInt32(reader.GetOrdinal("HasReminder")) == 1,
                        Ringtone = reader.GetString(reader.GetOrdinal("Ringtone")),
                        CreatedAt = DateTime.Parse(reader.GetString(reader.GetOrdinal("CreatedAt"))),
                        IsActive = reader.GetInt32(reader.GetOrdinal("IsActive")) == 1,
                        StartDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("StartDate"))),
                        EndDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("EndDate")))
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return habits;
        }

        public static bool DeleteHabit(int habitID)
        {
            try
            {
                using var connection = new SqliteConnection(connectionString);
                connection.Open();
                using var command = connection.CreateCommand();
                command.CommandText = "DELETE FROM Habits WHERE HabitID = $HabitID";
                command.Parameters.AddWithValue("$HabitID", habitID);
                int rowsAffected = command.ExecuteNonQuery();
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        public static bool UpdateHabit(HabitDTO habit)
        {
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();

                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = @"
                    UPDATE Habits
                    SET 
                        Name = $Name,
                        Description = $Description,
                        Color = $Color,
                        GroupID = $GroupID,
                        ReminderTime = $ReminderTime,
                        HasReminder = $HasReminder,
                        Ringtone = $Ringtone,
                        StartDate = $StartDate,
                        EndDate = $EndDate,
                        IsActive = $IsActive
                    WHERE HabitID = $HabitID";

                        command.Parameters.AddWithValue("$HabitID", habit.HabitID);
                        command.Parameters.AddWithValue("$Name", habit.Name ?? "");
                        command.Parameters.AddWithValue("$Description", habit.Description ?? "");
                        command.Parameters.AddWithValue("$Color", habit.Color ?? "");
                        command.Parameters.AddWithValue("$GroupID", habit.GroupID ?? 0);
                        command.Parameters.AddWithValue("$ReminderTime", habit.ReminderTime?.ToString() ?? "");
                        command.Parameters.AddWithValue("$HasReminder", habit.HasReminder ? 1 : 0);
                        command.Parameters.AddWithValue("$Ringtone", habit.Ringtone ?? "");
                        command.Parameters.AddWithValue("$StartDate", habit.StartDate.ToString("yyyy-MM-dd"));
                        command.Parameters.AddWithValue("$EndDate", habit.EndDate.ToString("yyyy-MM-dd"));
                        command.Parameters.AddWithValue("$IsActive", habit.IsActive ? 1 : 0);

                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error updating habit: " + ex.Message);
                return false;
            }
        }


        public static HabitDTO GetHabitByHabitID(int habitID)
        {
            InitializeDatabase(); 

            try
            {
                using var connection = new SqliteConnection(connectionString);
                connection.Open();
                string query = "SELECT * FROM Habits WHERE HabitID = $HabitID";

                using var command = new SqliteCommand(query, connection);
                command.Parameters.AddWithValue("$HabitID", habitID);

                using var reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return new HabitDTO
                    {
                        HabitID = reader.GetInt32(reader.GetOrdinal("HabitID")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Description = reader.GetString(reader.GetOrdinal("Description")),
                        Color = reader.GetString(reader.GetOrdinal("Color")),
                        GroupID = reader.GetInt32(reader.GetOrdinal("GroupID")),
                        ReminderTime = TimeSpan.TryParse(reader.GetString(reader.GetOrdinal("ReminderTime")), out var time) ? time : (TimeSpan?)null,
                        HasReminder = reader.GetInt32(reader.GetOrdinal("HasReminder")) == 1,
                        Ringtone = reader.GetString(reader.GetOrdinal("Ringtone")),
                        CreatedAt = DateTime.Parse(reader.GetString(reader.GetOrdinal("CreatedAt"))),
                        IsActive = reader.GetInt32(reader.GetOrdinal("IsActive")) == 1,
                        StartDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("StartDate"))),
                        EndDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("EndDate")))
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetHabitByHabitID: {ex.Message}");
            }

            return new HabitDTO();
        }

        public static List<HabitDTO> GetHabitsFromDate(DateTime fromDate)
        {
            var habits = new List<HabitDTO>();
            InitializeDatabase();

            try
            {
                using var connection = new SqliteConnection(connectionString);
                connection.Open();

                string query = @"SELECT * FROM Habits WHERE StartDate = $FromDate ORDER BY StartDate ASC";
                using var command = new SqliteCommand(query, connection);
                command.Parameters.AddWithValue("$FromDate", fromDate.ToString("yyyy-MM-dd"));

                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    habits.Add(new HabitDTO
                    {
                        HabitID = reader.GetInt32(reader.GetOrdinal("HabitID")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Description = reader.GetString(reader.GetOrdinal("Description")),
                        Color = reader.GetString(reader.GetOrdinal("Color")),
                        GroupID = reader.GetInt32(reader.GetOrdinal("GroupID")),
                        ReminderTime = TimeSpan.TryParse(reader.GetString(reader.GetOrdinal("ReminderTime")), out var time) ? time : (TimeSpan?)null,
                        HasReminder = reader.GetInt32(reader.GetOrdinal("HasReminder")) == 1,
                        Ringtone = reader.GetString(reader.GetOrdinal("Ringtone")),
                        CreatedAt = DateTime.Parse(reader.GetString(reader.GetOrdinal("CreatedAt"))),
                        IsActive = reader.GetInt32(reader.GetOrdinal("IsActive")) == 1,
                        StartDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("StartDate"))),
                        EndDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("EndDate")))
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error reading habits from date: " + ex.Message);
            }

            return habits;
        }

        public static async Task<List<HabitDTO>> GetHabitsFromDateAsync(DateTime fromDate)
        {
            var habits = new List<HabitDTO>();
            InitializeDatabase();

            try
            {
                using var connection = new SqliteConnection(connectionString);
                await connection.OpenAsync();

                string query = @"SELECT * FROM Habits WHERE StartDate = $FromDate ORDER BY StartDate ASC";
                using var command = new SqliteCommand(query, connection);
                command.Parameters.AddWithValue("$FromDate", fromDate.ToString("yyyy-MM-dd"));

                using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    habits.Add(new HabitDTO
                    {
                        HabitID = reader.GetInt32(reader.GetOrdinal("HabitID")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Description = reader.GetString(reader.GetOrdinal("Description")),
                        Color = reader.GetString(reader.GetOrdinal("Color")),
                        GroupID = reader.GetInt32(reader.GetOrdinal("GroupID")),
                        ReminderTime = TimeSpan.TryParse(reader.GetString(reader.GetOrdinal("ReminderTime")), out var time) ? time : (TimeSpan?)null,
                        HasReminder = reader.GetInt32(reader.GetOrdinal("HasReminder")) == 1,
                        Ringtone = reader.GetString(reader.GetOrdinal("Ringtone")),
                        CreatedAt = DateTime.Parse(reader.GetString(reader.GetOrdinal("CreatedAt"))),
                        IsActive = reader.GetInt32(reader.GetOrdinal("IsActive")) == 1,
                        StartDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("StartDate"))),
                        EndDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("EndDate")))
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error reading habits from date: " + ex.Message);
            }

            return habits;
        }


        public static async Task<List<HabitDTO>> GetHabitsFromDateAsync(DateTime fromDate, DateTime toDate)
        {
            var habits = new List<HabitDTO>();
            InitializeDatabase();

            try
            {
                using var connection = new SqliteConnection(connectionString);
                await connection.OpenAsync();

                string query = @"SELECT * FROM Habits 
                 WHERE StartDate >= $FromDate AND EndDate <= $EndDate 
                 ORDER BY StartDate ASC";

                using var command = new SqliteCommand(query, connection);
                command.Parameters.AddWithValue("$FromDate", fromDate.ToString("yyyy-MM-dd"));
                command.Parameters.AddWithValue("$EndDate", toDate.ToString("yyyy-MM-dd"));


                using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    habits.Add(new HabitDTO
                    {
                        HabitID = reader.GetInt32(reader.GetOrdinal("HabitID")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Description = reader.GetString(reader.GetOrdinal("Description")),
                        Color = reader.GetString(reader.GetOrdinal("Color")),
                        GroupID = reader.GetInt32(reader.GetOrdinal("GroupID")),
                        ReminderTime = TimeSpan.TryParse(reader.GetString(reader.GetOrdinal("ReminderTime")), out var time) ? time : (TimeSpan?)null,
                        HasReminder = reader.GetInt32(reader.GetOrdinal("HasReminder")) == 1,
                        Ringtone = reader.GetString(reader.GetOrdinal("Ringtone")),
                        CreatedAt = DateTime.Parse(reader.GetString(reader.GetOrdinal("CreatedAt"))),
                        IsActive = reader.GetInt32(reader.GetOrdinal("IsActive")) == 1,
                        StartDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("StartDate"))),
                        EndDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("EndDate")))
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error reading habits from date: " + ex.Message);
            }

            return habits;
        }

        public static List<HabitDTO> GetAllActiveHabits()
        {
            InitializeDatabase();
            var habits = new List<HabitDTO>();

            try
            {
                using var connection = new SqliteConnection(connectionString);
                connection.Open();
                string query = "SELECT * FROM Habits WHERE IsActive = 1 ORDER BY CreatedAt DESC";

                using var command = new SqliteCommand(query, connection);
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    habits.Add(new HabitDTO
                    {
                        HabitID = reader.GetInt32(reader.GetOrdinal("HabitID")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Description = reader.GetString(reader.GetOrdinal("Description")),
                        Color = reader.GetString(reader.GetOrdinal("Color")),
                        GroupID = reader.GetInt32(reader.GetOrdinal("GroupID")),
                        ReminderTime = TimeSpan.TryParse(reader.GetString(reader.GetOrdinal("ReminderTime")), out var time) ? time : (TimeSpan?)null,
                        HasReminder = reader.GetInt32(reader.GetOrdinal("HasReminder")) == 1,
                        Ringtone = reader.GetString(reader.GetOrdinal("Ringtone")),
                        CreatedAt = DateTime.Parse(reader.GetString(reader.GetOrdinal("CreatedAt"))),
                        IsActive = true,
                        StartDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("StartDate"))),
                        EndDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("EndDate")))
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching active habits: " + ex.Message);
            }

            return habits;
        }

        public static List<HabitDTO> GetAllInactiveHabits()
        {
            InitializeDatabase();
            var habits = new List<HabitDTO>();

            try
            {
                using var connection = new SqliteConnection(connectionString);
                connection.Open();
                string query = "SELECT * FROM Habits WHERE IsActive = 0 ORDER BY CreatedAt DESC";

                using var command = new SqliteCommand(query, connection);
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    habits.Add(new HabitDTO
                    {
                        HabitID = reader.GetInt32(reader.GetOrdinal("HabitID")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Description = reader.GetString(reader.GetOrdinal("Description")),
                        Color = reader.GetString(reader.GetOrdinal("Color")),
                        GroupID = reader.GetInt32(reader.GetOrdinal("GroupID")),
                        ReminderTime = TimeSpan.TryParse(reader.GetString(reader.GetOrdinal("ReminderTime")), out var time) ? time : (TimeSpan?)null,
                        HasReminder = reader.GetInt32(reader.GetOrdinal("HasReminder")) == 1,
                        Ringtone = reader.GetString(reader.GetOrdinal("Ringtone")),
                        CreatedAt = DateTime.Parse(reader.GetString(reader.GetOrdinal("CreatedAt"))),
                        IsActive = false,
                        StartDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("StartDate"))),
                        EndDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("EndDate")))
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching inactive habits: " + ex.Message);
            }

            return habits;
        }

        public static int GetActiveHabitsCount()
        {
            InitializeDatabase();
            int count = 0;

            try
            {
                using var connection = new SqliteConnection(connectionString);
                connection.Open();
                string query = "SELECT COUNT(*) FROM Habits WHERE IsActive = 1";

                using var command = new SqliteCommand(query, connection);
                count = Convert.ToInt32(command.ExecuteScalar());
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error counting active habits: " + ex.Message);
            }

            return count;
        }

        public static int GetInactiveHabitsCount()
        {
            InitializeDatabase();
            int count = 0;

            try
            {
                using var connection = new SqliteConnection(connectionString);
                connection.Open();
                string query = "SELECT COUNT(*) FROM Habits WHERE IsActive = 0";

                using var command = new SqliteCommand(query, connection);
                count = Convert.ToInt32(command.ExecuteScalar());
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error counting inactive habits: " + ex.Message);
            }

            return count;
        }

        public static int GetTotalHabitsCount()
        {
            InitializeDatabase();
            int count = 0;

            try
            {
                using var connection = new SqliteConnection(connectionString);
                connection.Open();
                string query = "SELECT COUNT(*) FROM Habits";

                using var command = new SqliteCommand(query, connection);
                count = Convert.ToInt32(command.ExecuteScalar());
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error counting total habits: " + ex.Message);
            }

            return count;
        }

        public static List<HabitDTO> GetHabitsForToday()
        {
            InitializeDatabase();
            var habits = new List<HabitDTO>();
            var today = DateTime.Now.Date;

            try
            {
                using var connection = new SqliteConnection(connectionString);
                connection.Open();

                string query = @"
            SELECT * FROM Habits 
            WHERE DATE(StartDate) <= DATE($Today)
              AND DATE(EndDate) >= DATE($Today)
              AND IsActive = 0";

                using var command = new SqliteCommand(query, connection);
                command.Parameters.AddWithValue("$Today", today.ToString("yyyy-MM-dd"));

                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    habits.Add(new HabitDTO
                    {
                        HabitID = reader.GetInt32(reader.GetOrdinal("HabitID")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Description = reader.GetString(reader.GetOrdinal("Description")),
                        Color = reader.GetString(reader.GetOrdinal("Color")),
                        GroupID = reader.GetInt32(reader.GetOrdinal("GroupID")),
                        ReminderTime = TimeSpan.TryParse(reader.GetString(reader.GetOrdinal("ReminderTime")), out var time) ? time : (TimeSpan?)null,
                        HasReminder = reader.GetInt32(reader.GetOrdinal("HasReminder")) == 1,
                        Ringtone = reader.GetString(reader.GetOrdinal("Ringtone")),
                        CreatedAt = DateTime.Parse(reader.GetString(reader.GetOrdinal("CreatedAt"))),
                        IsActive = reader.GetInt32(reader.GetOrdinal("IsActive")) == 1,
                        StartDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("StartDate"))),
                        EndDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("EndDate")))
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching today's habits: " + ex.Message);
            }

            return habits;
        }

        public static List<HabitDTO> GetActiveHabitsByGroupID(int groupId)
        {
            InitializeDatabase();
            var habits = new List<HabitDTO>();

            try
            {
                using var connection = new SqliteConnection(connectionString);
                connection.Open();

                string query = @"
            SELECT * FROM Habits 
            WHERE GroupID = $GroupID 
              AND IsActive = 1";

                using var command = new SqliteCommand(query, connection);
                command.Parameters.AddWithValue("$GroupID", groupId);

                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    habits.Add(new HabitDTO
                    {
                        HabitID = reader.GetInt32(reader.GetOrdinal("HabitID")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Description = reader.GetString(reader.GetOrdinal("Description")),
                        Color = reader.GetString(reader.GetOrdinal("Color")),
                        GroupID = reader.GetInt32(reader.GetOrdinal("GroupID")),
                        ReminderTime = TimeSpan.TryParse(reader.GetString(reader.GetOrdinal("ReminderTime")), out var time) ? time : (TimeSpan?)null,
                        HasReminder = reader.GetInt32(reader.GetOrdinal("HasReminder")) == 1,
                        Ringtone = reader.GetString(reader.GetOrdinal("Ringtone")),
                        CreatedAt = DateTime.Parse(reader.GetString(reader.GetOrdinal("CreatedAt"))),
                        IsActive = true,
                        StartDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("StartDate"))),
                        EndDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("EndDate")))
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error reading active habits by group: " + ex.Message);
            }

            return habits;
        }


        public static List<HabitDTO> GetInactiveHabitsByGroupID(int groupId)
        {
            InitializeDatabase();
            var habits = new List<HabitDTO>();

            try
            {
                using var connection = new SqliteConnection(connectionString);
                connection.Open();

                string query = @"
            SELECT * FROM Habits 
            WHERE GroupID = $GroupID 
              AND IsActive = 0";

                using var command = new SqliteCommand(query, connection);
                command.Parameters.AddWithValue("$GroupID", groupId);

                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    habits.Add(new HabitDTO
                    {
                        HabitID = reader.GetInt32(reader.GetOrdinal("HabitID")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Description = reader.GetString(reader.GetOrdinal("Description")),
                        Color = reader.GetString(reader.GetOrdinal("Color")),
                        GroupID = reader.GetInt32(reader.GetOrdinal("GroupID")),
                        ReminderTime = TimeSpan.TryParse(reader.GetString(reader.GetOrdinal("ReminderTime")), out var time) ? time : (TimeSpan?)null,
                        HasReminder = reader.GetInt32(reader.GetOrdinal("HasReminder")) == 1,
                        Ringtone = reader.GetString(reader.GetOrdinal("Ringtone")),
                        CreatedAt = DateTime.Parse(reader.GetString(reader.GetOrdinal("CreatedAt"))),
                        IsActive = false,
                        StartDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("StartDate"))),
                        EndDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("EndDate")))
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error reading inactive habits by group: " + ex.Message);
            }

            return habits;
        }


    }
}


