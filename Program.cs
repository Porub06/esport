using esport;

List<Jatekos> jatekosok = new List<Jatekos>();

foreach (string sor in File.ReadAllLines("jatekosok.txt").Skip(1))
{
    string[] adatok = sor.Split('|');
    string azonosito = adatok[0];
    string jatekosnev = adatok[1];
    string csapat = adatok[2];
    string jatek = adatok[3];
    int pontszam = int.Parse(adatok[4]);
    int gyozelmek = int.Parse(adatok[5]);
    bool aktiv = adatok[6] == "true";

    Jatekos jatekos = new Jatekos(azonosito, jatekosnev, csapat, jatek, pontszam, gyozelmek, aktiv);
    jatekosok.Add(jatekos);
}

int aktivJatekosokSzama = jatekosok.Where(j => j.Aktiv && j.Pontszam >= 2500).Count();

Console.WriteLine("1. Szűrés és egyedi értékek");
Console.WriteLine($"Aktív, legalább 2500 pontos játékok: {aktivJatekosokSzama}");

List<string> egyediJatek = jatekosok.Select(j => j.Jatek).Distinct().ToList();

Console.WriteLine($"Egyedi játékok: {string.Join(", ", egyediJatek)}");
var top3Jatekosok = jatekosok.OrderByDescending(j => j.Pontszam).Take(3).ToList();
foreach (var jatekos in top3Jatekosok)
{
    Console.WriteLine(jatekos);
}