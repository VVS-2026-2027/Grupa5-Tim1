# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** Amela Obhođaš
* **Broj indeksa:** 19924
* **Tim / Grupa:** Grupa 5/Tim 1
* **Analizirana metoda:** `RezervacijaController.ZauzetiTermini(DateTime datum, string? frizerId = null)`

> Svi dokazi (slike, logovi) commitovani su u repozitorij u folderu `/dodatak_izvjestaju/amela_obhodas`.

---

## 0. Proširenje metode

Proširenje nije bilo potrebno: metoda `ZauzetiTermini` ima ciklomatsku kompleksnost 7 (provjereno ručno i alatom Code Metrics), čime zadovoljava minimalni prag. Metoda nema eksplicitnih `if` iskaza; tačke grananja čine logički operatori `&&` i `||` u LINQ filteru te `foreach` i `for` petlja, a Code Metrics ih sve broji kao odluke. Sadrži i algoritam preračunavanja trajanja usluge u 30-minutne slotove (`Math.Ceiling`), a kompajlira se bez izmjena.

## 1. McCabe metrika i kontrolni graf

**Početni Git commit hash (baseline):** `302545d`

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | 7 | 7 | Identično (D = 6 odluka: `&&`×3, `\|\|`×1, `foreach`, `for`; $V(G)=6+1$; provjera: $E-N+2=20-15+2=7$) |
| **Broj linija koda (LOC)** | - | 45 (izvorni) / 14 (izvršni) | - |
| **Indeks održavanja (MI)** | - | 54 | - |
| **Dubina nasljeđivanja / Coupling** | - | Class Coupling = 20 (dubina nasljeđivanja klase `RezervacijaController` = 3) | - |

### 1.2. Kontrolni graf i IDE Code Metrics
* **Kontrolni graf (CFG):**

  ![CFG](dodatak_izvjestaju/amela_obhodas/cfg_zauzetitermini.png)

* **Screenshot IDE Code Metrics alata:**

  ![Code Metrics baseline](dodatak_izvjestaju/amela_obhodas/code_metrics.png)

* **Kod metode (baseline):**

  ![Kod 1](dodatak_izvjestaju/amela_obhodas/zauzeti_termini1%20(1).png)
  ![Kod 2](dodatak_izvjestaju/amela_obhodas/zauzeti_termini2%20(1).png)

* **Testovi prije izmjena (119/119):**

  ![Testovi početno](dodatak_izvjestaju/amela_obhodas/testovi_pocetno%20(1).png)

* **Raspisane putanje u kontrolnom grafu:**

Oznake odluka: **D1** `!r.otkazana`, **D2** `frizerId == null \|\| r.frizerId == frizerId` (lijeva strana), **D3** poklapanje frizera (desna strana), **D4** datum u granicama dana (`>= pocetakDana`, zatim `< krajDana`), **D5** `foreach` (ima li još rezervacija), **D6** `for` (ima li još termina). Predikat u `Where` nije samostalna odluka, pa se broje samo četiri logička operatora (`&&`×3, `\|\|`×1) i dvije petlje: $D = 6$.

| Putanja | Tok kroz graf |
| :--- | :--- |
| **P1 (osnovna)** | Početak → Granice dana → D1(da) → D2(da) → D4(da) → Kraj Where → HashSet → D5(da) → Broj termina → D6(da) → Dodaj termin → D6(ne) → D5(ne) → Vrati JSON |
| **P2** | … → D1(**ne**, otkazana) → Kraj Where → HashSet → D5(ne) → Vrati JSON |
| **P3** | … → D1(da) → D2(**ne**) → D3(**ne**, drugi frizer) → Kraj Where → HashSet → D5(ne) → Vrati JSON |
| **P4** | … → D1(da) → D2(da) → D4(**ne**, datum prije `pocetakDana`) → Kraj Where → HashSet → D5(ne) → Vrati JSON |
| **P5** | … → D1(da) → D2(da) → D4(da) → provjera gornje granice (**ne**, datum ≥ `krajDana`) → Kraj Where → HashSet → D5(ne) → Vrati JSON |
| **P6** | … → Kraj Where (prazan skup) → HashSet → D5(**ne**, 0 iteracija) → Vrati JSON |
| **P7** | … → D5(da) → Broj termina → D6(da) → Dodaj → D6(da) → Dodaj → D6(ne) → D5(ne) → Vrati JSON (**više iteracija `for` petlje**) |
| *Dodatna* | D1(da) → D2(**ne**) → D3(**da**, frizer se poklapa) → D4(da) → … (desna strana `\|\|`; nije član baznog skupa, pokriva je TC-11) |

