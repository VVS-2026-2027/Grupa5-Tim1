using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SakuraWeb.Controllers;
using SakuraWeb.Models;
using SakuraWeb.Tests.Helpers;

namespace SakuraWeb.Tests.Controllers;

public class RezervacijaControllerTests
{
    private static Korisnik CreateUser(
        string id,
        Uloga role,
        string email)
    {
        return new Korisnik
        {
            Id = id,
            korisnickoIme = id,
            emailAdresa = email,
            ulogaKorisnika = role
        };
    }

    private static HashSet<string> GetSlots(IActionResult result)
    {
        var json =
            Assert.IsType<JsonResult>(result);

        return Assert.IsAssignableFrom<HashSet<string>>(
            json.Value);
    }

    [Fact]
    public async Task Create_ValidReservation_Saves()
    {
        await using var db = TestContext.Create();

        var client =
            CreateUser(
                "client",
                Uloga.Klijent,
                "client@test.com");

        var stylist =
            CreateUser(
                "stylist",
                Uloga.Frizer,
                "stylist@test.com");

        db.korisnici.AddRange(client, stylist);

        db.usluge.Add(
            new Usluga
            {
                id = 1,
                naziv = "Šišanje",
                opis = "Opis",
                cijena = 10,
                trajanje = 30
            });

        await db.SaveChangesAsync();

        var email = new Mock<IEmailSender>();

        var controller =
            new RezervacijaController(
                db,
                email.Object);

        ControllerContextFactory.SetUser(
            controller,
            "client",
            "Klijent");

        var result =
            await controller.Create(
                new DateTime(2026, 11, 16),
                new TimeSpan(10, 0, 0),
                1,
                "stylist");

        Assert.IsType<RedirectToActionResult>(result);
        Assert.Single(db.rezervacije);

        email.Verify(
            item => item.SendEmailAsync(
                "client@test.com",
                It.IsAny<string>(),
                It.IsAny<string>()),
            Times.Once);
    }

    [Fact]
    public async Task Create_UnknownService_ReturnsView()
    {
        await using var db = TestContext.Create();

        var controller =
            new RezervacijaController(
                db,
                Mock.Of<IEmailSender>());

        ControllerContextFactory.SetUser(
            controller,
            "client",
            "Klijent");

        var result =
            await controller.Create(
                DateTime.Today,
                TimeSpan.FromHours(10),
                999,
                "stylist");

        Assert.IsType<ViewResult>(result);
        Assert.False(controller.ModelState.IsValid);
    }

    [Fact]
    public async Task Create_TermOutsideWorkingHours_ReturnsView()
    {
        await using var db = TestContext.Create();

        db.usluge.Add(
            new Usluga
            {
                id = 1,
                naziv = "Duga usluga",
                opis = "Opis",
                cijena = 10,
                trajanje = 60
            });

        db.korisnici.Add(
            CreateUser(
                "stylist",
                Uloga.Frizer,
                "stylist@test.com"));

        await db.SaveChangesAsync();

        var controller =
            new RezervacijaController(
                db,
                Mock.Of<IEmailSender>());

        ControllerContextFactory.SetUser(
            controller,
            "client",
            "Klijent");

        var result =
            await controller.Create(
                DateTime.Today,
                new TimeSpan(16, 30, 0),
                1,
                "stylist");

        Assert.IsType<ViewResult>(result);
        Assert.Empty(db.rezervacije);
    }

    [Fact]
    public async Task Ocijeni_ValidRating_IsSaved()
    {
        await using var db = TestContext.Create();

        db.rezervacije.Add(
            new Rezervacija
            {
                id = 1,
                klijentId = "client",
                datumRezervacije = DateTime.Today,
                vrijemeTermina =
                    DateTime.Today.AddHours(10),
                uslugaId = 1
            });

        await db.SaveChangesAsync();

        var controller =
            new RezervacijaController(
                db,
                Mock.Of<IEmailSender>());

        ControllerContextFactory.SetUser(
            controller,
            "client",
            "Klijent");

        var result =
            await controller.Ocijeni(1, 5);

        Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(5, db.rezervacije.Single().ocjena);
    }

    [Fact]
    public async Task Ocijeni_InvalidRating_DoesNotSave()
    {
        await using var db = TestContext.Create();

        db.rezervacije.Add(
            new Rezervacija
            {
                id = 1,
                klijentId = "client",
                ocjena = 0
            });

        await db.SaveChangesAsync();

        var controller =
            new RezervacijaController(
                db,
                Mock.Of<IEmailSender>());

        ControllerContextFactory.SetUser(
            controller,
            "client",
            "Klijent");

        await controller.Ocijeni(1, 6);

        Assert.Equal(0, db.rezervacije.Single().ocjena);
    }

