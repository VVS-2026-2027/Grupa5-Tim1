using System.Reflection;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SakuraWeb.Controllers;
using SakuraWeb.Models;
using SakuraWeb.Tests.Helpers;

namespace SakuraWeb.Tests.Controllers;

public class AnketaControllerTests
{
    private sealed class RecommendationCase
    {
        public List<int> AnswerIds { get; set; } = new();
        public int ExpectedCount { get; set; }
    }

    public static IEnumerable<object[]> RecommendationCases()
    {
        var path = Path.Combine(
            Path.GetDirectoryName(
                Assembly.GetExecutingAssembly().Location)!,
            "TestData",
            "recommendation-cases.json");

        using var stream = File.OpenRead(path);

        var cases =
            JsonSerializer.Deserialize<List<RecommendationCase>>(
                stream,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                })!;

        return cases.Select(item => new object[]
        {
            item.AnswerIds,
            item.ExpectedCount
        });
    }

    // --- Index Tests ---
    [Fact]
    public async Task Index_ReturnsQuestionsOrderedById()
    {
        await using var db = TestContext.Create();

        db.pitanja.AddRange(
            new Pitanje { id = 2, sadrzaj = "Drugo" },
            new Pitanje { id = 1, sadrzaj = "Prvo" });

        await db.SaveChangesAsync();

        var controller = new AnketaController(db);
        var result = await controller.Index();

        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<List<Pitanje>>(view.Model);

        Assert.Equal(new[] { 1, 2 }, model.Select(item => item.id));
    }

    // --- Details Tests ---
    [Fact]
    public async Task Details_ReturnsNotFoundForNullId()
    {
        await using var db = TestContext.Create();
        var controller = new AnketaController(db);

        var result = await controller.Details(null);
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Details_ReturnsNotFoundForUnknownId()
    {
        await using var db = TestContext.Create();
        var controller = new AnketaController(db);

        var result = await controller.Details(404);
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Details_ReturnsViewWithAnketa()
    {
        await using var db = TestContext.Create();
        var anketa = new Anketa { id = 1, poeni = 5 };
        db.ankete.Add(anketa);
        await db.SaveChangesAsync();

        var controller = new AnketaController(db);
        var result = await controller.Details(1);

        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<Anketa>(view.Model);
        Assert.Equal(1, model.id);
    }

    // --- Create Tests (GET) ---
    [Fact]
    public async Task Create_Get_ReturnsView()
    {
        await using var db = TestContext.Create();
        var controller = new AnketaController(db);

        var result = controller.Create();
        var view = Assert.IsType<ViewResult>(result);
        Assert.True(controller.ViewData.ContainsKey("korisnikId"));
    }

    // --- Create Tests (POST) ---
    [Fact]
    public async Task Create_ValidModel_SavesAndRedirects()
    {
        await using var db = TestContext.Create();
        var controller = new AnketaController(db);

        var anketa = new Anketa { poeni = 5, korisnikId = "user" };
        var result = await controller.Create(anketa);

        Assert.IsType<RedirectToActionResult>(result);
        Assert.Single(db.ankete);
    }

    [Fact]
    public async Task Create_InvalidModel_ReturnsView()
    {
        await using var db = TestContext.Create();
        var controller = new AnketaController(db);

        controller.ModelState.AddModelError("poeni", "Neispravan unos");
        var anketa = new Anketa();
        var result = await controller.Create(anketa);

        var view = Assert.IsType<ViewResult>(result);
        Assert.Empty(db.ankete);
        Assert.True(controller.ViewData.ContainsKey("korisnikId"));
    }

    // --- Edit Tests (GET) ---
    [Fact]
    public async Task Edit_Get_ReturnsNotFoundForNullId()
    {
        await using var db = TestContext.Create();
        var controller = new AnketaController(db);

        var result = await controller.Edit((int?)null);
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Edit_Get_ReturnsNotFoundForUnknownId()
    {
        await using var db = TestContext.Create();
        var controller = new AnketaController(db);

        var result = await controller.Edit(404);
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Edit_Get_ReturnsViewWithAnketa()
    {
        await using var db = TestContext.Create();
        var anketa = new Anketa { id = 1, poeni = 5 };
        db.ankete.Add(anketa);
        await db.SaveChangesAsync();

        var controller = new AnketaController(db);
        var result = await controller.Edit(1);

        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<Anketa>(view.Model);
        Assert.Equal(1, model.id);
        Assert.True(controller.ViewData.ContainsKey("korisnikId"));
    }

    // --- Edit Tests (POST) ---
    [Fact]
    public async Task Edit_Post_MismatchedId_ReturnsNotFound()
    {
        await using var db = TestContext.Create();
        var controller = new AnketaController(db);

        var result = await controller.Edit(1, new Anketa { id = 2 });
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Edit_Post_InvalidModel_ReturnsView()
    {
        await using var db = TestContext.Create();
        var controller = new AnketaController(db);
        controller.ModelState.AddModelError("poeni", "Error");

        var anketa = new Anketa { id = 1 };
        var result = await controller.Edit(1, anketa);

        var view = Assert.IsType<ViewResult>(result);
        Assert.True(controller.ViewData.ContainsKey("korisnikId"));
    }

    [Fact]
    public async Task Edit_Post_ValidModel_UpdatesAndRedirects()
    {
        await using var db = TestContext.Create();
        var anketa = new Anketa { id = 1, poeni = 5 };
        db.ankete.Add(anketa);
        await db.SaveChangesAsync();

        var controller = new AnketaController(db);

        db.ChangeTracker.Clear();

        var updatedAnketa = new Anketa { id = 1, poeni = 10 };
        var result = await controller.Edit(1, updatedAnketa);

        Assert.IsType<RedirectToActionResult>(result);
        var dbAnketa = await db.ankete.FindAsync(1);
        Assert.Equal(10, dbAnketa.poeni);
    }

    [Fact]
    public async Task Edit_Post_DbUpdateConcurrencyException_AnketaDoesNotExist()
    {
        await using var db = TestContext.Create();
        var controller = new AnketaController(db);
        var anketa = new Anketa { id = 99 };

        db.ankete.Attach(anketa);
        db.Entry(anketa).State = EntityState.Modified;

        var result = await controller.Edit(99, anketa);
        Assert.IsType<NotFoundResult>(result);
    }

    // --- Delete Tests (GET) ---
    [Fact]
    public async Task Delete_Get_ReturnsNotFoundForNullId()
    {
        await using var db = TestContext.Create();
        var controller = new AnketaController(db);

        var result = await controller.Delete(null);
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Delete_Get_ReturnsNotFoundForUnknownId()
    {
        await using var db = TestContext.Create();
        var controller = new AnketaController(db);

        var result = await controller.Delete(404);
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Delete_Get_ReturnsViewWithAnketa()
    {
        await using var db = TestContext.Create();
        var anketa = new Anketa { id = 1, poeni = 5 };
        db.ankete.Add(anketa);
        await db.SaveChangesAsync();

        var controller = new AnketaController(db);
        var result = await controller.Delete(1);

        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<Anketa>(view.Model);
        Assert.Equal(1, model.id);
    }

    // --- Delete Tests (POST) ---
    [Fact]
    public async Task DeleteConfirmed_RemovesAnketaAndRedirects()
    {
        await using var db = TestContext.Create();
        db.ankete.Add(new Anketa { id = 1 });
        await db.SaveChangesAsync();

        var controller = new AnketaController(db);
        var result = await controller.DeleteConfirmed(1);

        Assert.IsType<RedirectToActionResult>(result);
        Assert.Empty(db.ankete);
    }

    [Fact]
    public async Task DeleteConfirmed_AnketaNotFound_Redirects()
    {
        await using var db = TestContext.Create();
        var controller = new AnketaController(db);

        var result = await controller.DeleteConfirmed(1);

        Assert.IsType<RedirectToActionResult>(result);
        Assert.Empty(db.ankete);
    }

    // --- Popuni Tests ---
    [Fact]
    public async Task Popuni_ReturnsQuestionsOrderedById()
    {
        await using var db = TestContext.Create();
        db.pitanja.AddRange(
            new Pitanje { id = 2, sadrzaj = "Drugo" },
            new Pitanje { id = 1, sadrzaj = "Prvo" });
        await db.SaveChangesAsync();

        var controller = new AnketaController(db);
        var result = await controller.Popuni();

        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<List<Pitanje>>(view.Model);
        Assert.Equal(new[] { 1, 2 }, model.Select(item => item.id));
    }

    // --- Preporuka Tests ---
    [Fact]
    public async Task Preporuka_ReturnsClosestProducts()
    {
        await using var db = TestContext.Create();

        db.odgovori.Add(new Odgovor { id = 1, poeni = 5 });

        db.proizvodi.AddRange(
            new Proizvod { id = 1, naziv = "Šampon", poeniPr = 5, kategorija = KategorijaProizvoda.Šampon },
            new Proizvod { id = 2, naziv = "Regenerator", poeniPr = 4, kategorija = KategorijaProizvoda.Regenerator },
            new Proizvod { id = 3, naziv = "Ulje", poeniPr = 6, kategorija = KategorijaProizvoda.Ulje });

        await db.SaveChangesAsync();

        var controller = new AnketaController(db);
        var result = await controller.Preporuka(new List<int> { 1 });

        var json = Assert.IsType<JsonResult>(result);
        var recommendations = Assert.IsAssignableFrom<IEnumerable<object>>(json.Value);

        Assert.Equal(3, recommendations.Count());
    }

    [Theory]
    [MemberData(nameof(RecommendationCases))]
    public async Task Preporuka_UsesJsonData(List<int> answerIds, int expectedCount)
    {
        await using var db = TestContext.Create();

        db.odgovori.AddRange(
            new Odgovor { id = 1, poeni = 1 },
            new Odgovor { id = 2, poeni = 2 });

        db.proizvodi.AddRange(
            new Proizvod { id = 1, naziv = "Šampon", kategorija = KategorijaProizvoda.Šampon },
            new Proizvod { id = 2, naziv = "Regenerator", kategorija = KategorijaProizvoda.Regenerator },
            new Proizvod { id = 3, naziv = "Ulje", kategorija = KategorijaProizvoda.Ulje });

        await db.SaveChangesAsync();

        var controller = new AnketaController(db);
        var result = await controller.Preporuka(answerIds);

        var json = Assert.IsType<JsonResult>(result);
        var recommendations = Assert.IsAssignableFrom<IEnumerable<object>>(json.Value);

        Assert.Equal(expectedCount, recommendations.Count());
    }








    // White-box metoda: branch coverage - neispravni ID-evi se odbijaju nakon izdvojene validacije
    [Fact]
    public async Task Preporuka3_InvalidAnswerIds_ReturnsBadRequest()
    {
        await using var db = TestContext.Create();
        var controller = new AnketaController(db);

        var result = await controller.Preporuka3(new List<int> { 0 });

        Assert.IsType<BadRequestObjectResult>(result);
    }

    // White-box metoda: loop/branch coverage - zbir bodova bira najbliže proizvode i izostavlja nedostupnu kategoriju
    [Fact]
    public async Task Preporuka3_UsesExtractedHelpersToReturnClosestAvailableProducts()
    {
        await using var db = TestContext.Create();
        db.odgovori.AddRange(
            new Odgovor { id = 1, poeni = 1 },
            new Odgovor { id = 2, poeni = 2 });
        db.proizvodi.AddRange(
            new Proizvod { id = 1, naziv = "Dalji šampon", poeniPr = 8, kategorija = KategorijaProizvoda.Šampon },
            new Proizvod { id = 2, naziv = "Bliži šampon", poeniPr = 3, kategorija = KategorijaProizvoda.Šampon },
            new Proizvod { id = 3, naziv = "Ulje", poeniPr = 3, kategorija = KategorijaProizvoda.Ulje });
        await db.SaveChangesAsync();

        var controller = new AnketaController(db);
        var result = await controller.Preporuka3(new List<int> { 1, 2 });

        var json = Assert.IsType<JsonResult>(result);
        Assert.Equal(new[] { "Bliži šampon", "Ulje" }, GetRecommendationNames(json));
    }

    // White-box metoda: line/statement coverage - neispravan ulaz (odgovorIds je null)
    [Fact]
    public async Task Preporuka_NullAnswerIds_ReturnsBadRequest()
    {
        await using var db = TestContext.Create();
        var controller = new AnketaController(db);

        var result = await controller.Preporuka(null!);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Odabrani odgovori nisu ispravni.", badRequest.Value);
    }

    // White-box metoda: condition coverage/MCDC - drugi dio složenog uslova (ID <= 0) je istinit
    [Fact]
    public async Task Preporuka_NegativeAnswerId_ReturnsBadRequest()
    {
        await using var db = TestContext.Create();
        var controller = new AnketaController(db);

        var result = await controller.Preporuka(new List<int> { -1 });

        Assert.IsType<BadRequestObjectResult>(result);
    }

    // White-box metoda: branch/decision coverage - oba dijela uslova za validaciju su lažna
    [Fact]
    public async Task Preporuka_ValidAnswerIds_ContinuesToRecommendationCalculation()
    {
        await using var db = TestContext.Create();

        db.odgovori.Add(new Odgovor { id = 1, poeni = 2 });
        db.proizvodi.Add(new Proizvod
        {
            id = 1,
            naziv = "Ispravni šampon",
            poeniPr = 2,
            kategorija = KategorijaProizvoda.Šampon
        });
        await db.SaveChangesAsync();

        var controller = new AnketaController(db);
        var result = await controller.Preporuka(new List<int> { 1 });

        var json = Assert.IsType<JsonResult>(result);
        Assert.Single(GetRecommendationNames(json));
    }

    // White-box metoda: loop coverage - petlja odgovora ima nula prolaza
    [Fact]
    public async Task Preporuka_NoMatchingAnswers_CalculatesRecommendationForZeroPoints()
    {
        await using var db = TestContext.Create();

        db.proizvodi.Add(new Proizvod
        {
            id = 1,
            naziv = "Šampon za nula bodova",
            poeniPr = 0,
            kategorija = KategorijaProizvoda.Šampon
        });
        await db.SaveChangesAsync();

        var controller = new AnketaController(db);
        var result = await controller.Preporuka(new List<int> { 999 });

        var json = Assert.IsType<JsonResult>(result);
        Assert.Equal(new[] { "Šampon za nula bodova" }, GetRecommendationNames(json));
    }

    // White-box metoda: loop coverage i data flow - petlja odgovora sumira više definicija poena
    [Fact]
    public async Task Preporuka_MultipleAnswers_SumsAllPointsBeforeSelectingProduct()
    {
        await using var db = TestContext.Create();

        db.odgovori.AddRange(
            new Odgovor { id = 1, poeni = 1 },
            new Odgovor { id = 2, poeni = 3 });
        db.proizvodi.Add(new Proizvod
        {
            id = 1,
            naziv = "Proizvod sa četiri boda",
            poeniPr = 4,
            kategorija = KategorijaProizvoda.Regenerator
        });
        await db.SaveChangesAsync();

        var controller = new AnketaController(db);
        var result = await controller.Preporuka(new List<int> { 1, 2 });

        var json = Assert.IsType<JsonResult>(result);
        Assert.Equal(new[] { "Proizvod sa četiri boda" }, GetRecommendationNames(json));
    }

    // White-box metoda: branch/decision coverage - puta sa boljom razlikom ažurira kandidata
    [Fact]
    public async Task Preporuka_CloserShampooReplacesFartherCandidate()
    {
        await using var db = TestContext.Create();

        db.odgovori.Add(new Odgovor { id = 1, poeni = 3 });
        db.proizvodi.AddRange(
            new Proizvod { id = 1, naziv = "Dalji šampon", poeniPr = 8, kategorija = KategorijaProizvoda.Šampon },
            new Proizvod { id = 2, naziv = "Bliži šampon", poeniPr = 4, kategorija = KategorijaProizvoda.Šampon });
        await db.SaveChangesAsync();

        var controller = new AnketaController(db);
        var result = await controller.Preporuka(new List<int> { 1 });

        var json = Assert.IsType<JsonResult>(result);
        Assert.Equal(new[] { "Bliži šampon" }, GetRecommendationNames(json));
    }

    // White-box metoda: branch/decision coverage - dalji kandidat ne mijenja već pronađeni rezultat
    [Fact]
    public async Task Preporuka_FartherShampooDoesNotReplaceCloserCandidate()
    {
        await using var db = TestContext.Create();

        db.odgovori.Add(new Odgovor { id = 1, poeni = 3 });
        db.proizvodi.AddRange(
            new Proizvod { id = 1, naziv = "Najbliži šampon", poeniPr = 3, kategorija = KategorijaProizvoda.Šampon },
            new Proizvod { id = 2, naziv = "Dalji šampon", poeniPr = 9, kategorija = KategorijaProizvoda.Šampon });
        await db.SaveChangesAsync();

        var controller = new AnketaController(db);
        var result = await controller.Preporuka(new List<int> { 1 });

        var json = Assert.IsType<JsonResult>(result);
        Assert.Equal(new[] { "Najbliži šampon" }, GetRecommendationNames(json));
    }

    // White-box metoda: condition coverage - grananje za kategoriju Maska/Ulje (Maska je istinita)
    [Fact]
    public async Task Preporuka_MaskaCategory_SelectsMaskClosestToScore()
    {
        await using var db = TestContext.Create();

        db.odgovori.Add(new Odgovor { id = 1, poeni = 2 });
        db.proizvodi.AddRange(
            new Proizvod { id = 1, naziv = "Dalja maska", poeniPr = 6, kategorija = KategorijaProizvoda.Maska },
            new Proizvod { id = 2, naziv = "Bliža maska", poeniPr = 2, kategorija = KategorijaProizvoda.Maska },
            new Proizvod { id = 3, naziv = "Ulje", poeniPr = 1, kategorija = KategorijaProizvoda.Ulje });
        await db.SaveChangesAsync();

        var controller = new AnketaController(db);
        var result = await controller.Preporuka(new List<int> { 1 });

        var json = Assert.IsType<JsonResult>(result);
        var names = GetRecommendationNames(json);
        Assert.Contains("Bliža maska", names);
    }

    // White-box metoda: condition coverage/MCDC - drugi uslov Kategorija == Ulje samostalno mijenja ishod OR-uslova
    [Fact]
    public async Task Preporuka_UljeCategory_ReachesSharedMaskaUljeBranch()
    {
        await using var db = TestContext.Create();

        db.odgovori.Add(new Odgovor { id = 1, poeni = 5 });
        db.proizvodi.Add(new Proizvod
        {
            id = 1,
            naziv = "Odabrano ulje",
            poeniPr = 5,
            kategorija = KategorijaProizvoda.Ulje
        });
        await db.SaveChangesAsync();

        var controller = new AnketaController(db);
        var result = await controller.Preporuka(new List<int> { 1 });

        var json = Assert.IsType<JsonResult>(result);
        Assert.Equal(new[] { "Odabrano ulje" }, GetRecommendationNames(json));
    }

    // White-box metoda: path coverage - nepostojeći šampon i regenerator ostavljaju njihove elemente praznima
    [Fact]
    public async Task Preporuka_MissingCategories_OmitsMissingRecommendations()
    {
        await using var db = TestContext.Create();

        db.odgovori.Add(new Odgovor { id = 1, poeni = 1 });
        db.proizvodi.Add(new Proizvod
        {
            id = 1,
            naziv = "Jedino dostupno ulje",
            poeniPr = 1,
            kategorija = KategorijaProizvoda.Ulje
        });
        await db.SaveChangesAsync();

        var controller = new AnketaController(db);
        var result = await controller.Preporuka(new List<int> { 1 });

        var json = Assert.IsType<JsonResult>(result);
        var names = GetRecommendationNames(json);
        Assert.Single(names);
        Assert.Equal("Jedino dostupno ulje", names[0]);
    }

    private static List<string> GetRecommendationNames(JsonResult json)
    {
        using var document = JsonDocument.Parse(JsonSerializer.Serialize(json.Value));

        return document.RootElement
            .EnumerateArray()
            .Select(element => element.GetProperty("naziv").GetString()!)
            .ToList();
    }
}
