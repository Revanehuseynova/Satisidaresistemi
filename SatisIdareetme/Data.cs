using System.Text.Json;
namespace SatisIdareetme;

public class Mehsul
{
    public string Ad { get; set; }
    public decimal Qiymet { get; set; }
    public int Say { get; set; }
    public override string ToString() => $"{Ad}  ({Qiymet:0.00} ₼)";
}

public class Satis
{
    public DateTime Tarix { get; set; }
    public string Musteri { get; set; }
    public string Mehsul { get; set; }
    public int Say { get; set; }
    public decimal Mebleg { get; set; }
}

public class Baza
{
    public List<Mehsul> Mehsullar { get; set; } = new();
    public List<Satis> Satislar { get; set; } = new();

    static string Fayl => Path.Combine(AppContext.BaseDirectory, "baza.json");

    public static Baza Yukle()
    {
        if (File.Exists(Fayl))
            return JsonSerializer.Deserialize<Baza>(File.ReadAllText(Fayl));

        var b = new Baza();
        b.Mehsullar.Add(new Mehsul { Ad = "Klaviatura", Qiymet = 35m, Say = 40 });
        b.Mehsullar.Add(new Mehsul { Ad = "Monitor", Qiymet = 260m, Say = 8 });
        b.Mehsullar.Add(new Mehsul { Ad = "Kompüter siçanı", Qiymet = 18m, Say = 60 });
        return b;
    }

    public void Saxla() => File.WriteAllText(Fayl, JsonSerializer.Serialize(this));
}