    [Fact]
    public async Task Otkazi_OtherUser_ReturnsForbid()
    {
        await using var db = TestContext.Create();

        var owner =
            CreateUser(
                "owner",
                Uloga.Klijent,
                "owner@test.com");

        var stylist =
            CreateUser(
                "stylist",
                Uloga.Frizer,
                "stylist@test.com");

        var service =
            new Usluga
            {
                id = 1,
                naziv = "Šišanje",
                opis = "Opis",
                cijena = 10,
                trajanje = 30
            };

        db.korisnici.AddRange(owner, stylist);
        db.usluge.Add(service);

        db.rezervacije.Add(
            new Rezervacija
            {
                id = 1,
                klijentId = "owner",
                klijent = owner,
                frizerId = "stylist",
                frizer = stylist,
                uslugaId = 1,
                usluga = service,
                datumRezervacije = DateTime.Today,
                vrijemeTermina =
                    DateTime.Today.AddHours(10)
            });

        await db.SaveChangesAsync();

        var controller =
            new RezervacijaController(
                db,
                Mock.Of<IEmailSender>());

        ControllerContextFactory.SetUser(
            controller,
            "other",
            "Klijent");

        var result = await controller.Otkazi(1);

        Assert.IsType<ForbidResult>(result);
    }

    // Statement, Branch & Loop coverage (P7): aktivna rezervacija od 60 min generiše 2 termina (više iteracija for petlje)
    [Fact]
    public async Task ZauzetiTermini_ReturnsAllSlots()
    {
        await using var db = TestContext.Create();

        var date = new DateTime(2026, 11, 16);

        var service =
            new Usluga
            {
                id = 1,
                naziv = "Duga usluga",
                opis = "Opis",
                cijena = 10,
                trajanje = 60
            };

        db.usluge.Add(service);

        db.rezervacije.Add(
            new Rezervacija
            {
                id = 1,
                datumRezervacije = date,
                vrijemeTermina =
                    date.AddHours(10),
                uslugaId = 1,
                usluga = service,
                otkazana = false
            });

        await db.SaveChangesAsync();

        var controller =
            new RezervacijaController(
                db,
                Mock.Of<IEmailSender>());

        var result =
            await controller.ZauzetiTermini(date);

        var json = Assert.IsType<JsonResult>(result);

        var slots =
            Assert.IsAssignableFrom<HashSet<string>>(
                json.Value);

        Assert.Contains("10:00", slots);
        Assert.Contains("10:30", slots);
    }

    // Branch & Loop coverage (P6 / D5 = false): prazna baza rezultira s 0 iteracija foreach petlje i praznim skupom
    [Fact]
    public async Task ZauzetiTermini_NoReservations_ReturnsEmptySet()
    {
        await using var db = TestContext.Create();

        var date =
            new DateTime(2026, 11, 16);

        var controller =
            new RezervacijaController(
                db,
                Mock.Of<IEmailSender>());

        var result =
            await controller.ZauzetiTermini(date);

        var slots =
            GetSlots(result);

        Assert.Empty(slots);
    }

    // Branch & Condition coverage (P2 / D1 = false): otkazana rezervacija se isključuje iz rezultata
    [Fact]
    public async Task ZauzetiTermini_CancelledReservation_ReturnsEmptySet()
    {
        await using var db = TestContext.Create();

        var date =
            new DateTime(2026, 11, 16);

        var service =
            new Usluga
            {
                id = 1,
                naziv = "Šišanje",
                opis = "Opis",
                cijena = 10,
                trajanje = 30
            };

        db.usluge.Add(service);

        db.rezervacije.Add(
            new Rezervacija
            {
                id = 1,
                datumRezervacije = date,
                vrijemeTermina =
                    date.AddHours(10),
                uslugaId = 1,
                usluga = service,
                frizerId = "frizer-1",
                otkazana = true
            });

        await db.SaveChangesAsync();

        var controller =
            new RezervacijaController(
                db,
                Mock.Of<IEmailSender>());

        var result =
            await controller.ZauzetiTermini(
                date,
                "frizer-1");

        var slots =
            GetSlots(result);

        Assert.Empty(slots);
    }

    // Branch & Condition coverage (P3 / D2 = false, D3 = false): rezervacija za drugog frizera se isključuje
    [Fact]
    public async Task ZauzetiTermini_DifferentFrizer_ReturnsEmptySet()
    {
        await using var db = TestContext.Create();

        var date =
            new DateTime(2026, 11, 16);

        var service =
            new Usluga
            {
                id = 1,
                naziv = "Šišanje",
                opis = "Opis",
                cijena = 10,
                trajanje = 30
            };

        db.usluge.Add(service);

        db.rezervacije.Add(
            new Rezervacija
            {
                id = 1,
                datumRezervacije = date,
                vrijemeTermina =
                    date.AddHours(10),
                uslugaId = 1,
                usluga = service,
                frizerId = "frizer-2",
                otkazana = false
            });

        await db.SaveChangesAsync();

        var controller =
            new RezervacijaController(
                db,
                Mock.Of<IEmailSender>());

        var result =
            await controller.ZauzetiTermini(
                date,
                "frizer-1");

        var slots =
            GetSlots(result);

        Assert.Empty(slots);
    }

