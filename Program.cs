using Excalibur.Models;
using System.IO;

Library library = new Library();

library.AddMedia(new Book("Zaregoto", 2002, "Nisio Isin"));
library.AddMedia(new Game("Yume Nikki", 2004, "Kikiyama"));

Console.WriteLine("");

CancellationTokenSource cnc = new CancellationTokenSource();
CancellationToken cncToken = cnc.Token;

Task<string> content1 = ReadFileAsync(@"Files\Medias\Book\info.txt", cncToken);
Task<string> content2 = ReadFileAsync(@"Files\Medias\Book\test.txt", cncToken);
Task<string> content3 = ReadFileAsync(@"Files\Medias\Game\test.txt", cncToken);
cnc.CancelAfter(500);

try
{
    string[] contentFinal = await Task.WhenAll(content1, content2, content3);    
    foreach(string conteudo in contentFinal)
    {
        Console.WriteLine(conteudo);
    }
}
catch (OperationCanceledException)
{
    Console.WriteLine("Tarefa cancelada!");
}

await WriteFileAsync(@"Files\Medias\Book\test.txt", "teste de escrita");

async Task<string> ReadFileAsync(string FilePath, CancellationToken token)
{
        return await File.ReadAllTextAsync(FilePath, token);
}

async Task WriteFileAsync(string FilePath, string content)
{
    await File.WriteAllTextAsync(FilePath, content);
}

Console.WriteLine("");