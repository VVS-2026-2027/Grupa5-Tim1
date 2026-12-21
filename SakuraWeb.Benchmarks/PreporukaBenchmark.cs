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
        _odgovorIds = Enumerable.Range(1, 100).ToList();

        using var context = new ApplicationDbContext(_options);
        context.odgovori.AddRange(
            Enumerable.Range(1, 100)
                .Select(id => new Odgovor { id = id, poeni = 1 }));
        context.proizvodi.AddRange(
            new Proizvod
            {
                id = 1,
                naziv = "Benchmark Šampon",
                cijena = 10,
                volumen = 250,
                poeniPr = 100,
                kategorija = KategorijaProizvoda.Šampon
            },
            new Proizvod
            {
                id = 2,
                naziv = "Benchmark Regenerator",
                cijena = 10,
                volumen = 250,
                poeniPr = 100,
                kategorija = KategorijaProizvoda.Regenerator
            },
            new Proizvod
            {
                id = 3,
                naziv = "Benchmark Ulje",
                cijena = 10,
                volumen = 100,
                poeniPr = 100,
                kategorija = KategorijaProizvoda.Ulje
            });
        context.proizvodi.AddRange(
            Enumerable.Range(4, 100)
                .Select(id => new Proizvod
                {
                    id = id,
                    naziv = $"Nepreporučivi proizvod {id}",
                    cijena = 10,
                    volumen = 100,
                    poeniPr = 50,
                    kategorija = (KategorijaProizvoda)99
                }));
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
        await using var context = new ApplicationDbContext(_options);
        var controller = new AnketaController(context);

        return await controller.Preporuka1(_odgovorIds);
    }

    [Benchmark]
    public async Task<IActionResult> Preporuka2()
    {
        await using var context = new ApplicationDbContext(_options);
        var controller = new AnketaController(context);

        return await controller.Preporuka2(_odgovorIds);
    }

    [Benchmark]
    public async Task<IActionResult> Preporuka3()
    {
        await using var context = new ApplicationDbContext(_options);
        var controller = new AnketaController(context);

        return await controller.Preporuka3(_odgovorIds);
    }
}