    // Statement, Branch, Condition & Loop coverage (P1 / D2 = true): frizerId = null vraća termin aktivne rezervacije (1 iteracija petlji)
    [Fact]
    public async Task ZauzetiTermini_NullFrizer_ReturnsReservationSlot()
    {
        await using var db = TestContext.Create();

        var date =
            new DateTime(2026, 11, 16);

        var service =
            new Usluga
            {
                id = 1,
                naziv = "Šišanje",
                opis = "Opis",
                cijena = 10,
                trajanje = 30
            };

        db.usluge.Add(service);

        db.rezervacije.Add(
            new Rezervacija
            {
                id = 1,
                datumRezervacije = date,
                vrijemeTermina =
                    date.AddHours(10),
                uslugaId = 1,
                usluga = service,
                frizerId = "frizer-1",
                otkazana = false
            });

        await db.SaveChangesAsync();

        var controller =
            new RezervacijaController(
                db,
                Mock.Of<IEmailSender>());

        var result =
            await controller.ZauzetiTermini(
                date,
                null);

        var slots =
            GetSlots(result);

        Assert.Contains("10:00", slots);
        Assert.Single(slots);
    }

    // Branch & Condition coverage (P4 / D4 donja granica = false): rezervacija prije pocetakDana se isključuje
    [Fact]
    public async Task ZauzetiTermini_ReservationBeforeDate_ReturnsEmptySet()
    {
        await using var db = TestContext.Create();

        var date =
            new DateTime(2026, 11, 16);

        var service =
            new Usluga
            {
                id = 1,
                naziv = "Šišanje",
                opis = "Opis",
                cijena = 10,
                trajanje = 30
            };

        db.usluge.Add(service);

        db.rezervacije.Add(
            new Rezervacija
            {
                id = 1,
                datumRezervacije =
                    date.AddDays(-1),
                vrijemeTermina =
                    date.AddDays(-1).AddHours(10),
                uslugaId = 1,
                usluga = service,
                frizerId = "frizer-1",
                otkazana = false
            });

        await db.SaveChangesAsync();

        var controller =
            new RezervacijaController(
                db,
                Mock.Of<IEmailSender>());

        var result =
            await controller.ZauzetiTermini(
                date,
                "frizer-1");

        var slots =
            GetSlots(result);

        Assert.Empty(slots);
    }

    // Branch & Condition coverage (P5 / D4 gornja granica = false): rezervacija na ili poslije krajDana se isključuje
    [Fact]
    public async Task ZauzetiTermini_ReservationAtNextDay_ReturnsEmptySet()
    {
        await using var db = TestContext.Create();

        var date =
            new DateTime(2026, 11, 16);

        var service =
            new Usluga
            {
                id = 1,
                naziv = "Šišanje",
                opis = "Opis",
                cijena = 10,
                trajanje = 30
            };

        db.usluge.Add(service);

        db.rezervacije.Add(
            new Rezervacija
            {
                id = 1,
                datumRezervacije =
                    date.AddDays(1),
                vrijemeTermina =
                    date.AddDays(1).AddHours(10),
                uslugaId = 1,
                usluga = service,
                frizerId = "frizer-1",
                otkazana = false
            });

        await db.SaveChangesAsync();

        var controller =
            new RezervacijaController(
                db,
                Mock.Of<IEmailSender>());

        var result =
            await controller.ZauzetiTermini(
                date,
                "frizer-1");

        var slots =
            GetSlots(result);

        Assert.Empty(slots);
    }

    // Loop & Data flow coverage (P7 / def-use brojTermina): usluga od 45 min zaokružuje se pomoću Math.Ceiling na 2 slota (12:00, 12:30)
    [Fact]
    public async Task ZauzetiTermini_FortyFiveMinuteService_ReturnsTwoSlots()
    {
        await using var db = TestContext.Create();

        var date =
            new DateTime(2026, 11, 16);

        var service =
            new Usluga
            {
                id = 1,
                naziv = "Dodatna usluga",
                opis = "Opis",
                cijena = 20,
                trajanje = 45
            };

        db.usluge.Add(service);

        db.rezervacije.Add(
            new Rezervacija
            {
                id = 1,
                datumRezervacije = date,
                vrijemeTermina =
                    date.AddHours(12),
                uslugaId = 1,
                usluga = service,
                frizerId = "frizer-1",
                otkazana = false
            });

        await db.SaveChangesAsync();

        var controller =
            new RezervacijaController(
                db,
                Mock.Of<IEmailSender>());

        var result =
            await controller.ZauzetiTermini(
                date,
                "frizer-1");

        var slots =
            GetSlots(result);

        Assert.Equal(2, slots.Count);
        Assert.Contains("12:00", slots);
        Assert.Contains("12:30", slots);
    }

