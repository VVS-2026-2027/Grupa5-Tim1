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
        var weakPasswords = Assert.IsType<List<string>>(field.GetValue(controller));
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

    // White-box: branch/decision case for Details; null id takes the NotFound return (outside Create coverage).
    [Fact]
    public async Task Details_ReturnsNotFoundForNullId()
    {
        await using var db = TestContext.Create();

        var controller = CreateController(db, CreateManager().Object);

        var result = await controller.Details(null);

        Assert.IsType<NotFoundResult>(result);
    }

    // White-box: branch/decision case for Details; an unknown id takes the user-not-found return (outside Create coverage).
    [Fact]
    public async Task Details_ReturnsNotFoundForUnknownUser()
    {
        await using var db = TestContext.Create();

        var controller = CreateController(db, CreateManager().Object);

        var result =
            await controller.Details("unknown");

        Assert.IsType<NotFoundResult>(result);
    }

    // White-box: branch/decision coverage; P1 invalid ModelState returns View before CreateAsync.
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

    // White-box: foreach/branch coverage; P2 each specified corpus password matches and exits early.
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

    // White-box: loop coverage; P3 has an empty LakeSifre list and CreateAsync returns no errors.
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

    // White-box: loop/branch coverage; P4 misses two passwords and processes one or two Identity errors.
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

    // White-box: branch/path coverage; P5 FindByIdAsync finds the new user, updates its hash, then assigns role.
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

    // White-box: branch/path coverage; P7 FindByIdAsync returns null, skips hash update, then assigns role.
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

    // White-box: branch/decision case for ResetPassword; an unknown id returns NotFound (outside Create coverage).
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