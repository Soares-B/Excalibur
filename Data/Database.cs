using Microsoft.Data.Sqlite;
using Excalibur.Models;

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
                CREATE TABLE IF NOT EXISTS Medias(
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Year INTEGER NOT NULL,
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
        }
    }

    public long MainTables(Media media, string MediaPath)
    {
        using var transaction = connection.BeginTransaction();
        using var command = connection.CreateCommand();

        command.Transaction = transaction;

        try
        {
            command.CommandText = @"
                INSERT INTO Medias (Name, Year, MediaPath, CoverPath, Category)
                VALUES ($name, $year, $mediaPath, $coverPath, $category);
            ";
            command.Parameters.AddWithValue("$name", media.Name);
            command.Parameters.AddWithValue("$year", media.Year);
            command.Parameters.AddWithValue("$mediaPath", MediaPath);
            command.Parameters.AddWithValue("$coverPath", media.Cover ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("$category", media.Category.ToString());

            command.ExecuteNonQuery();
            command.CommandText = "SELECT last_insert_rowid()";
            long mediaID = (long)command.ExecuteScalar();

            switch (media.Category.ToString())
            {
                case "Book":
                {
                    using var insertCommand = connection.CreateCommand();

                    insertCommand.CommandText = @"
                        INSERT INTO Books (MediaID, Author)
                        VALUES ($id, $author);
                    ";
                    insertCommand.Parameters.AddWithValue("$id", mediaID);
                    if (media is Book book)
                    {
                        insertCommand.Parameters.AddWithValue("$author", (object?)book.Author ?? DBNull.Value);
                    }
                    insertCommand.ExecuteNonQuery();
                    break;
                }
                    
                case "Game":
                {
                    using var insertCommand = connection.CreateCommand();
                    insertCommand.Transaction = transaction;

                    insertCommand.CommandText = @"
                        INSERT INTO Games (MediaID, Developer)
                        VALUES ($id, $developer);
                    ";
                    insertCommand.Parameters.AddWithValue("$id", mediaID);
                    if (media is Game game)
                    {
                        insertCommand.Parameters.AddWithValue("$developer", (object?)game.Developer ?? DBNull.Value);
                    }
                    insertCommand.ExecuteNonQuery();
                    break;
                }
                default:
                    Console.WriteLine("Not a known category of file");
                    break;

            }
            transaction.Commit();
            return mediaID;
        }
        catch
        {
            transaction.Rollback();
            return -1;
        }
       
    }

    public long AddMediaDB(Media media, string MediaPath)
    {
        long id = MainTables(media, MediaPath); 
        return id;
        
    }

    public bool RemoveMediaDB(long id)
    {
        using var command = connection.CreateCommand();

        command.CommandText = @"
            DELETE FROM Medias
            WHERE Id = $id
        ";
        command.Parameters.AddWithValue("$id", id);

        int rowsAffected = command.ExecuteNonQuery();

        return rowsAffected > 0;
    }

    public bool ModifyInfoDB(long id, string column, string data)
    {
        using var command = connection.CreateCommand();

        if(column == "Name" || column == "Year" || column == "Category")
        {
            command.CommandText = $@"
                UPDATE Medias
                SET {column} = $data
                WHERE Id = $id;
            ";
            command.Parameters.AddWithValue("$data", data);
            command.Parameters.AddWithValue("$id", id);

        }else if(column == "Author")
        {
            command.CommandText = $@"
                UPDATE Books
                SET {column} = $data
                WHERE MediaID = $id;
            ";
            command.Parameters.AddWithValue("$data", data);
            command.Parameters.AddWithValue("$id", id);

        }else if(column == "Developer")
        {
            command.CommandText = $@"
                UPDATE Games
                SET {column} = $data
                WHERE MediaID = $id;
            ";
            command.Parameters.AddWithValue("$data", data);
            command.Parameters.AddWithValue("$id", id);

        }

        int rowsAffected = command.ExecuteNonQuery();

        return rowsAffected > 0;
    }   

    public List<Media> GetAllMedias()
    {
        List<Media> DBMedias = new List<Media>();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            SELECT * FROM Medias
            LEFT JOIN Books ON Medias.Id = Books.MediaID
            LEFT JOIN Games ON Medias.Id = Games.MediaID
        ";


        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            int id = reader.GetInt32(reader.GetOrdinal("Id"));
            string name = reader.GetString(reader.GetOrdinal("Name"));
            int year = reader.GetInt32(reader.GetOrdinal("Year"));
            string category = reader.GetString(reader.GetOrdinal("Category"));
            string? coverPath = reader.IsDBNull(reader.GetOrdinal("CoverPath")) ? null : reader.GetString(reader.GetOrdinal("CoverPath"));
            string? author = reader.IsDBNull(reader.GetOrdinal("Author")) ? null : reader.GetString(reader.GetOrdinal("Author"));
            string? developer = reader.IsDBNull(reader.GetOrdinal("Developer")) ? null : reader.GetString(reader.GetOrdinal("Developer"));

            switch (category)
            {
                case "Book":
                    {
                        Book book = new Book(name, year, coverPath, author);
                        book.InsertID(id);
                        DBMedias.Add(book);
                        break;
                    }
                case "Game":
                    {                       
                        Game game = new Game(name, year, coverPath, developer);
                        game.InsertID(id);
                        DBMedias.Add(game);
                        break;
                    }
                default:
                    break;
            }
        }

        return DBMedias;

    }

    public void Dispose()
    {
        connection.Dispose();
    }

}