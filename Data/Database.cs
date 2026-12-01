    using Microsoft.Data.Sqlite;
    using Excalibur.Models;

    internal class Database
    {
        private SqliteConnection connection;
        public Database(string DBpath)
        {
            var connectionString = new SqliteConnectionStringBuilder
            {
                DataSource = DBpath,
                Mode = SqliteOpenMode.ReadWriteCreate
            };

            connection = new SqliteConnection(connectionString.ToString());
            DBOpen();
            InitialTable();
        }

        public void DBOpen()
        {
            connection.Open();
        }

        public void DBClose()
        {
            connection.Close();
        }

        public void InitialTable()
        {
            using var command = connection.CreateCommand();
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Medias(
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Year INTEGER,
                    Type TEXT NOT NULL
                );
            ";
            command.ExecuteNonQuery();
        }

        public void CreateTables(string tableName, string type)
        {
            using var command = connection.CreateCommand();

            switch (type)
            {
                case "Book":
                    command.CommandText = @$"
                        CREATE TABLE IF NOT EXISTS Books(
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Name TEXT NOT NULL,
                            Year INTEGER,
                            Type TEXT NOT NULL,
                            Author TEXT
                        )
                    ";
                    command.ExecuteNonQuery();
                    break;
                case "Game":
                    command.CommandText = @$"
                        CREATE TABLE IF NOT EXISTS Games(
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Name TEXT NOT NULL,
                            Year INTEGER,
                            Type TEXT NOT NULL,
                            Developer TEXT
                        );
                    ";
                    command.ExecuteNonQuery();
                    break;

                default:
                    break;
            }

            command.CommandText = @$"
                CREATE TABLE IF NOT EXISTS [{tableName}](
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Year INTEGER,
                    Type TEXT NOT NULL
                );
            ";

            command.ExecuteNonQuery();
        }

        public void InsertValues(Media media, string tableName, string type)
        {
            using var command = connection.CreateCommand();
            using var typeCommand = connection.CreateCommand();

            switch (type)
            {
                case "Book":
                    typeCommand.CommandText = @$"
                        INSERT INTO Books(Name, Year, Type, Author)
                        VALUES($name, $year, $type, $author)
                    ";
                    typeCommand.Parameters.AddWithValue("$name", media.Name);
                    typeCommand.Parameters.AddWithValue("$year", media.Year);
                    typeCommand.Parameters.AddWithValue("$type", media.Type.ToString());

                    if (media is Book book)
                    {
                        typeCommand.Parameters.AddWithValue("$author", (object?)book.Author ?? DBNull.Value);
                    }
                    typeCommand.ExecuteNonQuery();
                    break;
            }

            command.CommandText = @$"
                INSERT INTO [{tableName}](Name, Year, Type)
                VALUES($name, $year, $type)
            ";

            command.Parameters.AddWithValue("$name", media.Name);
            command.Parameters.AddWithValue("$year", media.Year);
            command.Parameters.AddWithValue("$type", media.Type.ToString());

            command.ExecuteNonQuery();
        }
        
        public void AddMediaDB(Media media, string tableName = "Medias")
        {
            using var command = connection.CreateCommand();

            CreateTables(tableName, media.Type.ToString());
            InsertValues(media, tableName, media.Type.ToString());

        }
        
    }