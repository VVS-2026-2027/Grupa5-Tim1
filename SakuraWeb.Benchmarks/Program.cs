using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SakuraWeb.Data;   
using SakuraWeb.Models;

BenchmarkSwitcher.FromAssembly(typeof(PreporukaBenchmark).Assembly).Run(args);

[MemoryDiagnoser]
public class ZauzetiTerminiBenchmark
{
    private ApplicationDbContext _context = null!; 
    private readonly DateTime _datum = new(2026, 11, 16);

    [Params(10, 100, 1000)]
    public int BrojRezervacija { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: $"BenchmarkDb_{BrojRezervacija}")
            .Options;

        _context = new ApplicationDbContext(options);

        var usluge = new[]
        {
            new Usluga { id = 1, naziv = "Šišanje", opis = "Opis", cijena = 10, trajanje = 30 },
            new Usluga { id = 2, naziv = "Feniranje", opis = "Opis", cijena = 15, trajanje = 45 },
            new Usluga { id = 3, naziv = "Farbanje", opis = "Opis", cijena = 35, trajanje = 60 }
        };
        _context.usluge.AddRange(usluge);

        var random = new Random(42); 
        for (int i = 1; i <= BrojRezervacija; i++)
        {
            var usluga = usluge[i % usluge.Length];
            var sat = 8 + (i % 10); 
            var minuta = (i % 2) * 30;

            _context.rezervacije.Add(new Rezervacija
            {
                id = i,
                datumRezervacije = _datum,
                vrijemeTermina = _datum.AddHours(sat).AddMinutes(minuta),
                uslugaId = usluga.id,
                usluga = usluga,
                frizerId = $"frizer-{(i % 3) + 1}",
                klijentId = $"klijent-{i}",
                otkazana = false
            });
        }

        _context.SaveChanges();
        _context.ChangeTracker.Clear();
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        _context.Dispose();
    }

    [Benchmark(Baseline = true)]
    public async Task<IActionResult> PocetnaVerzija()
    {
        var pocetakDana = _datum.Date;
        var krajDana = pocetakDana.AddDays(1);

        var rezervacije = await _context.rezervacije
            .Where(r =>
                !r.otkazana &&
                r.datumRezervacije >= pocetakDana &&
                r.datumRezervacije < krajDana)
            .Include(r => r.usluga)
            .ToListAsync();

        var zauzeto = new HashSet<string>();

        foreach (var rez in rezervacije)
        {
            var brojTermina = (int)Math.Ceiling(rez.usluga.trajanje / 30.0);
            for (var i = 0; i < brojTermina; i++)
            {
                var vrijeme = rez.vrijemeTermina.TimeOfDay.Add(TimeSpan.FromMinutes(30 * i));
                zauzeto.Add(vrijeme.ToString(@"hh\:mm"));
            }
        }

        return new JsonResult(zauzeto);
    }

    [Benchmark]
    public async Task<IActionResult> TuningJedan()
    {
        var pocetakDana = _datum.Date;
        var krajDana = pocetakDana.AddDays(1);

        var rezervacije = await _context.rezervacije
            .Where(r =>
                !r.otkazana &&
                r.datumRezervacije >= pocetakDana &&
                r.datumRezervacije < krajDana)
            .Select(r => new
            {
                r.vrijemeTermina,
                TrajanjeUsluge = r.usluga.trajanje
            })
            .ToListAsync();

        var zauzeto = new HashSet<string>();

        foreach (var rez in rezervacije)
        {
            var brojTermina = (int)Math.Ceiling(rez.TrajanjeUsluge / 30.0);
            for (var i = 0; i < brojTermina; i++)
            {
                var vrijeme = rez.vrijemeTermina.TimeOfDay.Add(TimeSpan.FromMinutes(30 * i));
                zauzeto.Add(vrijeme.ToString(@"hh\:mm"));
            }
        }

        return new JsonResult(zauzeto);
    }

    [Benchmark]
    public async Task<IActionResult> TuningDva()
    {
        var pocetakDana = _datum.Date;
        var krajDana = pocetakDana.AddDays(1);

        var rezervacije = await _context.rezervacije
            .Where(r =>
                !r.otkazana &&
                r.datumRezervacije >= pocetakDana &&
                r.datumRezervacije < krajDana)
            .Select(r => new
            {
                r.vrijemeTermina,
                TrajanjeUsluge = r.usluga.trajanje
            })
            .ToListAsync();

        var zauzeto = new HashSet<TimeSpan>();

        foreach (var rez in rezervacije)
        {
            var brojTermina = (int)Math.Ceiling(rez.TrajanjeUsluge / 30.0);
            for (var i = 0; i < brojTermina; i++)
            {
                var vrijeme = rez.vrijemeTermina.TimeOfDay.Add(TimeSpan.FromMinutes(30 * i));
                zauzeto.Add(vrijeme);
            }
        }

        var zauzetiTermini = zauzeto
            .Select(vrijeme => vrijeme.ToString(@"hh\:mm"))
            .ToHashSet();

        return new JsonResult(zauzetiTermini);
    }

    [Benchmark]
    public async Task<IActionResult> TuningTri()
    {
        var pocetakDana = _datum.Date;
        var krajDana = pocetakDana.AddDays(1);

        var rezervacije = await _context.rezervacije
            .Where(r =>
                !r.otkazana &&
                r.datumRezervacije >= pocetakDana &&
                r.datumRezervacije < krajDana)
            .Select(r => new
            {
                r.vrijemeTermina,
                TrajanjeUsluge = r.usluga.trajanje
            })
            .ToListAsync();

        var zauzeto = new HashSet<TimeSpan>();
        var trajanjeTermina = TimeSpan.FromMinutes(30);

        foreach (var rez in rezervacije)
        {
            var brojTermina = (int)Math.Ceiling(rez.TrajanjeUsluge / 30.0);
            var vrijeme = rez.vrijemeTermina.TimeOfDay;

            for (var i = 0; i < brojTermina; i++, vrijeme = vrijeme.Add(trajanjeTermina))
            {
                zauzeto.Add(vrijeme);
            }
        }

        var zauzetiTermini = zauzeto
            .Select(vrijeme => vrijeme.ToString(@"hh\:mm"))
            .ToHashSet();

        return new JsonResult(zauzetiTermini);
    }
}