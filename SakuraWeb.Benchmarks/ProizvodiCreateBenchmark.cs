using BenchmarkDotNet.Attributes;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using SakuraWeb.Controllers;
using SakuraWeb.Data;
using SakuraWeb.Models;

// Mjerenje metode ProizvodiController.Create (POST).
// Slika se ne šalje (slika = null) kako disk I/O ne bi dominirao mjerenjem;
// mjeri se spremanje proizvoda i veza sa benefitima i sastojcima.
// Baza se briše nakon svake iteracije, pa ne raste tokom mjerenja.
[MemoryDiagnoser]
[InvocationCount(1000)]
public class ProizvodiCreateBenchmark
{
    private DbContextOptions<ApplicationDbContext> _options = null!;
    private IWebHostEnvironment _environment = null!;
    private int[] _benefitIds = null!;
    private int[] _sastojakIds = null!;

    [GlobalSetup]
    public void Setup()
    {
        _options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase($"ProizvodiCreateBenchmark_{Guid.NewGuid()}")
            .Options;

        _environment = new BenchmarkWebHostEnvironment();
        _benefitIds = new[] { 1, 2, 3, 4, 5, 6 };
        _sastojakIds = new[] { 1, 2, 3, 4 };
    }

    [IterationCleanup]
    public void Cleanup()
    {
        using var context = new ApplicationDbContext(_options);
        context.Database.EnsureDeleted();
    }

    private static Proizvod NoviProizvod() => new()
    {
        naziv = "Benchmark Šampon",
        cijena = 15,
        volumen = 250,
        kategorija = KategorijaProizvoda.Šampon,
        poeniPr = 4
    };

    [Benchmark(Baseline = true)]
    public async Task<IActionResult> CreateBaseline()
    {
        await using var context = new ApplicationDbContext(_options);
        var controller = new ProizvodiController(context, _environment);

        return await controller.Create(
            NoviProizvod(),
            null,
            _benefitIds,
            _sastojakIds);
    }

    [Benchmark]
    public async Task<IActionResult> Create1()
    {
        await using var context = new ApplicationDbContext(_options);
        var controller = new ProizvodiController(context, _environment);

        return await controller.Create1(
            NoviProizvod(),
            null,
            _benefitIds,
            _sastojakIds);
    }

    [Benchmark]
    public async Task<IActionResult> Create2()
    {
        await using var context = new ApplicationDbContext(_options);
        var controller = new ProizvodiController(context, _environment);

        return await controller.Create2(
            NoviProizvod(),
            null,
            _benefitIds,
            _sastojakIds);
    }

    [Benchmark]
    public async Task<IActionResult> Create3()
    {
        await using var context = new ApplicationDbContext(_options);
        var controller = new ProizvodiController(context, _environment);

        return await controller.Create3(
            NoviProizvod(),
            null,
            _benefitIds,
            _sastojakIds);
    }

    private sealed class BenchmarkWebHostEnvironment : IWebHostEnvironment
    {
        public string WebRootPath { get; set; } = Path.GetTempPath();
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
        public string ApplicationName { get; set; } = "SakuraWeb.Benchmarks";
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
        public string ContentRootPath { get; set; } = Path.GetTempPath();
        public string EnvironmentName { get; set; } = "Benchmark";
    }
}
