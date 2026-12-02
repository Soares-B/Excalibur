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

    public void MainTables(Media media)
    {
        using var command = connection.CreateCommand();
        using var createCommand = connection.CreateCommand();

        command.CommandText = @"
            INSERT INTO Medias (Name, Year, Category)
            VALUES ($name, $year, $category);
        ";
        command.Parameters.AddWithValue("$name", media.Name);
        command.Parameters.AddWithValue("$year", media.Year);
        command.Parameters.AddWithValue("$category", media.Category.ToString());

        command.ExecuteNonQuery();
        command.CommandText = "SELECT last_insert_rowid()";
        long mediaID = (long)command.ExecuteScalar();

        switch (media.Category.ToString())
        {
            case "Book":
            {
                using var insertCommand = connection.CreateCommand();
                createCommand.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Books(
                        MediaID INTEGER PRIMARY KEY,
                        Author TEXT,
                        FOREIGN KEY (MediaID) REFERENCES Medias(Id)
                    );
                ";
                createCommand.ExecuteNonQuery();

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
                createCommand.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Games(
                        MediaID INTEGER PRIMARY KEY,
                        Developer TEXT,
                        FOREIGN KEY (MediaID) REFERENCES Medias(Id)
                    );
                ";
                createCommand.ExecuteNonQuery();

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
    }

    public void AddMediaDB(Media media)
    {
        MainTables(media); 
    }

    public List<Media> GetAllMedias()
    {
        List<Media> DBMedias = new List<Media>();
        using var command = connection.CreateCommand();

        command.CommandText = "SELECT * FROM Medias";

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            int id = reader.GetInt32(reader.GetOrdinal("Id"));
            string name = reader.GetString(reader.GetOrdinal("Name"));
            int year = reader.GetInt32(reader.GetOrdinal("Year"));
            string category = reader.GetString(reader.GetOrdinal("Category"));

            using var depthCommand = connection.CreateCommand();

            depthCommand.CommandText = "SELECT * FROM " + category + 's' + " WHERE MediaID = $id;";
            depthCommand.Parameters.AddWithValue("$id", id);

            using var depthReader = depthCommand.ExecuteReader();
            depthReader.Read();

            switch (category)
            {
                case "Book":
                    {
                        string author = depthReader.GetString(depthReader.GetOrdinal("Author"));
                        DBMedias.Add(new Book(name, year, author));
                        break;
                    }
                case "Game":
                    {
                        string developer = depthReader.GetString(depthReader.GetOrdinal("Developer"));
                        DBMedias.Add(new Game(name, year, developer));
                        break;
                    }
                default:
                    break;
            }

            Console.WriteLine($"{id} - {name}, {year}, {category}");
        }

        return DBMedias;

    }

}