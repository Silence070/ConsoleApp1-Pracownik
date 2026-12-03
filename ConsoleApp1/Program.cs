using System.Text.Json;

string sciezkaPliku = "uczen.json";

var uczen = new Uczen
{
    Imie = "Leon",
    Nazwisko = "Szymański",
    Wiek = 16,
    Miasto = "Słupsk"
};


var opcje = new JsonSerializerOptions { WriteIndented = true };

string jsonZapis = JsonSerializer.Serialize(uczen, opcje);
File.WriteAllText(sciezkaPliku, jsonZapis);


if (File.Exists(sciezkaPliku))
{
    string jsonOdczyt = File.ReadAllText(sciezkaPliku);
    Uczen? odczytanyUczen = JsonSerializer.Deserialize<Uczen>(jsonOdczyt);

    if (odczytanyUczen != null)
    {
        Console.WriteLine($"Odczytano: {odczytanyUczen.Imie} {odczytanyUczen.Nazwisko}, {odczytanyUczen.Wiek} lat ({odczytanyUczen.Miasto})");
    }
}


string sciezkaListy = "uczniowie.json";

var uczniowie = new List<Uczen>
{
    new() { Imie = "Anna", Nazwisko = "Kamińska", Wiek = 17, Miasto = "Gdynia" },
    new() { Imie = "Marek", Nazwisko = "Zieliński", Wiek = 15, Miasto = "Ustka" }
};

File.WriteAllText(sciezkaListy, JsonSerializer.Serialize(uczniowie, opcje));

if (File.Exists(sciezkaListy))
{
    var odczytaniUczniowie = JsonSerializer.Deserialize<List<Uczen>>(File.ReadAllText(sciezkaListy));
    foreach (var u in odczytaniUczniowie ?? [])
    {
        Console.WriteLine($"Z listy: {u.Imie} {u.Nazwisko}");
    }
}

