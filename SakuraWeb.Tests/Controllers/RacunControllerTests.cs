using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SakuraWeb.Data;
using SakuraWeb.Controllers;
using SakuraWeb.Models;
using SakuraWeb.Tests.Helpers;
using System.Reflection;

namespace SakuraWeb.Tests.Controllers;

public class RacunControllerTests
{
    private static Mock<UserManager<Korisnik>> CreateManager()
    {
        return new Mock<UserManager<Korisnik>>(
            Mock.Of<IUserStore<Korisnik>>(),
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            null);
    }

    private static readonly object PasswordFileLock = new();

    private static RacunController CreateController(
        ApplicationDbContext db,
        UserManager<Korisnik> manager)
    {
        lock (PasswordFileLock)
        {
            var passwordFile = Path.GetFullPath(
                Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "..",
                    "Properties",
                    "Pwdb_top-100000.txt"));
            var sourcePasswordFile = FindPasswordListSource();

            Directory.CreateDirectory(Path.GetDirectoryName(passwordFile)!);
            if (!File.Exists(passwordFile) ||
                new FileInfo(passwordFile).Length != new FileInfo(sourcePasswordFile).Length)
            {
                File.Copy(sourcePasswordFile, passwordFile, overwrite: true);
            }
        }

        return new RacunController(db, manager, Mock.Of<IEmailSender>());
    }

    private static string FindPasswordListSource()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var candidate = Path.Combine(
                directory.FullName,
                "SakuraWeb",
                "Properties",
                "Pwdb_top-100000.txt");

            if (File.Exists(candidate))
            {
                return candidate;
            }

            directory = directory.Parent;
        }

        throw new FileNotFoundException("Pwdb_top-100000.txt was not found in the repository.");
    }

    private static void SetWeakPasswords(
        RacunController controller,
        params string[] passwords)
    {
        var field = typeof(RacunController).GetField(
            "LakeSifre",
            BindingFlags.Instance | BindingFlags.NonPublic);

        Assert.NotNull(field);
        var loadedPasswords = field.GetValue(controller);
        var weakPasswords = loadedPasswords switch
        {
            List<string> list => list,
            Lazy<List<string>> lazy => lazy.Value,
            _ => throw new InvalidOperationException("LakeSifre nije inicijalizirana kao lista ili Lazy<List<string>>.")
        };
        weakPasswords.Clear();
        weakPasswords.AddRange(passwords);
    }

    private static Korisnik ValidUser(string password = "SakuraStrong!42") => new()
    {
        korisnickoIme = "frizer",
        emailAdresa = "frizer@test.com",
        lozinka = password,
        ulogaKorisnika = Uloga.Frizer
    };

    // White-box: lazy evaluation; konstruktor ne čita fajl dok se LakeSifre ne zatraži.
    [Fact]
    public void RacunControllerConstructor_DefersWeakPasswordLoading()
    {
        using var db = TestContext.Create();
        var controller = CreateController(db, CreateManager().Object);
        var field = typeof(RacunController).GetField(
            "LakeSifre",
            BindingFlags.Instance | BindingFlags.NonPublic);

        Assert.NotNull(field);
        var weakPasswords = Assert.IsType<Lazy<List<string>>>(field.GetValue(controller));
        Assert.False(weakPasswords.IsValueCreated);

        var lookupField = typeof(RacunController).GetField(
            "LakeSifreLookup1",
            BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.NotNull(lookupField);
        var weakPasswordLookup = Assert.IsType<Lazy<HashSet<string>>>(lookupField.GetValue(controller));
        Assert.False(weakPasswordLookup.IsValueCreated);
    }

    // White-box: slučaj grananja za Details; null id vraća NotFound (izvan pokrivenosti Create).
    [Fact]
    public async Task Details_ReturnsNotFoundForNullId()
    {
        await using var db = TestContext.Create();

        var controller = CreateController(db, CreateManager().Object);

        var result = await controller.Details(null);

        Assert.IsType<NotFoundResult>(result);
    }

    // White-box: slučaj grananja za Details; nepoznat id vraća NotFound (izvan pokrivenosti Create).
    [Fact]
    public async Task Details_ReturnsNotFoundForUnknownUser()
    {
        await using var db = TestContext.Create();

        var controller = CreateController(db, CreateManager().Object);

        var result =
            await controller.Details("unknown");

        Assert.IsType<NotFoundResult>(result);
    }

    // White-box: pokrivenost grananja/odluka; nevažeći ModelState vraća View prije CreateAsync.
    [Fact]
    public async Task Create_InvalidModel_ReturnsView()
    {
        await using var db = TestContext.Create();

        var manager = CreateManager();

        var controller = CreateController(db, manager.Object);

        controller.ModelState.AddModelError(
            "email",
            "Neispravan email");

        var result =
            await controller.Create(new Korisnik());

        Assert.IsType<ViewResult>(result);

        manager.Verify(
            item => item.CreateAsync(
                It.IsAny<Korisnik>(),
                It.IsAny<string>()),
            Times.Never);
    }

    // White-box: pokrivenost foreach/grananja; svaka navedena slaba šifra se prepoznaje i prekida obradu.
    [Theory]
    [InlineData("123456")]
    [InlineData("123456789")]
    [InlineData("freeze1")]
    public async Task Create_WeakPassword_ReturnsViewWithoutCreatingUser(string weakPassword)
    {
        await using var db = TestContext.Create();
        var manager = CreateManager();
        var controller = CreateController(db, manager.Object);
        var user = ValidUser(weakPassword);

        var result = await controller.Create(user);

        Assert.IsType<ViewResult>(result);
        Assert.Contains(
            controller.ModelState["lozinka"]!.Errors,
            error => error.ErrorMessage.Contains("jednostavna", StringComparison.OrdinalIgnoreCase));
        manager.Verify(
            item => item.CreateAsync(It.IsAny<Korisnik>(), It.IsAny<string>()),
            Times.Never);
    }

    // White-box: pokrivenost petlje; prazna LakeSifre lista dopušta nastavak, a CreateAsync vraća bez grešaka.
    [Fact]
    public async Task Create_IdentityCreationFailsWithoutErrors_ReturnsView()
    {
        await using var db = TestContext.Create();
        var manager = CreateManager();
        manager
            .Setup(item => item.CreateAsync(It.IsAny<Korisnik>(), It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Failed());

        var controller = CreateController(db, manager.Object);
        SetWeakPasswords(controller);

        var result = await controller.Create(ValidUser());

        Assert.IsType<ViewResult>(result);
        Assert.Equal(0, controller.ModelState.ErrorCount);
    }

    // White-box: pokrivenost petlje/grananja; šifre se ne podudaraju, pa se obrade jedna ili dvije Identity greške.
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public async Task Create_IdentityCreationFails_AddsEachErrorAndReturnsView(int errorCount)
    {
        await using var db = TestContext.Create();
        var manager = CreateManager();
        var identityErrors = Enumerable.Range(1, errorCount)
            .Select(index => new IdentityError { Description = $"Identity error {index}" })
            .ToArray();
        manager
            .Setup(item => item.CreateAsync(It.IsAny<Korisnik>(), It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Failed(identityErrors));

        var controller = CreateController(db, manager.Object);
        SetWeakPasswords(controller, "non-matching-1", "non-matching-2");

        var result = await controller.Create(ValidUser());

        Assert.IsType<ViewResult>(result);
        var actualErrors = controller.ModelState[string.Empty]!.Errors
            .Select(error => error.ErrorMessage)
            .ToArray();
        Assert.Equal(identityErrors.Select(error => error.Description), actualErrors);
    }

    // White-box: pokrivenost grane/puta; FindByIdAsync pronalazi korisnika, ažurira hash i dodjeljuje ulogu.
    [Fact]
    public async Task Create_ValidUserFoundAfterCreation_UpdatesHashAndAssignsRole()
    {
        await using var db = TestContext.Create();
        var manager = CreateManager();
        var user = ValidUser();
        user.Id = "created-user";
        var createdUser = new Korisnik
        {
            Id = user.Id,
            PasswordHash = "hashed-password"
        };

        manager
            .Setup(item => item.CreateAsync(It.IsAny<Korisnik>(), It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Success);
        manager
            .Setup(item => item.FindByIdAsync(user.Id))
            .ReturnsAsync(createdUser);
        manager
            .Setup(item => item.UpdateAsync(createdUser))
            .ReturnsAsync(IdentityResult.Success);
        manager
            .Setup(item => item.AddToRoleAsync(user, "Frizer"))
            .ReturnsAsync(IdentityResult.Success);

        var controller = CreateController(db, manager.Object);
        SetWeakPasswords(controller);

        var result = await controller.Create(user);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(RacunController.Index), redirect.ActionName);
        Assert.Equal("hashed-password", createdUser.lozinka);
        manager.Verify(item => item.UpdateAsync(createdUser), Times.Once);
        manager.Verify(item => item.AddToRoleAsync(user, "Frizer"), Times.Once);
    }

    // White-box: iteracija 2, Lazy<HashSet> se inicijalizira pri prvoj provjeri; slaba šifra se odbija.
    [Theory]
    [InlineData("123456")]
    [InlineData("123456789")]
    [InlineData("freeze1")]
    public async Task Create2_WeakPassword_ReturnsViewWithoutCreatingUser(string weakPassword)
    {
        await using var db = TestContext.Create();
        var manager = CreateManager();
        var controller = CreateController(db, manager.Object);

        var result = await controller.Create2(ValidUser(weakPassword));

        Assert.IsType<ViewResult>(result);
        Assert.Contains(
            controller.ModelState["lozinka"]!.Errors,
            error => error.ErrorMessage.Contains("jednostavna", StringComparison.OrdinalIgnoreCase));
        manager.Verify(
            item => item.CreateAsync(It.IsAny<Korisnik>(), It.IsAny<string>()),
            Times.Never);
    }

    // White-box: iteracija 2; promašaj u cache-u za važeću šifru nastavlja kreiranje i dodjelu uloge.
    [Fact]
    public async Task Create2_ValidUserNotFoundAfterCreation_AssignsRoleAndRedirects()
    {
        await using var db = TestContext.Create();
        var manager = CreateManager();
        manager
            .Setup(item => item.CreateAsync(It.IsAny<Korisnik>(), It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Success);
        manager
            .Setup(item => item.FindByIdAsync(It.IsAny<string>()))
            .ReturnsAsync((Korisnik?)null);
        manager
            .Setup(item => item.AddToRoleAsync(It.IsAny<Korisnik>(), It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Success);

        var controller = CreateController(db, manager.Object);
        var user = ValidUser("__Create2_benchmark_not_weak__");

        var result = await controller.Create2(user);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(RacunController.Index), redirect.ActionName);
        manager.Verify(item => item.CreateAsync(user, user.lozinka), Times.Once);
        manager.Verify(item => item.AddToRoleAsync(user, "Frizer"), Times.Once);
    }

    // White-box: iteracija 3, direktni učitavač prepoznaje svaku ciljanu slabu šifru bez posredne liste.
    [Theory]
    [InlineData("123456")]
    [InlineData("123456789")]
    [InlineData("freeze1")]
    public async Task Create3_WeakPassword_ReturnsViewWithoutCreatingUser(string weakPassword)
    {
        await using var db = TestContext.Create();
        var manager = CreateManager();
        var controller = CreateController(db, manager.Object);

        var result = await controller.Create3(ValidUser(weakPassword));

        Assert.IsType<ViewResult>(result);
        Assert.Contains(
            controller.ModelState["lozinka"]!.Errors,
            error => error.ErrorMessage.Contains("jednostavna", StringComparison.OrdinalIgnoreCase));
        manager.Verify(
            item => item.CreateAsync(It.IsAny<Korisnik>(), It.IsAny<string>()),
            Times.Never);

        var listField = typeof(RacunController).GetField(
            "LakeSifre",
            BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.NotNull(listField);
        var perControllerList = Assert.IsType<Lazy<List<string>>>(listField.GetValue(controller));
        Assert.False(perControllerList.IsValueCreated);
    }

    // White-box: iteracija 3, direktno učitan procesni HashSet dopušta važeću šifru.
    [Fact]
    public async Task Create3_ValidUserNotFoundAfterCreation_AssignsRoleAndRedirects()
    {
        await using var db = TestContext.Create();
        var manager = CreateManager();
        manager
            .Setup(item => item.CreateAsync(It.IsAny<Korisnik>(), It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Success);
        manager
            .Setup(item => item.FindByIdAsync(It.IsAny<string>()))
            .ReturnsAsync((Korisnik?)null);
        manager
            .Setup(item => item.AddToRoleAsync(It.IsAny<Korisnik>(), It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Success);

        var controller = CreateController(db, manager.Object);
        var user = ValidUser("__Create3_not_in_weak_corpus__");

        var result = await controller.Create3(user);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(RacunController.Index), redirect.ActionName);
        manager.Verify(item => item.CreateAsync(user, user.lozinka), Times.Once);
        manager.Verify(item => item.AddToRoleAsync(user, "Frizer"), Times.Once);
    }

    // White-box: pokrivenost grane/puta; FindByIdAsync vraća null, preskače ažuriranje hasha i dodjeljuje ulogu.
    [Fact]
    public async Task Create_ValidUserNotFoundAfterCreation_AssignsRoleAndRedirects()
    {
        await using var db = TestContext.Create();

        var manager = CreateManager();

        manager
            .Setup(item => item.CreateAsync(
                It.IsAny<Korisnik>(),
                It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Success);

        manager
            .Setup(item => item.FindByIdAsync(
                It.IsAny<string>()))
            .ReturnsAsync((Korisnik?)null);

        manager
            .Setup(item => item.AddToRoleAsync(
                It.IsAny<Korisnik>(),
                It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Success);

        var controller = CreateController(db, manager.Object);
        var user = ValidUser("Password1!");
        SetWeakPasswords(controller);

        var result = await controller.Create(user);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(RacunController.Index), redirect.ActionName);
        manager.Verify(
            item => item.AddToRoleAsync(user, "Frizer"),
            Times.Once);
    }

    // White-box: slučaj grananja za ResetPassword; nepoznat id vraća NotFound (izvan pokrivenosti Create).
    [Fact]
    public async Task ResetPassword_UnknownUser_ReturnsNotFound()
    {
        await using var db = TestContext.Create();

        var manager = CreateManager();

        manager
            .Setup(item => item.FindByIdAsync("missing"))
            .ReturnsAsync((Korisnik?)null);

        var controller = CreateController(db, manager.Object);

        var result =
            await controller.ResetPassword("missing");

        Assert.IsType<NotFoundResult>(result);
    }
}