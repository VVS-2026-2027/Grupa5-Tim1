using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SakuraWeb.Controllers;
using SakuraWeb.Models;
using SakuraWeb.Tests.Helpers;

namespace SakuraWeb.Tests.Controllers;

public class ProizvodiControllerTests
{
    private static ProizvodiController CreateController(
        SakuraWeb.Data.ApplicationDbContext db)
    {
        var environment = new Mock<IWebHostEnvironment>();

        environment
            .SetupGet(item => item.WebRootPath)
            .Returns(Path.GetTempPath());

        return new ProizvodiController(
            db,
            environment.Object);
    }

    [Theory]
    [InlineData(
        "CijenaUzlazno",
        new[] { 2, 1 })]
    [InlineData(
        "CijenaSilazno",
        new[] { 1, 2 })]
    [InlineData(
        "NazivUzlazno",
        new[] { 2, 1 })]
    [InlineData(
        "NazivSilazno",
        new[] { 1, 2 })]
    public async Task Index_SortsProducts(
        string sort,
        int[] expectedIds)
    {
        await using var db = TestContext.Create();

        db.proizvodi.AddRange(
            new Proizvod
            {
                id = 1,
                naziv = "Z",
                cijena = 20,
                volumen = 100
            },
            new Proizvod
            {
                id = 2,
                naziv = "A",
                cijena = 10,
                volumen = 100
            });

        await db.SaveChangesAsync();

        var controller = CreateController(db);

        var result = await controller.Index(sort, null);

        var view = Assert.IsType<ViewResult>(result);

        var model =
            Assert.IsAssignableFrom<List<Proizvod>>(view.Model);

        Assert.Equal(
            expectedIds,
            model.Select(item => item.id));
    }

    [Fact]
    public async Task Index_FiltersByCategory()
    {
        await using var db = TestContext.Create();

        db.proizvodi.AddRange(
            new Proizvod
            {
                id = 1,
                naziv = "Šampon",
                cijena = 1,
                volumen = 1,
                kategorija = KategorijaProizvoda.Šampon
            },
            new Proizvod
            {
                id = 2,
                naziv = "Regenerator",
                cijena = 1,
                volumen = 1,
                kategorija = KategorijaProizvoda.Regenerator
            });

        await db.SaveChangesAsync();

        var controller = CreateController(db);

        var result =
            await controller.Index(
                null,
                KategorijaProizvoda.Šampon);

        var view = Assert.IsType<ViewResult>(result);

        var model =
            Assert.IsAssignableFrom<List<Proizvod>>(view.Model);

        Assert.Single(model);
        Assert.Equal(1, model[0].id);
    }

