using Excalibur.Models;

using Library library = new Library();

library.AddMedia(new Book("Zaregoto", 2002, "Nisio Isin"));
library.AddMedia(new Book("Monogatari", 2006, "Nisio Isin"));
library.AddMedia(new Game("Yume Nikki", 2004, "Kikiyama"));
library.AddMedia(new Game("Danganronpa", 2010, "SpikeChunsoft"));

library.DisplayList();
