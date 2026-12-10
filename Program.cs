using RepterApp;

List<Jarat> jaratok = [];

try
{
    foreach (string line in File.ReadAllLines("jaratok.txt").Skip(1))
    {
        string[] adatok = line.Split('|');

        jaratok.Add(new Jarat(adatok[0], adatok[1], adatok[2], int.Parse(adatok[3]), int.Parse(adatok[4]), int.Parse(adatok[5]), bool.Parse(adatok[6])));
    }
}
catch (Exception exc)
{
    Console.WriteLine(exc);
}

Console.WriteLine($"Beolvasott járatok száma: {jaratok.Count} db");

Console.WriteLine("\n1. Szűrés és egyedi értékek:");
Console.WriteLine($"Pontos, legalább 1000 km-es járatok: {jaratok.Count(j => j.Pontos && j.TavolsagKm >= 1000)} db");
string legitarsasagok = string.Join(", ", jaratok.Select(j => j.Legitarsasag));
Console.WriteLine($"Előforduló légitársaságok: {legitarsasagok}");

Console.WriteLine("\n2. Top 3 legtöbb utast szállító járat:");
foreach (Jarat j in jaratok.OrderByDescending(j => j.UtasokSzama).Take(3)) Console.WriteLine(j);

Console.WriteLine("\n3. Aggregációs statisztikák:");
Console.WriteLine($"Összes utas a járatokon: {jaratok.Sum(j => j.UtasokSzama)} fő");
Console.WriteLine($"Átlagos jegyár: {Math.Round(jaratok.Average(j => j.JegyArEur), 1)} EUR");
Console.WriteLine($"Leghosszabb távolság: {jaratok.Max(j => j.TavolsagKm)} km");
Console.WriteLine($"Legrövidebb távolság: {jaratok.Min(j => j.TavolsagKm)} km");

Console.WriteLine("\n4. Elemkeresés és szélsőértékek:");
var legdragabb = jaratok.MaxBy(j => j.JegyArEur);
if (legdragabb != null)
{
    Console.WriteLine($"Legdrágább járat: {legdragabb.JaratSzam} - {legdragabb.Celallomas} ({legdragabb.JegyArEur} EUR)");
}

var legkevUtas = jaratok.MinBy(j => j.UtasokSzama);
if (legkevUtas != null)
{
    Console.WriteLine($"Legkevesebb utas: {legkevUtas.JaratSzam} - {legkevUtas.Legitarsasag} ({legkevUtas.UtasokSzama} fő)");
}

var azonositos = jaratok.First(j => j.JaratSzam == "AF-807");
if (azonositos != null)
{
    Console.WriteLine($"AF-807 járatszámú járat: {azonositos.Legitarsasag} - {azonositos.Celallomas} ({azonositos.UtasokSzama} fő)");
}

var kesoWizzAir = jaratok.First(j => j.Legitarsasag == "WizzAir" && !j.Pontos);
if (kesoWizzAir != null)
{
    Console.WriteLine($"Első késett WizzAir járat: {kesoWizzAir.JaratSzam} ({kesoWizzAir.Celallomas})");
}

Console.WriteLine("\n5. Logikai vizsgálatok:");
string ketszazFos = jaratok.Exists(j => j.UtasokSzama >= 200) ? "Igen" : "Nem";
string mindOtszazKmFelett = jaratok.All(j => j.TavolsagKm > 500) ? "Igen" : "Nem";
string szerepelBecs = jaratok.Exists(j => j.Celallomas == "Bécs") ? "Szerepel" : "Nem szerepel";

Console.WriteLine($"Van legalább 200 fős járat: {ketszazFos}");
Console.WriteLine($"Minden járat 500 km feletti: {mindOtszazKmFelett}");
Console.WriteLine($"Szerepel Bécs a célállomások között: {szerepelBecs}");

Console.WriteLine("\n6. Légitársaságonkénti összesítés:");
foreach (var tars in jaratok.Select(j => j.Legitarsasag).Distinct())
{
    var tarsInfo = jaratok.Where(j => j.Legitarsasag == tars);
    Console.WriteLine($"- {tars}: {tarsInfo.Count()} db járat | Összes utas: {tarsInfo.Sum(j => j.UtasokSzama)} fő");
}

try
{
    var formazott = jaratok
        .Where(j => j.Pontos)
        .OrderBy(j => j.Celallomas)
        .Select(j => $"{j.JaratSzam};{j.Legitarsasag}{j.Celallomas};{j.TavolsagKm};{j.JegyArEur}");

    File.WriteAllLines("pontos_jaratok.txt", formazott);

    Console.WriteLine("\nA pontos_jaratok.txt fájl sikeresen elkészült.");
}
catch (Exception exc)
{
    Console.WriteLine(exc);
}