using System.Text;

const int IndulokSzama = 691;
List<Versenyzo> versenyzok = [];

using StreamReader sr = new("..\\..\\..\\resources\\bukkm2019.txt", Encoding.UTF8);
_ = sr.ReadLine();
while (!sr.EndOfStream) versenyzok.Add(new(sr.ReadLine()));

Console.WriteLine("4f.: a versenyt nem teljesítők aránya: " +
    $"{100 - versenyzok.Count / (float)IndulokSzama * 100:0.0000}%");

var f5 = versenyzok.Count(v => v.Tav == "Rövid" && v.Kategoria[^1] == 'n');
Console.WriteLine($"5f.: rövid távú versenyen női versenyzők száma: {f5} fő");

var f6 = versenyzok.Any(v => v.Ido > TimeSpan.Parse("06:00:00"));
Console.WriteLine($"6f.: {(f6 ? "volt" : "nem volt")} " +
    $"olyan versenyző, aki 6 óránál több időt töltött a versenyen");

var f7 = versenyzok
    .Where(v => v.Tav == "Rövid" && v.Kategoria == "ff")
    .MinBy(v => v.Ido);
Console.WriteLine($"7f.: rövidtávon a felnőtt férfiak között a győztes: \n{f7}");

var f8 = versenyzok
    .Where(v => v.Kategoria[^1] == 'f')
    .GroupBy(v => v.Kategoria)
    .OrderBy(g => g.Key)
    .ToDictionary(g => g.Key, g => g.Count());
Console.WriteLine("8f.: férfi versenyzők száma kategóriánként:");
foreach (var kvp in f8) Console.WriteLine($"\t{kvp.Key,-4} - {kvp.Value,3} fő");