    // Data flow coverage (def-use zauzeto): dvije preklapajuće rezervacije u 10:00 dedupliciraju se u HashSet-u na jedan termin
    [Fact]
    public async Task ZauzetiTermini_OverlappingReservations_ReturnsUniqueSlot()
    {
        await using var db = TestContext.Create();

        var date =
            new DateTime(2026, 11, 16);

        var service =
            new Usluga
            {
                id = 1,
                naziv = "Šišanje",
                opis = "Opis",
                cijena = 10,
                trajanje = 30
            };

        db.usluge.Add(service);

        db.rezervacije.AddRange(
            new Rezervacija
            {
                id = 1,
                datumRezervacije = date,
                vrijemeTermina =
                    date.AddHours(10),
                uslugaId = 1,
                usluga = service,
                frizerId = "frizer-1",
                otkazana = false
            },
            new Rezervacija
            {
                id = 2,
                datumRezervacije = date,
                vrijemeTermina =
                    date.AddHours(10),
                uslugaId = 1,
                usluga = service,
                frizerId = "frizer-1",
                otkazana = false
            });

        await db.SaveChangesAsync();

        var controller =
            new RezervacijaController(
                db,
                Mock.Of<IEmailSender>());

        var result =
            await controller.ZauzetiTermini(
                date,
                "frizer-1");

        var slots =
            GetSlots(result);

        Assert.Single(slots);
        Assert.Contains("10:00", slots);
    }

    // Loop & Data flow coverage (D5 više iteracija / def-use rezervacije, zauzeto): više rezervacija različitog trajanja vraća sve zauzete slotove
    [Fact]
    public async Task ZauzetiTermini_MultipleReservations_ReturnsAllSlots()
    {
        await using var db = TestContext.Create();

        var date =
            new DateTime(2026, 11, 16);

        var thirtyMinuteService =
            new Usluga
            {
                id = 1,
                naziv = "Šišanje",
                opis = "Opis",
                cijena = 10,
                trajanje = 30
            };

        var sixtyMinuteService =
            new Usluga
            {
                id = 2,
                naziv = "Farbanje",
                opis = "Opis",
                cijena = 30,
                trajanje = 60
            };

        db.usluge.AddRange(
            thirtyMinuteService,
            sixtyMinuteService);

        db.rezervacije.AddRange(
            new Rezervacija
            {
                id = 1,
                datumRezervacije = date,
                vrijemeTermina =
                    date.AddHours(10),
                uslugaId = 1,
                usluga = thirtyMinuteService,
                frizerId = "frizer-1",
                otkazana = false
            },
            new Rezervacija
            {
                id = 2,
                datumRezervacije = date,
                vrijemeTermina =
                    date.AddHours(11),
                uslugaId = 2,
                usluga = sixtyMinuteService,
                frizerId = "frizer-1",
                otkazana = false
            });

        await db.SaveChangesAsync();

        var controller =
            new RezervacijaController(
                db,
                Mock.Of<IEmailSender>());

        var result =
            await controller.ZauzetiTermini(
                date,
                "frizer-1");

        var slots =
            GetSlots(result);

        Assert.Equal(3, slots.Count);
        Assert.Contains("10:00", slots);
        Assert.Contains("11:00", slots);
        Assert.Contains("11:30", slots);
    }
    // MC/DC, Branch & Condition coverage (D2 = false, D3 = true): aktivan filter po frizeru koji se poklapa vraća termin
    [Fact]
    public async Task ZauzetiTermini_MatchingFrizer_ReturnsReservationSlot()
    {
        await using var db = TestContext.Create();

        var date =
            new DateTime(2026, 11, 16);

        var service =
            new Usluga
            {
                id = 1,
                naziv = "Šišanje",
                opis = "Opis",
                cijena = 10,
                trajanje = 30
            };

        db.usluge.Add(service);

        db.rezervacije.Add(
            new Rezervacija
            {
                id = 1,
                datumRezervacije = date,
                vrijemeTermina =
                    date.AddHours(10),
                uslugaId = 1,
                usluga = service,
                frizerId = "frizer-1",
                otkazana = false
            });

        await db.SaveChangesAsync();

        var controller =
            new RezervacijaController(
                db,
                Mock.Of<IEmailSender>());

        var result =
            await controller.ZauzetiTermini(
                date,
                "frizer-1");

        var slots =
            GetSlots(result);

        Assert.Single(slots);
        Assert.Contains("10:00", slots);
    }
}
