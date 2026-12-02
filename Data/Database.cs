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
                    Category TEXT NOT NULL
                );
            ";
            command.ExecuteNonQuery();
        }

        public void CreateTables(string tableName, string category)
        {
            using var command = connection.CreateCommand();

            switch (category)
            {
                case "Book":
                    command.CommandText = @$"
                        CREATE TABLE IF NOT EXISTS Books(
                            MediaID INTEGER PRIMARY KEY AUTOINCREMENT,
                            Author TEXT
                            FOREIGN KEY (MediaID) REFERENCES Medias(Id)
                        )
                    ";
                    command.ExecuteNonQuery();
                    break;
                case "Game":
                    command.CommandText = @$"
                        CREATE TABLE IF NOT EXISTS Games(
                            MediaID INTEGER PRIMARY KEY AUTOINCREMENT,
                            Developer TEXT
                            FOREIGN KEY (MediaID) REFERENCES Medias(Id)
                        );
                    ";
                    command.ExecuteNonQuery();
                    break;

                default:
                    break;
            }

            command.CommandText = @$"
                CREATE TABLE IF NOT EXISTS [{tableName}](
                    MediaID INTEGER PRIMARY KEY AUTOINCREMENT,
                    Category TEXT NOT NULL
                );
            ";

            command.ExecuteNonQuery();
        }

        public void InsertValues(Media media, string tableName, string category)
        {
            using var command = connection.CreateCommand();
            using var categoryCommand = connection.CreateCommand();

            switch (category)
            {
                case "Book":
                    categoryCommand.CommandText = @$"
                        INSERT INTO Books(Name, Year, Category, Author)
                        VALUES($name, $year, $category, $author);
                    ";
                    categoryCommand.Parameters.AddWithValue("$name", media.Name);
                    categoryCommand.Parameters.AddWithValue("$year", media.Year);
                    categoryCommand.Parameters.AddWithValue("$category", media.Category.ToString());

                    if (media is Book book)
                    {
                        categoryCommand.Parameters.AddWithValue("$author", (object?)book.Author ?? DBNull.Value);
                    }
                    categoryCommand.ExecuteNonQuery();
                    break;
                case "Game":
                    categoryCommand.CommandText = @$"
                        INSERT INTO Games(Name, Year, Category, Developer)
                        VALUES($name, $year, $category, $developer);
                    ";
                    categoryCommand.Parameters.AddWithValue("$name", media.Name);
                    categoryCommand.Parameters.AddWithValue("$year", media.Year);
                    categoryCommand.Parameters.AddWithValue("$category", media.Category.ToString());

                    if (media is Game game)
                    {
                        categoryCommand.Parameters.AddWithValue("$developer", (object?)game.Developer ?? DBNull.Value);       
                    }
                    categoryCommand.ExecuteNonQuery();
                    break;
            }

            command.CommandText = @$"
                INSERT INTO [{tableName}](Name, Year, Category)
                VALUES($name, $year, $category)
            ";

            command.Parameters.AddWithValue("$name", media.Name);
            command.Parameters.AddWithValue("$year", media.Year);
            command.Parameters.AddWithValue("$category", media.Category.ToString());

            command.ExecuteNonQuery();
        }
        
        public void AddMediaDB(Media media, string tableName = "Medias")
        {
            using var command = connection.CreateCommand();

            CreateTables(tableName, media.Category.ToString());
            InsertValues(media, tableName, media.Category.ToString());

        }
        
        public List<Media> GetMedias(string tableName = "Medias")
        {
            List<Media> medias = new List<Media>();
            using var command = connection.CreateCommand();

            command.CommandText = $"SELECT * FROM [{tableName}]";
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                string name = reader.GetString(reader.GetOrdinal("Name"));
                int year = reader.GetInt32(reader.GetOrdinal("Year"));
                string category = reader.GetString(reader.GetOrdinal("Category"));

            switch (category)
                {
                    case "Book":
                        medias.Add(new Book(name, year));
                        break;
                    case "Game":
                        medias.Add(new Game(name, year));
                        break;
                    default:
                        break;
                }
            }

            return medias;
        }
    }