*Napomena:* gornja granica (`< krajDana`) je posljednji operand posljednjeg `&&` i ne uvodi novi operator, zato P5 mijenja ishod tog operanda, a ne zasebne odluke.

### 1.3. Diskusija kvaliteta koda
 **Kratka analiza (maksimalno 3 rečenice):** Vrijednost $V(G)=7$ znači sedam nezavisnih putanja, što je umjereno složeno i još uvijek testabilno, a poklapa se s Code Metrics alatom. MI = 54 je u zelenoj zoni Visual Studia (≥ 20), ali ispod 65, jer metoda miješa pristup bazi (višeuslovni LINQ filter) i algoritam preračunavanja u ugniježđenim petljama, uz visok Class Coupling (20). Metoda je kratka (14 izvršnih linija), ali zahtijeva pažljivo testiranje kombinacija uslova i petlji.

---

## 2. White-box testiranje

 **Git commit hash sa implementiranim testovima:** `3f3572e` (white-box testovi) i `cc2c551` (TC-11)
 
Testovi: `SakuraWeb.Tests/Controllers/RezervacijaControllerTests.cs` (xUnit, EF Core InMemory, `Mock.Of<IEmailSender>()`). Prije svakog testa u komentaru je naznačena white-box metoda i specifičan slučaj.

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) | Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :--- |
| **Statement coverage** | Da | / | `ZauzetiTermini_ReturnsAllSlots`, `ZauzetiTermini_NullFrizer_ReturnsReservationSlot` |
| **Branch (Decision) coverage** | Da | / | `NoReservations_ReturnsEmptySet`, `CancelledReservation_ReturnsEmptySet`, `NullFrizer_ReturnsReservationSlot`, `MatchingFrizer_ReturnsReservationSlot`, `DifferentFrizer_ReturnsEmptySet`, `ReservationBeforeDate_ReturnsEmptySet`, `ReservationAtNextDay_ReturnsEmptySet`, `ReturnsAllSlots` |
| **Condition coverage** | Da | / | `CancelledReservation_ReturnsEmptySet`, `NullFrizer_ReturnsReservationSlot`, `MatchingFrizer_ReturnsReservationSlot`, `DifferentFrizer_ReturnsEmptySet`, `ReservationBeforeDate_ReturnsEmptySet`, `ReservationAtNextDay_ReturnsEmptySet` (svaki od 5 atomskih uslova je jednom `true` i jednom `false`) |
| **MCDC coverage** | Da | / | `MatchingFrizer_ReturnsReservationSlot`, `NullFrizer_ReturnsReservationSlot`, `CancelledReservation_ReturnsEmptySet`, `DifferentFrizer_ReturnsEmptySet`, `ReservationBeforeDate_ReturnsEmptySet`, `ReservationAtNextDay_ReturnsEmptySet` (parovi nezavisnosti u tabeli ispod) |
| **Loop coverage** | Da | / | `NoReservations_ReturnsEmptySet` (0 iteracija), `NullFrizer_ReturnsReservationSlot` (1), `MultipleReservations_ReturnsAllSlots` (više), `ReturnsAllSlots` (60 min), `FortyFiveMinuteService_ReturnsTwoSlots` (45 min) |
| **Data flow coverage** | Da | / | `FortyFiveMinuteService_ReturnsTwoSlots`, `MultipleReservations_ReturnsAllSlots`, `OverlappingReservations_ReturnsUniqueSlot` (def-use: `pocetakDana`, `krajDana`, `rezervacije`, `brojTermina`, `zauzeto`) |
| **Path coverage** | Ne | Beskonačan (praktično neograničen) broj puteva zbog petlji; umjesto toga primijenjen basis path testing (7 nezavisnih putanja). | - |

