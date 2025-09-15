using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Habit_tracker.Habit_tacker___SQLite
{
    public class clsGroup
    {
        public int? GroupID { get; set; }
        public string Title { get; set; }
        public string Color { get; set; }
        public string Icon { get; set; }

        public clsGroup()
        {
            GroupID = null;
            Title = "";
            Color = "";
            Icon = "";
        }

        public clsGroup(int? groupID, string title, string color, string icon)
        {
            GroupID = groupID;
            Title = title;
            Color = color;
            Icon = icon;
        }
    }

    public static class clsGroupsLite
    {
        private static string _dbPath = Path.Combine(FileSystem.AppDataDirectory, "HabitTracker.db");

        public static string connectionString = $"Data Source={_dbPath};";

        private static void InitializeDatabaseForGroups()
        {
            if (TableExists("Groups"))
                return;

            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Groups (
                    GroupID INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title TEXT,
                    Color TEXT,
                    Icon TEXT
                )";
                        command.ExecuteNonQuery();
                    }

                    using (var insertCommand = connection.CreateCommand())
                    {
                        insertCommand.CommandText = @"
                INSERT INTO Groups (Title, Color, Icon) VALUES 
                ('Health & Wellness', '#FF6F61', 'health.png'),
                ('Career', '#6A1B9A', 'career.png'),
                ('Finance', '#00897B', 'finance.png'),
                ('Relationships', '#F06292', 'relationships.png'),
                ('Personal Growth', '#3949AB', 'growth.png'),
                ('Spirituality', '#5D4037', 'spiritual.png'),
                ('Social Life', '#039BE5', 'social.png'),
                ('Environment', '#43A047', 'environment.png'),
                ('Fun & Recreation', '#FB8C00', 'fun.png'),
                ('Contribution', '#8D6E63', 'charity.png'),
                ('Mindset', '#7B1FA2', 'mindset.png'),
                ('Productivity', '#0288D1', 'productivity.png')";
                        insertCommand.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("DB Init Error: " + ex.Message);
            }
        }

        private static bool TableExists(string tableName)
        {
            bool exists = false;
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "SELECT name FROM sqlite_master WHERE type='table' AND name=$tableName";
                    command.Parameters.AddWithValue("$tableName", tableName);
                    using (var reader = command.ExecuteReader())
                    {
                        exists = reader.Read();
                    }
                }
            }
            return exists;
        }

        public static bool AddGroup(clsGroup group)
        {
            InitializeDatabaseForGroups();

            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = @"
                            INSERT INTO Groups (Title, Color, Icon)
                            VALUES ($Title, $Color, $Icon)";
                        command.Parameters.AddWithValue("$Title", group.Title);
                        command.Parameters.AddWithValue("$Color", group.Color);
                        command.Parameters.AddWithValue("$Icon", group.Icon);

                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error adding group: " + ex.Message);
                return false;
            }
        }

        public static List<clsGroup> GetAllGroups()
        {
            var groups = new List<clsGroup>();
            InitializeDatabaseForGroups();

            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM Groups ORDER BY Title ASC";
                    using (var command = new SqliteCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            groups.Add(new clsGroup
                            {
                                GroupID = reader.GetInt32(reader.GetOrdinal("GroupID")),
                                Title = reader.GetString(reader.GetOrdinal("Title")),
                                Color = reader.GetString(reader.GetOrdinal("Color")),
                                Icon = reader.GetString(reader.GetOrdinal("Icon"))
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error getting groups: " + ex.Message);
            }

            return groups;
        }

        public static List<string> GetAllGroupTitles()
        {
            InitializeDatabaseForGroups(); 
            var titles = new List<string>();

            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT Title FROM Groups ORDER BY Title ASC";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                titles.Add(reader.GetString(0));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching titles: " + ex.Message);
            }

            return titles;
        }

        public static async Task<List<clsGroup>> GetAllGroupsAsync()
        {
            var groups = new List<clsGroup>();
            InitializeDatabaseForGroups();

            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string query = "SELECT * FROM Groups ORDER BY Title ASC";
                    using (var command = new SqliteCommand(query, connection))
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            groups.Add(new clsGroup
                            {
                                GroupID = reader.GetInt32(reader.GetOrdinal("GroupID")),
                                Title = reader.GetString(reader.GetOrdinal("Title")),
                                Color = reader.GetString(reader.GetOrdinal("Color")),
                                Icon = reader.GetString(reader.GetOrdinal("Icon"))
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error getting groups (async): " + ex.Message);
            }

            return groups;
        }

        public static bool UpdateGroup(clsGroup group)
        {
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    string query = @"
                UPDATE Groups 
                SET Title = $Title, Color = $Color, Icon = $Icon 
                WHERE GroupID = $GroupID";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("$Title", group.Title);
                        command.Parameters.AddWithValue("$Color", group.Color);
                        command.Parameters.AddWithValue("$Icon", group.Icon);
                        command.Parameters.AddWithValue("$GroupID", group.GroupID);

                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error updating group: " + ex.Message);
                return false;
            }
        }

        public static clsGroup FindGroupByID(int groupId)
        {
            InitializeDatabaseForGroups();

            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM Groups WHERE GroupID = $GroupID";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("$GroupID", groupId);

                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new clsGroup
                                {
                                    GroupID = reader.GetInt32(reader.GetOrdinal("GroupID")),
                                    Title = reader.GetString(reader.GetOrdinal("Title")),
                                    Color = reader.GetString(reader.GetOrdinal("Color")),
                                    Icon = reader.GetString(reader.GetOrdinal("Icon"))
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error finding group: " + ex.Message);
            }

            return null;
        }

        public static async Task<clsGroup> FindGroupByIDAsync(int groupId)
        {
            InitializeDatabaseForGroups();

            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string query = "SELECT * FROM Groups WHERE GroupID = $GroupID";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("$GroupID", groupId);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new clsGroup
                                {
                                    GroupID = reader.GetInt32(reader.GetOrdinal("GroupID")),
                                    Title = reader.GetString(reader.GetOrdinal("Title")),
                                    Color = reader.GetString(reader.GetOrdinal("Color")),
                                    Icon = reader.GetString(reader.GetOrdinal("Icon"))
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error finding group: " + ex.Message);
            }

            return null;
        }

        public static bool DeleteGroup(int GroupId)
        {
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();

                    string query = "DELETE FROM Groups WHERE GroupID = $GroupID";
                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("$GroupID", GroupId);
                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }
    }
}


