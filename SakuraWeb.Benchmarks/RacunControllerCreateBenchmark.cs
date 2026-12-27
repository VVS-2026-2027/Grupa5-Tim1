using BenchmarkDotNet.Attributes;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using SakuraWeb.Controllers;
using SakuraWeb.Data;
using SakuraWeb.Models;
using System.Reflection;

[MemoryDiagnoser]
public class RacunControllerCreateBenchmark
{
    private ApplicationDbContext _context = null!;
    private Mock<UserManager<Korisnik>> _manager = null!;
    private RacunController _controller = null!;
    private Korisnik _user = null!;
    private string _originalWorkingDirectory = null!;
    private string _scratchDirectory = null!;

    [GlobalSetup]
    public void Setup()
    {
        var sourcePasswordFile = FindPasswordListSource();
        _originalWorkingDirectory = Directory.GetCurrentDirectory();
        _scratchDirectory = Path.Combine(
            Path.GetTempPath(),
            "RacunControllerCreateBenchmark",
            Guid.NewGuid().ToString("N"));
        var workDirectory = Path.Combine(_scratchDirectory, "work");
        var propertiesDirectory = Path.Combine(_scratchDirectory, "Properties");
        Directory.CreateDirectory(workDirectory);
        Directory.CreateDirectory(propertiesDirectory);
        File.Copy(
            sourcePasswordFile,
            Path.Combine(propertiesDirectory, "Pwdb_top-100000.txt"),
            overwrite: true);
        Directory.SetCurrentDirectory(workDirectory);

        const string benchmarkPassword = "__benchmark_not_in_corpus__";
        if (File.ReadLines(sourcePasswordFile)
            .Contains(benchmarkPassword, StringComparer.Ordinal))
        {
            throw new InvalidOperationException("Benchmark password unexpectedly exists in the weak-password corpus.");
        }

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase($"RacunCreateBenchmark_{Guid.NewGuid():N}")
            .Options;
        _context = new ApplicationDbContext(options);

        _manager = new Mock<UserManager<Korisnik>>(
            Mock.Of<IUserStore<Korisnik>>(),
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            null);
        _manager
            .Setup(item => item.CreateAsync(It.IsAny<Korisnik>(), It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Success);
        _manager
            .Setup(item => item.FindByIdAsync(It.IsAny<string>()))
            .ReturnsAsync((Korisnik?)null);
        _manager
            .Setup(item => item.AddToRoleAsync(It.IsAny<Korisnik>(), It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Success);

        _controller = new RacunController(_context, _manager.Object, Mock.Of<IEmailSender>());
        _user = new Korisnik
        {
            korisnickoIme = "benchmark-user",
            emailAdresa = "benchmark@example.test",
            lozinka = benchmarkPassword,
            ulogaKorisnika = Uloga.Frizer
        };
    }

    [Benchmark(Baseline = true)]
    public Task<IActionResult> Create_ListLinearLookup()
    {
        return _controller.Create(_user);
    }

    [Benchmark]
    public Task<IActionResult> Create1_HashSetLookup()
    {
        return _controller.Create1(_user);
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        _context.Dispose();
        Directory.SetCurrentDirectory(_originalWorkingDirectory);
        if (Directory.Exists(_scratchDirectory))
        {
            Directory.Delete(_scratchDirectory, recursive: true);
        }
    }

    private static string FindPasswordListSource()
    {
        DirectoryInfo? directory = new(Path.GetDirectoryName(typeof(RacunController).Assembly.Location)!);
        while (directory is not null)
        {
            var candidates = new[]
            {
                Path.Combine(directory.FullName, "Properties", "Pwdb_top-100000.txt"),
                Path.Combine(directory.FullName, "SakuraWeb", "Properties", "Pwdb_top-100000.txt")
            };

            foreach (var candidate in candidates)
            {
                if (File.Exists(candidate))
                {
                    return candidate;
                }
            }

            directory = directory.Parent;
        }

        throw new FileNotFoundException("Could not locate SakuraWeb/Properties/Pwdb_top-100000.txt.");
    }
}

[MemoryDiagnoser]
public class RacunControllerLazyEvaluationBenchmark
{
    private ApplicationDbContext _context = null!;
    private Mock<UserManager<Korisnik>> _manager = null!;
    private IEmailSender _emailSender = null!;
    private Korisnik _user = null!;
    private string _originalWorkingDirectory = null!;
    private string _scratchDirectory = null!;

    [GlobalSetup]
    public void Setup()
    {
        var sourcePasswordFile = FindPasswordListSource();
        _originalWorkingDirectory = Directory.GetCurrentDirectory();
        _scratchDirectory = Path.Combine(
            Path.GetTempPath(),
            "RacunControllerLazyBenchmark",
            Guid.NewGuid().ToString("N"));
        var workDirectory = Path.Combine(_scratchDirectory, "work");
        var propertiesDirectory = Path.Combine(_scratchDirectory, "Properties");
        Directory.CreateDirectory(workDirectory);
        Directory.CreateDirectory(propertiesDirectory);
        File.Copy(
            sourcePasswordFile,
            Path.Combine(propertiesDirectory, "Pwdb_top-100000.txt"),
            overwrite: true);
        Directory.SetCurrentDirectory(workDirectory);

        const string benchmarkPassword = "__benchmark_not_in_corpus__";
        if (File.ReadLines(sourcePasswordFile)
            .Contains(benchmarkPassword, StringComparer.Ordinal))
        {
            throw new InvalidOperationException("Benchmark password unexpectedly exists in the weak-password corpus.");
        }

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase($"RacunControllerLazyBenchmark_{Guid.NewGuid():N}")
            .Options;
        _context = new ApplicationDbContext(options);

        _manager = new Mock<UserManager<Korisnik>>(
            Mock.Of<IUserStore<Korisnik>>(),
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            null);
        _manager
            .Setup(item => item.CreateAsync(It.IsAny<Korisnik>(), It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Success);
        _manager
            .Setup(item => item.FindByIdAsync(It.IsAny<string>()))
            .ReturnsAsync((Korisnik?)null);
        _manager
            .Setup(item => item.AddToRoleAsync(It.IsAny<Korisnik>(), It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Success);
        _emailSender = Mock.Of<IEmailSender>();

        _user = new Korisnik
        {
            korisnickoIme = "benchmark-user",
            emailAdresa = "benchmark@example.test",
            lozinka = benchmarkPassword,
            ulogaKorisnika = Uloga.Frizer
        };
    }

    [Benchmark(Baseline = true)]
    public async Task<IActionResult> Create1_PerControllerLazySet()
    {
        var controller = new RacunController(_context, _manager.Object, _emailSender);
        return await controller.Create1(_user);
    }

    [Benchmark]
    public async Task<IActionResult> Create2_ProcessLazySet()
    {
        var controller = new RacunController(_context, _manager.Object, _emailSender);
        return await controller.Create2(_user);
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        _context.Dispose();
        Directory.SetCurrentDirectory(_originalWorkingDirectory);
        if (Directory.Exists(_scratchDirectory))
        {
            Directory.Delete(_scratchDirectory, recursive: true);
        }
    }

    private static string FindPasswordListSource()
    {
        DirectoryInfo? directory = new(Path.GetDirectoryName(typeof(RacunController).Assembly.Location)!);
        while (directory is not null)
        {
            var candidates = new[]
            {
                Path.Combine(directory.FullName, "Properties", "Pwdb_top-100000.txt"),
                Path.Combine(directory.FullName, "SakuraWeb", "Properties", "Pwdb_top-100000.txt")
            };

            foreach (var candidate in candidates)
            {
                if (File.Exists(candidate))
                {
                    return candidate;
                }
            }

            directory = directory.Parent;
        }

        throw new FileNotFoundException("Could not locate SakuraWeb/Properties/Pwdb_top-100000.txt.");
    }
}

[MemoryDiagnoser]
public class RacunControllerLoaderBenchmark
{
    private Func<string, HashSet<string>> _loadViaListThenSet = null!;
    private Func<string, HashSet<string>> _loadDirectlyIntoSet = null!;
    private string _passwordFile = null!;
    private string _scratchDirectory = null!;

    [GlobalSetup]
    public void Setup()
    {
        var sourcePasswordFile = FindPasswordListSource();
        _scratchDirectory = Path.Combine(
            Path.GetTempPath(),
            "RacunControllerLoaderBenchmark",
            Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_scratchDirectory);
        _passwordFile = Path.Combine(_scratchDirectory, "Pwdb_top-100000.txt");
        File.Copy(sourcePasswordFile, _passwordFile, overwrite: true);

        var listThenSetMethod = typeof(RacunController).GetMethod(
            "InitLakeSifre2",
            BindingFlags.Static | BindingFlags.NonPublic)
            ?? throw new MissingMethodException(nameof(RacunController), "InitLakeSifre2");
        var directSetMethod = typeof(RacunController).GetMethod(
            "InitLakeSifre3",
            BindingFlags.Static | BindingFlags.NonPublic)
            ?? throw new MissingMethodException(nameof(RacunController), "InitLakeSifre3");

        _loadViaListThenSet = (Func<string, HashSet<string>>)listThenSetMethod.CreateDelegate(
            typeof(Func<string, HashSet<string>>));
        _loadDirectlyIntoSet = (Func<string, HashSet<string>>)directSetMethod.CreateDelegate(
            typeof(Func<string, HashSet<string>>));
    }

    [Benchmark(Baseline = true)]
    public HashSet<string> LoadListThenBuildHashSet()
    {
        return _loadViaListThenSet(_passwordFile);
    }

    [Benchmark]
    public HashSet<string> LoadDirectlyIntoPreSizedHashSet()
    {
        return _loadDirectlyIntoSet(_passwordFile);
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        if (Directory.Exists(_scratchDirectory))
        {
            Directory.Delete(_scratchDirectory, recursive: true);
        }
    }

    private static string FindPasswordListSource()
    {
        DirectoryInfo? directory = new(Path.GetDirectoryName(typeof(RacunController).Assembly.Location)!);
        while (directory is not null)
        {
            var candidates = new[]
            {
                Path.Combine(directory.FullName, "Properties", "Pwdb_top-100000.txt"),
                Path.Combine(directory.FullName, "SakuraWeb", "Properties", "Pwdb_top-100000.txt")
            };

            foreach (var candidate in candidates)
            {
                if (File.Exists(candidate))
                {
                    return candidate;
                }
            }

            directory = directory.Parent;
        }

        throw new FileNotFoundException("Could not locate SakuraWeb/Properties/Pwdb_top-100000.txt.");
    }
}