*(Svi nazivi testova imaju prefiks `ZauzetiTermini_`.)*

**MC/DC matrica** za uslov `A && (B || C) && D && E`, gdje je A = `!otkazana`, B = `frizerId == null`, C = `r.frizerId == frizerId`, D = `datum >= pocetakDana`, E = `datum < krajDana`. Oznaka `–` znači da se uslov ne evaluira zbog kratkospojnog izvršavanja.

| Test | A | B | C | D | E | Ishod |
| :--- | :-: | :-: | :-: | :-: | :-: | :-: |
| `MatchingFrizer_ReturnsReservationSlot` | T | F | T | T | T | T |
| `NullFrizer_ReturnsReservationSlot` | T | T | F | T | T | T |
| `CancelledReservation_ReturnsEmptySet` | F | – | – | – | – | F |
| `DifferentFrizer_ReturnsEmptySet` | T | F | F | – | – | F |
| `ReservationBeforeDate_ReturnsEmptySet` | T | F | T | F | – | F |
| `ReservationAtNextDay_ReturnsEmptySet` | T | F | T | T | F | F |

Parovi nezavisnosti (isti ostali uslovi, ishod se mijenja samo zbog promjene tog uslova): 

| Uslov | Par testova (ishod `true` / `false`) | Napomena |
| :---: | :--- | :--- |
| **A** | `MatchingFrizer` / `Cancelled` | Isti ostali uslovi; mijenja se samo `!otkazana` |
| **B** | `NullFrizer` / `DifferentFrizer` | C je `false` u oba testa |
| **C** | `MatchingFrizer` / `DifferentFrizer` | B je `false` u oba testa |
| **D** | `MatchingFrizer` / `BeforeDate` | Isti ostali uslovi; mijenja se samo `datum >= pocetakDana` |
| **E** | `MatchingFrizer` / `AtNextDay` | Isti ostali uslovi; mijenja se samo `datum < krajDana` |

