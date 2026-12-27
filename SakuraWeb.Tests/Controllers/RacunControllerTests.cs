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

            if (!File.Exists(passwordFile))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(passwordFile)!);
                File.WriteAllText(passwordFile, string.Empty);
            }
        }

        return new RacunController(db, manager, Mock.Of<IEmailSender>());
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

    [Fact]
    public async Task Details_ReturnsNotFoundForNullId()
    {
        await using var db = TestContext.Create();

        var controller = CreateController(db, CreateManager().Object);

        var result = await controller.Details(null);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Details_ReturnsNotFoundForUnknownUser()
    {
        await using var db = TestContext.Create();

        var controller = CreateController(db, CreateManager().Object);

        var result =
            await controller.Details("unknown");

        Assert.IsType<NotFoundResult>(result);
    }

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

    [Fact]
    public async Task Create_WeakPassword_ReturnsViewWithoutCreatingUser()
    {
        await using var db = TestContext.Create();
        var manager = CreateManager();
        var controller = CreateController(db, manager.Object);
        var user = ValidUser("weak-password");
        SetWeakPasswords(controller, user.lozinka);

        var result = await controller.Create(user);

        Assert.IsType<ViewResult>(result);
        Assert.Contains(
            controller.ModelState["lozinka"]!.Errors,
            error => error.ErrorMessage.Contains("jednostavna", StringComparison.OrdinalIgnoreCase));
        manager.Verify(
            item => item.CreateAsync(It.IsAny<Korisnik>(), It.IsAny<string>()),
            Times.Never);
    }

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