using Microsoft.Data.Sqlite;
using Excalibur.Models;
using System.Transactions;

internal class Database : IDisposable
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

        try
        {
            DBOpen();
            InitialTable();
        }
        catch
        {
            connection.Dispose();
            throw;
        }
    }

    public void DBOpen()
    {
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA foreign_keys = ON;";
        command.ExecuteNonQuery();
    }

    public void InitialTable()
    {
        using var command = connection.CreateCommand();
        using var transaction = connection.BeginTransaction();
        command.Transaction = transaction;

        try
        {
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Config(
                    SelectedTheme TEXT NOT NULL DEFAULT 'Excalibur Noir',
                    SortSelected TEXT NOT NULL DEFAULT 'Name Ascendent'
                );
            ";
            command.ExecuteNonQuery();

            command.CommandText = @"
                INSERT INTO Config (SelectedTheme, SortSelected)
                SELECT 'Excalibur Noir', 'Name_Ascending'
                WHERE NOT EXISTS (SELECT 1 FROM Config);
            ";
  
            command.ExecuteNonQuery();
            
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Medias(
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Year INTEGER NOT NULL,
                    DateTimeAdded TEXT NOT NULL,
                    MediaPath TEXT NOT NULL,
                    CoverPath TEXT,
                    Category TEXT NOT NULL
                );
            ";
            command.ExecuteNonQuery();

            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Books(
                    MediaID INTEGER PRIMARY KEY,
                    Author TEXT,
                    FOREIGN KEY (MediaID) REFERENCES Medias(Id) ON DELETE CASCADE
                );
            ";
            command.ExecuteNonQuery();

            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Games(
                    MediaID INTEGER PRIMARY KEY,
                    Developer TEXT,
                    FOREIGN KEY (MediaID) REFERENCES Medias(Id) ON DELETE CASCADE
                );
            ";
            command.ExecuteNonQuery();
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }


    public long MainTables(Media media, string MediaPath)
    {
        using var transaction = connection.BeginTransaction();

        try
        {
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            
            command.CommandText = @"
            SELECT 1
            FROM Medias
            WHERE MediaPath = $mediaPath
            LIMIT 1;
        ";

            command.Parameters.AddWithValue("$mediaPath", MediaPath);

            bool alreadyExists;

            using (var reader = command.ExecuteReader())
            {
                alreadyExists = reader.Read();
            }

            if (alreadyExists)
            {
                throw new InvalidOperationException(
                    $"{media.Name} already exists in the database."
                );
            }

            command.Parameters.Clear();

            command.CommandText = @"
                INSERT INTO Medias
                    (Name, Year, DateTimeAdded, MediaPath, CoverPath, Category)
                VALUES
                    ($name, $year, $dtadded, $mediaPath, $coverPath, $category);
            ";

            command.Parameters.AddWithValue("$name", media.Name);
            command.Parameters.AddWithValue("$year", media.Year);
            command.Parameters.AddWithValue("$dtadded", media.DateTimeAdded.ToString("yyyy-MM-dd HH:mm:ss"));
            command.Parameters.AddWithValue("$mediaPath", MediaPath);
            command.Parameters.AddWithValue(
                "$coverPath",
                (object?)media.Cover.Path ?? DBNull.Value
            );
            command.Parameters.AddWithValue(
                "$category",
                media.Category.ToString()
            );

            command.ExecuteNonQuery();

            command.Parameters.Clear();
            command.CommandText = "SELECT last_insert_rowid();";

            long mediaID = Convert.ToInt64(command.ExecuteScalar());

            switch (media)
            {
                case Book book:
                    using (var insertCommand = connection.CreateCommand())
                    {
                        insertCommand.Transaction = transaction;

                        insertCommand.CommandText = @"
                        INSERT INTO Books (MediaID, Author)
                        VALUES ($id, $author);
                    ";

                        insertCommand.Parameters.AddWithValue("$id", mediaID);
                        insertCommand.Parameters.AddWithValue(
                            "$author",
                            (object?)book.Author ?? DBNull.Value
                        );

                        insertCommand.ExecuteNonQuery();
                    }
                    break;

                case Game game:
                    using (var insertCommand = connection.CreateCommand())
                    {
                        insertCommand.Transaction = transaction;

                        insertCommand.CommandText = @"
                        INSERT INTO Games (MediaID, Developer)
                        VALUES ($id, $developer);
                    ";

                        insertCommand.Parameters.AddWithValue("$id", mediaID);
                        insertCommand.Parameters.AddWithValue(
                            "$developer",
                            (object?)game.Developer ?? DBNull.Value
                        );

                        insertCommand.ExecuteNonQuery();
                    }
                    break;

                default:
                    throw new NotSupportedException(
                        $"Not supported: {media.Category}"
                    );
            }

            transaction.Commit();

            return mediaID;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao adicionar mídia: {ex}");

            try
            {
                transaction.Rollback();
            }
            catch (Exception rollbackException)
            {
                Console.WriteLine(
                    $"Erro no rollback: {rollbackException.Message}"
                );
            }

            return -1;
        }
    }


    public long AddMediaDB(Media media, string MediaPath) => MainTables(media, MediaPath);

    public bool RemoveMediaDB(long id)
    {
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Medias WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", id);
        return command.ExecuteNonQuery() > 0;
    }

    public bool ModifyInfoDB(long id, string column, string data)
    {
        using var command = connection.CreateCommand();

        if (column == "Name" || column == "Year" || column == "Category")
        {
            command.CommandText = $@"
                UPDATE Medias
                SET {column} = $data
                WHERE Id = $id;
            ";
        }
        else if (column == "Author")
        {
            command.CommandText = $@"
                UPDATE Books
                SET {column} = $data
                WHERE MediaID = $id;
            ";
        }
        else if (column == "Developer")
        {
            command.CommandText = $@"
                UPDATE Games
                SET {column} = $data
                WHERE MediaID = $id;
            ";
        }
        else
        {
            return false;
        }

        command.Parameters.AddWithValue("$data", data);
        command.Parameters.AddWithValue("$id", id);
        return command.ExecuteNonQuery() > 0;
    }

    public Dictionary<string, string> ConfigInfo()
    {
        Dictionary<string, string> configs = new()
        {
            ["CurrentTheme"] = "Excalibur Noir",
            ["CurrentSort"] = "Name_Ascending"
        };
        
        using var command = connection.CreateCommand();

        command.CommandText = "SELECT * FROM Config LIMIT 1";

        using var reader = command.ExecuteReader();

        if (reader.Read())
        {
            configs["CurrentTheme"] = reader.GetString(reader.GetOrdinal("SelectedTheme"));
            configs["CurrentSort"] = reader.GetString(reader.GetOrdinal("SortSelected"));
        }

        return configs;
    }

    public bool ConfigChange(string column, string data)
    {
        using var command = connection.CreateCommand();

        try{
                command.CommandText = @$"
                UPDATE Config
                SET {column} = $data
            ";
            
            command.Parameters.AddWithValue("$data", data);

            command.ExecuteNonQuery();

            return true;
        }
        catch
        {
            return false;
        }
    }
    
    public List<Media> GetAllMedias()
    {
        using var transaction = connection.BeginTransaction();
        try
        {

            List<Media> DBMedias = new List<Media>();
            using var command = connection.CreateCommand();
            using var settingsCommand = connection.CreateCommand();

            command.Transaction = transaction;
            settingsCommand.Transaction = transaction;

            settingsCommand.CommandText = @"SELECT * FROM Config";

            using var settingsReader = settingsCommand.ExecuteReader();
            string sortSelected = "";

            if (settingsReader.Read())
            {
                sortSelected = settingsReader.GetString(settingsReader.GetOrdinal("SortSelected"));
            }
            else
            {
                sortSelected = "Name_Ascending";
            }

            System.Diagnostics.Debug.WriteLine($"Sort lido do banco: {sortSelected}");

            string orderbysort = "";

            switch (sortSelected)
            {
                case "Name_Ascending":
                    orderbysort = "ORDER BY Medias.Name COLLATE NOCASE ASC";
                    break;
                case "Name_Descending":
                    orderbysort = "ORDER BY Medias.Name COLLATE NOCASE DESC";
                    break;
                case "Date_Ascending":
                    orderbysort = "ORDER BY Medias.DateTimeAdded COLLATE NOCASE ASC";
                    break;
                case "Date_Descending":
                    orderbysort = "ORDER BY Medias.DateTimeAdded COLLATE NOCASE DESC";
                    break;
                case "Category_Ascending":
                    orderbysort = "ORDER BY Medias.Category ASC, Medias.Name COLLATE NOCASE ASC";
                    break;
                case "Category_Descending":
                    orderbysort = "ORDER BY Medias.Category DESC, Medias.Name COLLATE NOCASE ASC";
                    break;
                default:
                    orderbysort = "ORDER BY Medias.Name COLLATE NOCASE ASC";
                    break;
            }

            command.CommandText = @$"
                SELECT * FROM Medias
                LEFT JOIN Books ON Medias.Id = Books.MediaID
                LEFT JOIN Games ON Medias.Id = Games.MediaID
                {orderbysort}
            ";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                int id = reader.GetInt32(reader.GetOrdinal("Id"));
                string name = reader.GetString(reader.GetOrdinal("Name"));
                int year = reader.GetInt32(reader.GetOrdinal("Year"));
                string date = reader.GetString(reader.GetOrdinal("DateTimeAdded"));
                string category = reader.GetString(reader.GetOrdinal("Category"));
                string? coverPath = reader.IsDBNull(reader.GetOrdinal("CoverPath")) ? null : reader.GetString(reader.GetOrdinal("CoverPath"));
                string? author = reader.IsDBNull(reader.GetOrdinal("Author")) ? null : reader.GetString(reader.GetOrdinal("Author"));
                string? developer = reader.IsDBNull(reader.GetOrdinal("Developer")) ? null : reader.GetString(reader.GetOrdinal("Developer"));

                switch (category)
                {
                    case "Book":
                        var book = new Book(name, year, date: date, coverPath: coverPath, author: author);
                        book.InsertID(id);
                        DBMedias.Add(book);
                        break;
                    case "Game":
                        var game = new Game(name, year, date: date, coverPath: coverPath, developer: developer);
                        game.InsertID(id);
                        DBMedias.Add(game);
                        break;
                }
            }

            transaction.Commit();
            return DBMedias;
        }
        catch
        {
            transaction.Rollback();
            List<Media> empty = new();
            return empty;
        }
    }

    public void Dispose() => connection.Dispose();
}