### 2.2. Dizajnirani testni slučajevi (Pregled)

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :--- | :--- |
| **TC-01** | `ZauzetiTermini_NullFrizer_ReturnsReservationSlot` | `frizerId = null`; aktivna rezervacija 30 min u 10:00 | `{"10:00"}` | P1: D1(da) → D2(da) → D4(da) → D5(da) → D6(da) → D6(ne) → D5(ne) |
| **TC-02** | `ZauzetiTermini_CancelledReservation_ReturnsEmptySet` | rezervacija na traženi datum, `otkazana = true` | prazan skup | P2: D1(ne) → D5(ne) |
| **TC-03** | `ZauzetiTermini_DifferentFrizer_ReturnsEmptySet` | rezervacija frizera `frizer-2`, upit `frizer-1` | prazan skup | P3: D1(da) → D2(ne) → D3(ne) → D5(ne) |
| **TC-04** | `ZauzetiTermini_ReservationBeforeDate_ReturnsEmptySet` | aktivna rezervacija dan prije datuma | prazan skup | P4: D4(ne, `< pocetakDana`) → D5(ne) |
| **TC-05** | `ZauzetiTermini_ReservationAtNextDay_ReturnsEmptySet` | aktivna rezervacija na početku sljedećeg dana | prazan skup | P5: gornja granica (ne, `>= krajDana`) → D5(ne) |
| **TC-06** | `ZauzetiTermini_NoReservations_ReturnsEmptySet` | prazna baza | prazan skup | P6: Kraj Where → D5(ne), 0 iteracija |
| **TC-07** | `ZauzetiTermini_ReturnsAllSlots` (postojeći) | aktivna rezervacija 60 min u 10:00 | `{"10:00","10:30"}` | P7: D5(da) → D6(da) → D6(da) → D6(ne) → D5(ne) |
| **TC-08** | `ZauzetiTermini_FortyFiveMinuteService_ReturnsTwoSlots` | rezervacija 45 min u 12:00 | `{"12:00","12:30"}` (`Math.Ceiling(45/30.0)=2`) | P7 + algoritam zaokruživanja |
| **TC-09** | `ZauzetiTermini_MultipleReservations_ReturnsAllSlots` | 30 min u 10:00 i 60 min u 11:00 | `{"10:00","11:00","11:30"}` | D5 petlja s više iteracija |
| **TC-10** | `ZauzetiTermini_OverlappingReservations_ReturnsUniqueSlot` | dvije rezervacije u 10:00 (30 min) | `{"10:00"}` (HashSet uklanja duplikat) | D5(da) ×2 → D6 → D5(ne) |
| **TC-11** | `ZauzetiTermini_MatchingFrizer_ReturnsReservationSlot` | `frizerId = "frizer-1"`, rezervacija istog frizera, 30 min u 10:00 | `{"10:00"}` | Dodatna putanja: D1(da) → D2(ne) → D3(da) → D4(da) → D5(da) → D6(da) → D6(ne) → D5(ne) |

### 2.3. Dokaz izvršavanja i pokrivenosti
 **Screenshot Test Runner-a i Code Coverage alata:**

  ![Terminal: testovi klase RezervacijaControllerTests (17/17)](dodatak_izvjestaju/amela_obhodas/white_box_testovi_prolaze.png)
  ![Test Explorer](dodatak_izvjestaju/amela_obhodas/zauzeti_termini_testovi_prolaze.png)
  ![Coverage](dodatak_izvjestaju/amela_obhodas/coverage_rezervacije.png)
  ![Code Metrics testne klase (TC-11)](dodatak_izvjestaju/amela_obhodas/code_metrics_testovi_mcdc.png)
  ![Terminal: svi testovi u rješenju (141/141)](dodatak_izvjestaju/amela_obhodas/testovi_svi.png)

 
Rezultat: svi testovi u `RezervacijaControllerTests` prolaze (17/17; 141/141 na nivou rješenja), od čega se 11 odnosi direktno na `ZauzetiTermini`. Za metodu `ZauzetiTermini` ReportGenerator prikazuje 100 % pokrivenosti linija i grana. ReportGenerator navodi kompleksnost 4 (lambda izraz u LINQ filteru ne prevodi se u uslovne skokove), pa je mjerodavna vrijednost 7 iz Code Metrics; 100 % grana odnosi se samo na grane vidljive u prevedenom kodu, a kombinacije uslova u filteru pokrivene su gore opisanom MC/DC matricom.

---

## 3. Code Tuning (Optimizacija performansi)

 **Alat korišten za mjerenje:** BenchmarkDotNet v0.15.8 s `[MemoryDiagnoser]`, Release konfiguracija (.NET 10.0.16, X64 RyuJIT), EF Core InMemory; 10 / 100 / 1000 rezervacija, broj mjernih iteracija po konfiguraciji N = 22–100 (određuje BenchmarkDotNet uz warmup).

**Implementacija:** svaka tehnika izdvojena je kao zasebna numerisana metoda (`ZauzetiTermini1`, `ZauzetiTermini2`, `ZauzetiTermini3`) u odgovarajućem commitu, a u benchmark projektu `SakuraWeb.Benchmarks` mjere se metode `PocetnaVerzija`, `TuningJedan`, `TuningDva` i `TuningTri` nad identičnim skupom podataka: 3 usluge (30, 45 i 60 min), N aktivnih rezervacija istog dana (početak između 08:00 i 17:30) i 3 frizera. Benchmark ne prosljeđuje `frizerId` (filter po frizeru ne mijenja rezultat kada je `frizerId = null`), pa upit sadrži samo uslove otkazivanja i granica dana.

### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

Vrijednosti vremena i memorije su za opterećenje od **1000 rezervacija** (ostala opterećenja ispod tabele).

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline (prije tuninga)** | `aefa4d7` | Početno stanje metode (`Include`, `HashSet<string>`), dodan benchmark projekat. | 2470,65 µs | 1556,88 KB | 7 | 54 |
| **1. Projekcija potrebnih kolona (query projection)** | `59a63c6` | `Include(usluga)` zamijenjen `Select` projekcijom samo `vrijemeTermina` i `trajanje`. | 1984,24 µs | 1331,64 KB | 7 | 54 |
| **2. Odloženo formatiranje stringova** | `02c4f74` | `HashSet<string>` zamijenjen `HashSet<TimeSpan>`, formatiranje samo jedinstvenih termina na kraju. | 1943,36 µs | 1280,99 KB | 7 | 52 |
| **3. Inkrementalno pomjeranje intervala (loop-invariant code motion)** | `491a26b` | Korak od 30 min kreira se jednom izvan petlje, a vrijeme se uvećava sabiranjem umjesto `FromMinutes(30 * i)`. | 1778,01 µs | 1280,88 KB | 7 | 52 |

Ostala opterećenja (Mean / Allocated):

| Broj rez. | Baseline | Tuning 1 | Tuning 2 | Tuning 3 |
| :---: | :---: | :---: | :---: | :---: |
| 10 | 81,62 µs / 27,54 KB | 82,90 µs / 26,56 KB | 82,27 µs / 27,30 KB | 94,69 µs / 27,30 KB (RatioSD 0,15 – u granicama mjerne nesigurnosti) |
| 100 | 304,10 µs / 166,84 KB | 264,85 µs / 145,69 KB (N=22) | 222,20 µs / 141,70 KB | 221,56 µs / 141,70 KB |

**Dokazi:**

![BenchmarkDotNet](dodatak_izvjestaju/amela_obhodas/tuning_benchmark_rezultati.png)
*Slika 1: Rezultati BenchmarkDotNet mjerenja vremena izvršavanja i alocirane memorije za sve faze (10 / 100 / 1000 rezervacija).*

![Tuning 1 metrike](dodatak_izvjestaju/amela_obhodas/tuning1_code_metrics.png)
*Slika 2: Code Metrics za `ZauzetiTermini1` (projekcija kolona pomoću `Select` umjesto `Include`) — $V(G)=7$, MI=54.*

![Tuning 2 metrike](dodatak_izvjestaju/amela_obhodas/tuning2_code_metrics.png)
*Slika 3: Code Metrics za `ZauzetiTermini2` (`HashSet<TimeSpan>` i odloženo formatiranje stringova) — $V(G)=7$, MI=52.*

![Tuning 3 metrike](dodatak_izvjestaju/amela_obhodas/tuning3_code_metrics.png)
*Slika 4: Code Metrics za `ZauzetiTermini3` (inkrementalno pomjeranje intervala od 30 min) — $V(G)=7$, MI=52.*

### 3.2. Diskusija (Performanse vs. Kvalitet koda)
 **Git commit hash sa implementiranim promjenama:** `ae0bb19`

 **Kratka analiza (maksimalno 4 rečenice):** Pri 1000 rezervacija vrijeme je smanjeno za 28,03% (2470,65 → 1778,01 µs), a alocirana memorija za 18 % (1556,88 → 1280,88 KB), dok pri 10 rezervacija dominira fiksni overhead pa razlike nisu značajne. McCabe ostaje 7 jer nijedna tehnika nije mijenjala kontrolni tok (nema novih `if`, petlji ni logičkih operatora). MI pada sa 54 na 52 nakon Tuninga 2 zato što završni `.Select(...).ToHashSet()` i dodatne deklaracije povećavaju broj izvršnih linija (14 → 17) i Halsteadov volumen. Optimizacija je skratila vrijeme izvršavanja, ali je blago narušila održivost koda, što opravdava naknadni refaktoring.

