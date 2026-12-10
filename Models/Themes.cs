using System;
namespace Excalibur.Models;
public class Theme
{
	public Dictionary<string, string[]> Temas {get; private set;} = new();

	public Theme()
	{
		Temas.Add("Saber", ["#F3E6C1", "#D2CFBF", "#A2BCC4", "#36486A", "#293853"]);
		Temas.Add("Miku", ["#FDFEF2", "#FBE4D6", "#94D1D2", "#50B7B4", "#00939B"]);
	}

	public string[] GetPallete(string chosenTheme)
	{
		return Temas.TryGetValue(chosenTheme, out string[]? colors) 
        ? colors 
        : [];
	}
}