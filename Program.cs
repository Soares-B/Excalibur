using Excalibur.Models;
using System.IO;

Library library = new Library();

library.AddMedia(new Book("Zaregoto", 2002, "Nisio Isin"));
library.AddMedia(new Game("Yume Nikki", 2004, "Kikiyama"));

Console.WriteLine("");