---

## 4. Refaktoring

 **Finalni Git commit hash (nakon refaktoringa):** `d2da762`

### 4.1. Pregled refaktoring koraka po checklisti 

### 4.1. Pregled refaktoring koraka po checklisti 

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | Extract a routine (Izdvojiti metodu), commit `0e5a7c0` | Extract a routine (Routine Level Refactorings); A loop is too long or too deeply nested | Petlje `foreach`/`for` za računanje 30-minutnih slotova izdvojene iz `ZauzetiTermini`. |
| **2.** | Replace a traditional record with a data class + Extract a routine, commit `8ff19a2` | Replace a traditional record with a data class (Data Level Refactorings); Related data items that are used together are not organized into classes; Separate query operations from modification operations | Uveden `private sealed record RezervacijaZaObradu(DateTime VrijemeTermina, int TrajanjeUsluge)` u koji EF upit direktno projicira podatke, a algoritam je u statičkoj metodi `IzracunajZauzeteSlotove` koja ne zavisi od `_context`. |
| **3.** | Testovi prije i poslije svake izmjene | Spasiti kod kada se startuje sa refaktoringom; Napraviti česte tačke provjere; Raditi pojedinačno refaktoringe; Retest; Dodati testne slučajeve | Svi testovi prolaze prije i poslije svakog koraka; refaktoring je u zasebnim commitovima. |
| **4.** | Ograničenje obima | Održavati opseg refaktoringa malim; Make a parking lot | Refaktorirane samo `ZauzetiTermini` i jedna pomoćna metoda; dupliciranje filtera u `Create` i `VratiCreateView` nije dirano i ostavljeno je na *parking lot* listi. |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

Metoda `ZauzetiTermini`:

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | 7 | 5 | -2 |
| **Broj linija koda (LOC)** | 42 (izvršnih 17) | 32 (izvršnih 11) | -10 (izvršnih -6) |
| **Indeks održavanja (MI)** | 52 | 57 | +5 |
| Class Coupling | 21 | 21 | 0 (18 nakon koraka 1) |

Nova metoda `IzracunajZauzeteSlotove`: $V(G)=3$, MI = 64, Class Coupling = 6, 25 linija izvornog (8 izvršnog) koda.
Na nivou klase `RezervacijaController`: CC 55 → 56, MI 57 → 58, LOC 444 → 460 (zbog nove metode i record-a).

 **Screenshotovi stanja Code Metrics alata:**

  ![Poslije tuninga](dodatak_izvjestaju/amela_obhodas/refaktoring_0_poslije_tuninga.png)
  ![Poslije koraka 1](dodatak_izvjestaju/amela_obhodas/refaktoring_1_medukorak.png)
  ![Finalno stanje](dodatak_izvjestaju/amela_obhodas/refaktoring_2_zavrsno.png)

### 4.3. Zaključak o refaktoringu
 **Kratka analiza (maksimalno 3 rečenice):** Izdvajanjem algoritma preračunavanja iz metode koja pristupa bazi $V(G)$ metode `ZauzetiTermini` pao je sa 7 na 5, a MI porastao sa 52 na 57, uz kraću metodu (42 → 32 linije) i novu metodu s MI = 64 koja ne zavisi od baze. Zbirne metrike klase blago rastu (CC 55 → 56), jer dekompozicija ne uklanja uslove grananja, već ih raspoređuje na manje cjeline sa 5 i 3 putanje umjesto 7. Rezultat je čitljiviji, modularniji i lakše testabilan kod uz potpuno očuvano ponašanje.
