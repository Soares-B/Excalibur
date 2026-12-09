using System;
namespace Excalibur.Models;
public class Theme
{
	public List<List<string>> Temas = new ();
	public List<string> Saber = new () { "#F3E6C1", "#D2CFBF", "#A2BCC4", "#36486A", "#293853" };

	public Theme()
	{
        Temas.Add(Saber);
	}
}
