using BenchmarkDotNet.Attributes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SakuraWeb.Controllers;
using SakuraWeb.Data;
using SakuraWeb.Models;

[MemoryDiagnoser]
public class PreporukaBenchmark
{
    private DbContextOptions<ApplicationDbContext> _options = null!;
    private List<int> _odgovorIds = null!;

    [GlobalSetup]
    public void Setup()
    {
        var databaseName = $"PreporukaBenchmark_{Guid.NewGuid()}";
        _options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;
        _odgovorIds = new List<int> { 1, 2, 3, 4 };

        using var context = new ApplicationDbContext(_options);
        context.odgovori.AddRange(
            new Odgovor { id = 1, poeni = 1 },
            new Odgovor { id = 2, poeni = 2 },
            new Odgovor { id = 3, poeni = 3 },
            new Odgovor { id = 4, poeni = 1 });
        context.proizvodi.AddRange(
            new Proizvod
            {
                id = 1,
                naziv = "Benchmark Šampon",
                cijena = 10,
                volumen = 250,
                poeniPr = 7,
                kategorija = KategorijaProizvoda.Šampon
            },
            new Proizvod
            {
                id = 2,
                naziv = "Benchmark Regenerator",
                cijena = 10,
                volumen = 250,
                poeniPr = 7,
                kategorija = KategorijaProizvoda.Regenerator
            },
            new Proizvod
            {
                id = 3,
                naziv = "Benchmark Ulje",
                cijena = 10,
                volumen = 100,
                poeniPr = 7,
                kategorija = KategorijaProizvoda.Ulje
            });
        context.SaveChanges();
    }

    [Benchmark(Baseline = true)]
    public async Task<IActionResult> PreporukaBaseline()
    {
        await using var context = new ApplicationDbContext(_options);
        var controller = new AnketaController(context);

        return await controller.Preporuka(_odgovorIds);
    }

    [Benchmark]
    public async Task<IActionResult> Preporuka1()
    {
        for (var i = 0; i < _odgovorIds.Count; i++)
        {
            if (_odgovorIds[i] <= 0)
            {
                return new BadRequestObjectResult("Odabrani odgovori nisu ispravni.");
            }
        }

        await using var context = new ApplicationDbContext(_options);
        var odgovori = await context.odgovori
            .Where(odgovor => _odgovorIds.Contains(odgovor.id))
            .AsNoTracking()
            .ToListAsync();

        long ukupnoBodova = 0;
        foreach (var odgovor in odgovori)
        {
            ukupnoBodova += odgovor.poeni;
        }

        var proizvodi = await context.proizvodi
            .AsNoTracking()
            .ToListAsync();
        Proizvod? sampon = null;
        Proizvod? regenerator = null;
        Proizvod? maskaUlje = null;

        var najmanjaRazlikaSampon = long.MaxValue;
        var najmanjaRazlikaRegenerator = long.MaxValue;
        var najmanjaRazlikaMaskaUlje = long.MaxValue;

        foreach (var proizvod in proizvodi)
        {
            var razlika = Math.Abs((long)proizvod.poeniPr - ukupnoBodova);

            if (proizvod.kategorija == KategorijaProizvoda.Šampon)
            {
                if (razlika < najmanjaRazlikaSampon)
                {
                    sampon = proizvod;
                    najmanjaRazlikaSampon = razlika;
                }
            }
            else if (proizvod.kategorija == KategorijaProizvoda.Regenerator)
            {
                if (razlika < najmanjaRazlikaRegenerator)
                {
                    regenerator = proizvod;
                    najmanjaRazlikaRegenerator = razlika;
                }
            }
            else if (proizvod.kategorija == KategorijaProizvoda.Maska ||
                     proizvod.kategorija == KategorijaProizvoda.Ulje)
            {
                if (razlika < najmanjaRazlikaMaskaUlje)
                {
                    maskaUlje = proizvod;
                    najmanjaRazlikaMaskaUlje = razlika;
                }
            }
        }

        var preporuke = new List<object?>
        {
            sampon == null ? null : new { id = sampon.id, naziv = sampon.naziv, slika = sampon.slikaPutanja },
            regenerator == null ? null : new { id = regenerator.id, naziv = regenerator.naziv, slika = regenerator.slikaPutanja },
            maskaUlje == null ? null : new { id = maskaUlje.id, naziv = maskaUlje.naziv, slika = maskaUlje.slikaPutanja }
        }.Where(preporuka => preporuka != null);

        return new JsonResult(preporuke);
    }
}