    [Fact]
    public async Task Details_ReturnsNotFoundForNullId()
    {
        await using var db = TestContext.Create();

        var controller = CreateController(db);

        var result = await controller.Details(null);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Details_ReturnsNotFoundForUnknownId()
    {
        await using var db = TestContext.Create();

        var controller = CreateController(db);

        var result = await controller.Details(999);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Create_ValidProduct_SavesAndRedirects()
    {
        await using var db = TestContext.Create();

        var product = new Proizvod
        {
            naziv = "Šampon",
            cijena = 10,
            volumen = 250
        };

        var controller = CreateController(db);

        var result =
            await controller.Create(
                product,
                null,
                null,
                null);

        Assert.IsType<RedirectToActionResult>(result);
        Assert.Single(db.proizvodi);
    }

    [Fact]
    public async Task Edit_MismatchedId_ReturnsNotFound()
    {
        await using var db = TestContext.Create();

        var controller = CreateController(db);

        var product = new Proizvod
        {
            id = 2,
            naziv = "Test",
            cijena = 1,
            volumen = 1
        };

        var result =
            await controller.Edit(
                1,
                product,
                null,
                null,
                null);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task DeleteConfirmed_RemovesProduct()
    {
        await using var db = TestContext.Create();

        db.proizvodi.Add(
            new Proizvod
            {
                id = 1,
                naziv = "Test",
                cijena = 1,
                volumen = 1
            });

        await db.SaveChangesAsync();

        var controller = CreateController(db);

        var result =
            await controller.DeleteConfirmed(1);

        Assert.IsType<RedirectToActionResult>(result);
        Assert.Empty(db.proizvodi);
    }

    // =====================================================================
    // White-box testovi za ProizvodiController.Create (POST)
    // Čvorovi i putanje (P1–P9) odgovaraju kontrolnom grafu iz izvještaja
    // Dokumentacija/AdnanMuradbegovic.md.
    // =====================================================================

    private static ProizvodiController CreateControllerWithWebRoot(
        SakuraWeb.Data.ApplicationDbContext db,
        string webRootPath)
    {
        var environment = new Mock<IWebHostEnvironment>();

        environment
            .SetupGet(item => item.WebRootPath)
            .Returns(webRootPath);

        return new ProizvodiController(
            db,
            environment.Object);
    }

    private static string CreateTempWebRoot()
    {
        var path = Path.Combine(
            Path.GetTempPath(),
            "SakuraWebTests",
            Guid.NewGuid().ToString());

        Directory.CreateDirectory(path);

        return path;
    }

    private static IFormFile CreateImage(
        byte[] content,
        string fileName = "slika.png")
    {
        return new FormFile(
            new MemoryStream(content),
            0,
            content.Length,
            "slika",
            fileName);
    }

    private static Proizvod CreateValidProduct()
    {
        return new Proizvod
        {
            naziv = "Šampon za suhu kosu",
            cijena = 15,
            volumen = 250,
            kategorija = KategorijaProizvoda.Šampon,
            poeniPr = 4
        };
    }

    private static async Task SeedBenefitsAndIngredientsAsync(
        SakuraWeb.Data.ApplicationDbContext db)
    {
        db.benefiti.AddRange(
            new Benefit { id = 1, opis = "Sjajna kosa", URLSlike = "sjaj.svg" },
            new Benefit { id = 2, opis = "Jača kosu", URLSlike = "jaca.svg" });

        db.sastojci.AddRange(
            new Sastojak { id = 1, naziv = "Ceramidi", opis = "Opis", URLSlike = "c.png" },
            new Sastojak { id = 2, naziv = "Gluco peptid", opis = "Opis", URLSlike = "g.png" });

        await db.SaveChangesAsync();
    }

    // Branch coverage: odluka 1 (ModelState.IsValid) = NE
    // Putanja P1: 1 -> 13 -> 14
    [Fact]
    public async Task Create_InvalidModelState_ReturnsViewWithoutSaving()
    {
        await using var db = TestContext.Create();
        await SeedBenefitsAndIngredientsAsync(db);

        var controller = CreateController(db);
        controller.ModelState.AddModelError("naziv", "Naziv je obavezan.");

        var product = CreateValidProduct();

        var result =
            await controller.Create(
                product,
                CreateImage(new byte[] { 1, 2, 3 }),
                new[] { 1 },
                new[] { 1 });

        var view = Assert.IsType<ViewResult>(result);
        Assert.Same(product, view.Model);
        Assert.Equal(2, Assert.IsAssignableFrom<List<Benefit>>(view.ViewData["Benefiti"]).Count);
        Assert.Equal(2, Assert.IsAssignableFrom<List<Sastojak>>(view.ViewData["Sastojci"]).Count);
        Assert.Empty(db.proizvodi);
        Assert.Empty(db.proizvodiBenefiti);
        Assert.Empty(db.proizvodiSastojci);
    }

    // Branch / Condition / MCDC: slika == null (prvi uslov NE, kratki spoj)
    // Branch: benefitIds == null i sastojakIds == null
    // Putanja P2: 1 -> 2 -> 5 -> 6 -> 9 -> 12 -> 14
    [Fact]
    public async Task Create_NoImageAndNullIds_SavesProductWithoutLinks()
    {
        await using var db = TestContext.Create();

        var controller = CreateController(db);

        var result =
            await controller.Create(
                CreateValidProduct(),
                null,
                null,
                null);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(ProizvodiController.Index), redirect.ActionName);

        var saved = Assert.Single(db.proizvodi);
        Assert.Null(saved.slikaPutanja);
        Assert.Empty(db.proizvodiBenefiti);
        Assert.Empty(db.proizvodiSastojci);
    }

    // Condition / MCDC: slika != null = DA, slika.Length > 0 = NE
    // Putanja P3: 1 -> 2 -> 3 -> 5 -> 6 -> 9 -> 12 -> 14
    [Fact]
    public async Task Create_EmptyImage_SavesProductWithoutUpload()
    {
        await using var db = TestContext.Create();
        var webRoot = CreateTempWebRoot();

        try
        {
            var controller = CreateControllerWithWebRoot(db, webRoot);

            var result =
                await controller.Create(
                    CreateValidProduct(),
                    CreateImage(Array.Empty<byte>()),
                    null,
                    null);

            Assert.IsType<RedirectToActionResult>(result);

            var saved = Assert.Single(db.proizvodi);
            Assert.Null(saved.slikaPutanja);
            Assert.False(Directory.Exists(Path.Combine(webRoot, "img")));
        }
        finally
        {
            Directory.Delete(webRoot, true);
        }
    }

    // Condition / MCDC: slika != null = DA, slika.Length > 0 = DA
    // Data flow: uniqueFileName (def u čvoru 4) -> proizvod.slikaPutanja (use)
    // Putanja P4: 1 -> 2 -> 3 -> 4 -> 5 -> 6 -> 9 -> 12 -> 14
    [Fact]
    public async Task Create_ValidImage_UploadsFileAndSetsImagePath()
    {
        await using var db = TestContext.Create();
        var webRoot = CreateTempWebRoot();
        var content = new byte[] { 10, 20, 30, 40 };

        try
        {
            var controller = CreateControllerWithWebRoot(db, webRoot);

            var result =
                await controller.Create(
                    CreateValidProduct(),
                    CreateImage(content, "proizvod.jpg"),
                    null,
                    null);

            Assert.IsType<RedirectToActionResult>(result);

            var saved = Assert.Single(db.proizvodi);
            Assert.NotNull(saved.slikaPutanja);
            Assert.EndsWith(".jpg", saved.slikaPutanja);

            var filePath = Path.Combine(webRoot, "img", saved.slikaPutanja!);
            Assert.True(File.Exists(filePath));
            Assert.Equal(content, await File.ReadAllBytesAsync(filePath));
        }
        finally
        {
            Directory.Delete(webRoot, true);
        }
    }

    // Loop coverage: petlja benefita – 0 iteracija (benefitIds = [])
    // Putanja P5: 1 -> 2 -> 5 -> 6 -> 7 -> 9 -> 12 -> 14
    [Fact]
    public async Task Create_EmptyBenefitIds_SavesNoBenefitLinks()
    {
        await using var db = TestContext.Create();

        var controller = CreateController(db);

        var result =
            await controller.Create(
                CreateValidProduct(),
                null,
                Array.Empty<int>(),
                null);

        Assert.IsType<RedirectToActionResult>(result);
        Assert.Single(db.proizvodi);
        Assert.Empty(db.proizvodiBenefiti);
    }

    // Loop coverage: petlja benefita – 1 iteracija
    // Data flow: proizvod.id (def u čvoru 5, SaveChangesAsync) -> proizvodId (use u čvoru 8)
    // Putanja P6: 1 -> 2 -> 5 -> 6 -> 7 -> 8 -> 7 -> 9 -> 12 -> 14
    [Fact]
    public async Task Create_OneBenefitId_SavesOneBenefitLink()
    {
        await using var db = TestContext.Create();
        await SeedBenefitsAndIngredientsAsync(db);

        var controller = CreateController(db);

        var result =
            await controller.Create(
                CreateValidProduct(),
                null,
                new[] { 2 },
                null);

        Assert.IsType<RedirectToActionResult>(result);

        var saved = Assert.Single(db.proizvodi);
        var link = Assert.Single(db.proizvodiBenefiti);
        Assert.Equal(saved.id, link.proizvodId);
        Assert.Equal(2, link.benefitId);
        Assert.Empty(db.proizvodiSastojci);
    }

    // Loop coverage: petlja sastojaka – 0 iteracija (sastojakIds = [])
    // Putanja P7: 1 -> 2 -> 5 -> 6 -> 9 -> 10 -> 12 -> 14
    [Fact]
    public async Task Create_EmptySastojakIds_SavesNoIngredientLinks()
    {
        await using var db = TestContext.Create();

        var controller = CreateController(db);

        var result =
            await controller.Create(
                CreateValidProduct(),
                null,
                null,
                Array.Empty<int>());

        Assert.IsType<RedirectToActionResult>(result);
        Assert.Single(db.proizvodi);
        Assert.Empty(db.proizvodiSastojci);
    }

    // Loop coverage: petlja sastojaka – 1 iteracija
    // Data flow: proizvod.id (def u čvoru 5) -> proizvodId (use u čvoru 11)
    // Putanja P8: 1 -> 2 -> 5 -> 6 -> 9 -> 10 -> 11 -> 10 -> 12 -> 14
    [Fact]
    public async Task Create_OneSastojakId_SavesOneIngredientLink()
    {
        await using var db = TestContext.Create();
        await SeedBenefitsAndIngredientsAsync(db);

        var controller = CreateController(db);

        var result =
            await controller.Create(
                CreateValidProduct(),
                null,
                null,
                new[] { 1 });

        Assert.IsType<RedirectToActionResult>(result);

        var saved = Assert.Single(db.proizvodi);
        var link = Assert.Single(db.proizvodiSastojci);
        Assert.Equal(saved.id, link.proizvodId);
        Assert.Equal(1, link.sastojakId);
        Assert.Empty(db.proizvodiBenefiti);
    }

    // Statement + Branch coverage (sve DA grane), Loop coverage: više iteracija obje petlje
    // Data flow: uniqueFileName i proizvod.id kroz cijelu metodu
    // Putanja P9: 1 -> 2 -> 3 -> 4 -> 5 -> 6 -> 7 -> 8 -> 7 -> 8 -> 7 -> 9 -> 10 -> 11 -> 10 -> 11 -> 10 -> 12 -> 14
    [Fact]
    public async Task Create_ImageAndMultipleLinks_SavesEverything()
    {
        await using var db = TestContext.Create();
        await SeedBenefitsAndIngredientsAsync(db);
        var webRoot = CreateTempWebRoot();

        try
        {
            var controller = CreateControllerWithWebRoot(db, webRoot);

            var result =
                await controller.Create(
                    CreateValidProduct(),
                    CreateImage(new byte[] { 1, 2, 3 }),
                    new[] { 1, 2 },
                    new[] { 1, 2 });

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(ProizvodiController.Index), redirect.ActionName);

            var saved = Assert.Single(db.proizvodi);
            Assert.True(File.Exists(Path.Combine(webRoot, "img", saved.slikaPutanja!)));

            Assert.Equal(
                new[] { 1, 2 },
                db.proizvodiBenefiti
                    .Where(link => link.proizvodId == saved.id)
                    .Select(link => link.benefitId)
                    .OrderBy(id => id));

            Assert.Equal(
                new[] { 1, 2 },
                db.proizvodiSastojci
                    .Where(link => link.proizvodId == saved.id)
                    .Select(link => link.sastojakId)
                    .OrderBy(id => id));
        }
        finally
        {
            Directory.Delete(webRoot, true);
        }
    }

    // Refaktoring: guard clause - neispravan model vraća formu sa podacima iz PripremiPodatkeZaFormu
    [Fact]
    public async Task Create3_InvalidModelState_ReturnsViewWithoutSaving()
    {
        await using var db = TestContext.Create();
        await SeedBenefitsAndIngredientsAsync(db);

        var controller = CreateController(db);
        controller.ModelState.AddModelError("naziv", "Naziv je obavezan.");

        var product = CreateValidProduct();

        var result = await controller.Create3(product, null, new[] { 1 }, new[] { 1 });

        var view = Assert.IsType<ViewResult>(result);
        Assert.Same(product, view.Model);
        Assert.Equal(2, Assert.IsAssignableFrom<List<Benefit>>(view.ViewData["Benefiti"]).Count);
        Assert.Equal(2, Assert.IsAssignableFrom<List<Sastojak>>(view.ViewData["Sastojci"]).Count);
        Assert.Empty(db.proizvodi);
        Assert.Empty(db.proizvodiBenefiti);
        Assert.Empty(db.proizvodiSastojci);
    }

    // Refaktoring: izdvojene metode SacuvajSlikuAsync, DodajBenefite i DodajSastojke
    [Fact]
    public async Task Create3_ImageAndMultipleLinks_SavesEverythingThroughExtractedHelpers()
    {
        await using var db = TestContext.Create();
        await SeedBenefitsAndIngredientsAsync(db);
        var webRoot = CreateTempWebRoot();

        try
        {
            var controller = CreateControllerWithWebRoot(db, webRoot);

            var result =
                await controller.Create3(
                    CreateValidProduct(),
                    CreateImage(new byte[] { 1, 2, 3 }),
                    new[] { 1, 2 },
                    new[] { 1, 2 });

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(ProizvodiController.Index), redirect.ActionName);

            var saved = Assert.Single(db.proizvodi);
            Assert.True(File.Exists(Path.Combine(webRoot, "img", saved.slikaPutanja!)));

            Assert.Equal(
                new[] { 1, 2 },
                db.proizvodiBenefiti
                    .Where(link => link.proizvodId == saved.id)
                    .Select(link => link.benefitId)
                    .OrderBy(id => id));

            Assert.Equal(
                new[] { 1, 2 },
                db.proizvodiSastojci
                    .Where(link => link.proizvodId == saved.id)
                    .Select(link => link.sastojakId)
                    .OrderBy(id => id));
        }
        finally
        {
            Directory.Delete(webRoot, true);
        }
    }

    // Refaktoring: prazna slika i null ID-evi - pomoćne metode se ranije vraćaju bez izmjena
    [Fact]
    public async Task Create3_EmptyImageAndNullIds_SavesProductWithoutUploadOrLinks()
    {
        await using var db = TestContext.Create();
        var webRoot = CreateTempWebRoot();

        try
        {
            var controller = CreateControllerWithWebRoot(db, webRoot);

            var result = await controller.Create3(CreateValidProduct(), CreateImage(Array.Empty<byte>()), null, null);

            Assert.IsType<RedirectToActionResult>(result);
            var saved = Assert.Single(db.proizvodi);
            Assert.Null(saved.slikaPutanja);
            Assert.False(Directory.Exists(Path.Combine(webRoot, "img")));
            Assert.Empty(db.proizvodiBenefiti);
            Assert.Empty(db.proizvodiSastojci);
        }
        finally
        {
            Directory.Delete(webRoot, true);
        }
    }
}
