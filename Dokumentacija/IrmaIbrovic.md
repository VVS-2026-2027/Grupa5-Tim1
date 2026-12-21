# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** [Irma Ibrović]
* **Broj indeksa:** [19593]
* **Tim / Grupa:** [Grupa5/Tim1]
* **Analizirana metoda:** `AnketaController.Preporuka()` 


> **Napomena za studente:** Popunjavajte isključivo polja označena u uglastim zagradama `[...]`. Držite se ograničenja broja rečenica - duži generički tekstovi se neće čitati niti bodovati. Svi dokazi (slike, logovi) moraju biti commitovani u repozitorij u folderu `/dodatak_izvjestaju/ime_studenta`.

---

## 0. Proširenje metode

Metoda Preporuka je proširena tako da prvo provjerava da li su poslani odgovori ispravni i vraća grešku ako je lista prazna ili sadrži nevažeći ID. Zatim učitava odgovore i prolazi kroz njih petljom kako bi sabrala bodove. Nakon toga prolazi kroz proizvode, provjerava kojoj kategoriji pripadaju i za svaku kategoriju bira proizvod čiji su bodovi najbliži ukupnom rezultatu. Na kraju vraća pronađene preporuke. Dodate provjere, petlje i grananja povećale su ciklomatsku kompleksnost metode, a ujedno omogućile jasniju validaciju i odabir proizvoda.

## 1. McCabe metrika i kontrolni graf 

**Početni Git commit hash (baseline):** `[4fa4340]`

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | `[15]` | `[15]` | `[Identicno; V(G) = E - N + 2 = 43 - 30 + 2 = 15;]` |
| **Broj linija koda (LOC)** | - | `[33]` | - |
| **Indeks održavanja (MI)** | - | `[43]` | - |
| **Dubina nasljeđivanja / Coupling** | - | `[3/21]` | - |

### 1.2. Kontrolni graf i IDE Code Metrics
* **Rukom nacrtan kontrolni graf (CFG):** 

  ![Kontrolni graf](dodatak_izvjestaju/irma_ibrovic/graf_slika.jpeg)

* **Screenshot IDE Code Metrics alata:**

 ![Code metrics screenshot](dodatak_izvjestaju/irma_ibrovic/codemetrics.png)

* **Raspisane putanje u kontrolom grafu:** 

* P1 (ulaz odgovorIds je null – rani prekid): 1 -> 3 -> 30

* P2 (ulaz odgovorIds sadrži nevažeći ID $\le 0$): 1 -> 2 -> 3 -> 30

* P3 (validan ulaz, ali nema odgovora niti proizvoda u bazi – 0 iteracija obje petlje): 1 -> 2 -> 4 -> 5 -> 7 -> 8 -> 21 -> 23 -> 24 -> 26 -> 27 -> 29 -> 30

* P4 (prolazak kroz petlju odgovora 5 -> 6 -> 5, nema proizvoda u bazi): 1 -> 2 -> 4 -> 5 -> 6 -> 5 -> 7 -> 8 -> 21 -> 23 -> 24 -> 26 -> 27 -> 29 -> 30

* P5 (pronađen jedan proizvod kategorije Šampon sa manjom razlikom bodova): 1 -> 2 -> 4 -> 5 -> 6 -> 5 -> 7 -> 8 -> 9 -> 10 -> 11 -> 12 -> 20 -> 8 -> 21 -> 22 -> 23 -> 24 -> 26 -> 27 -> 29 -> 30

* P6 (drugi Šampon sa manjom razlikom bodova – grana 11 -> 12): 1 -> 2 -> 4 -> 5 -> 6 -> 5 -> 7 -> 8 -> 9 -> 10 -> 11 -> 12 -> 20 -> 8 -> 9 -> 10 -> 11 -> 12 -> 20 -> 8 -> 21 -> 22 -> 23 -> 24 -> 26 -> 27 -> 29 -> 30

* P7 (pronađen jedan proizvod kategorije Regenerator sa manjom razlikom bodova): 1 -> 2 -> 4 -> 5 -> 6 -> 5 -> 7 -> 8 -> 9 -> 10 -> 13 -> 14 -> 15 -> 20 -> 8 -> 21 -> 23 -> 24 -> 25 -> 26 -> 27 -> 29 -> 30

* P8 (drugi Regenerator sa većom ili jednakom razlikom bodova – grana 14 -> 20): 1 -> 2 -> 4 -> 5 -> 6 -> 5 -> 7 -> 8 -> 9 -> 10 -> 13 -> 14 -> 15 -> 20 -> 8 -> 9 -> 10 -> 13 -> 14 -> 20 -> 8 -> 21 -> 23 -> 24 -> 25 -> 26 -> 27 -> 29 -> 30

* P9 (pronađen proizvod kategorije Maska sa manjom razlikom bodova): 1 -> 2 -> 4 -> 5 -> 6 -> 5 -> 7 -> 8 -> 9 -> 10 -> 13 -> 16 -> 18 -> 19 -> 20 -> 8 -> 21 -> 23 -> 24 -> 26 -> 27 -> 28 -> 29 -> 30

* P10 (pronađen proizvod kategorije Ulje sa manjom razlikom bodova): 1 -> 2 -> 4 -> 5 -> 6 -> 5 -> 7 -> 8 -> 9 -> 10 -> 13 -> 16 -> 17 -> 18 -> 19 -> 20 -> 8 -> 21 -> 23 -> 24 -> 26 -> 27 -> 28 -> 29 -> 30

* P11 (druga Maska ili Ulje sa većom ili jednakom razlikom bodova – grana 18 -> 20): 1 -> 2 -> 4 -> 5 -> 6 -> 5 -> 7 -> 8 -> 9 -> 10 -> 13 -> 16 -> 18 -> 19 -> 20 -> 8 -> 9 -> 10 -> 13 -> 16 -> 17 -> 18 -> 20 -> 8 -> 21 -> 23 -> 24 -> 26 -> 27 -> 28 -> 29 -> 30
 
* P12 (proizvod kategorije koja nije Šampon, Regenerator, Maska ni Ulje – grana 17 -> 20): 1 -> 2 -> 4 -> 5 -> 6 -> 5 -> 7 -> 8 -> 9 -> 10 -> 13 -> 16 -> 17 -> 20 -> 8 -> 21 -> 23 -> 24 -> 26 -> 27 -> 29 -> 30

* P13 (pronađeni Šampon i Regenerator, dok je Maska/Ulje null): 1 -> 2 -> 4 -> 5 -> 6 -> 5 -> 7 -> 8 -> 9 -> 10 -> 11 -> 12 -> 20 -> 8 -> 9 -> 10 -> 13 -> 14 -> 15 -> 20 -> 8 -> 21 -> 22 -> 23 -> 24 -> 25 -> 26 -> 27 -> 29 -> 30

* P14 (pronađeni Šampon i Maska, dok je Regenerator null): 1 -> 2 -> 4 -> 5 -> 6 -> 5 -> 7 -> 8 -> 9 -> 10 -> 11 -> 12 -> 20 -> 8 -> 9 -> 10 -> 13 -> 16 -> 18 -> 19 -> 20 -> 8 -> 21 -> 22 -> 23 -> 24 -> 26 -> 27 -> 28 -> 29 -> 30

* P15 (pronađene sve tri preporuke: Šampon, Regenerator i Maska/Ulje): 1 -> 2 -> 4 -> 5 -> 6 -> 5 -> 7 -> 8 -> 9 -> 10 -> 11 -> 12 -> 20 -> 8 -> 9 -> 10 -> 13 -> 14 -> 15 -> 20 -> 8 -> 9 -> 10 -> 13 -> 16 -> 18 -> 19 -> 20 -> 8 -> 21 -> 22 -> 23 -> 24 -> 25 -> 26 -> 27 -> 28 -> 29 -> 30

### 1.3. Diskusija kvaliteta koda
 **Kratka analiza (maksimalno 3 rečenice):** `[Dobijena McCabe ciklomatska kompleksnost od $V(G) = 15$ spada u zonu povišene kompleksnosti (između 10 i 20), što ukazuje na potrebu za pojačanom kontrolom i podjelom metode radi lakšeg održavanja. Veliki broj ugniježdenih uslovnih grananja i ponavljajuće logike za odabir proizvoda po kategorijama otežava čitljivost i zahtijeva najmanje 15 nezavisnih testnih slučajeva za postizanje potpunog obuhvata grana. Refaktorisanjem metode (izdvajanjem validacije i pretrage najboljeg proizvoda po kategoriji u zasebne pomoćne metode) značajno bi se smanjila kompleksnost i povećala testabilnost koda.]`

---

## 2. White-box testiranje

 **Git commit hash sa implementiranim testovima:** `[740e5d7]`

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) | Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :--- |
| **Statement coverage** | `[Da]` | — | `[Preporuka_NullAnswerIds_ReturnsBadRequest (uz ostale testove koji zajedno izvršavaju sve linije metode)]` |
| **Branch (Decision) coverage** | `[Da]` | — | `[Preporuka_ValidAnswerIds_ContinuesToRecommendationCalculation, Preporuka_CloserShampooReplacesFartherCandidate, Preporuka_FartherShampooDoesNotReplaceCloserCandidate]` |
| **Condition coverage** | `[Da]` | — | `[Preporuka_NullAnswerIds_ReturnsBadRequest, Preporuka_NegativeAnswerId_ReturnsBadRequest, Preporuka_MaskaCategory_SelectsMaskClosestToScore, Preporuka_UljeCategory_ReachesSharedMaskaUljeBranch]` |
| **MCDC coverage** | `[Da]` | — | `[Preporuka_NullAnswerIds_ReturnsBadRequest, Preporuka_NegativeAnswerId_ReturnsBadRequest, Preporuka_ValidAnswerIds_ContinuesToRecommendationCalculation, Preporuka_MaskaCategory_SelectsMaskClosestToScore, Preporuka_UljeCategory_ReachesSharedMaskaUljeBranch]` |
| **Loop coverage** | `[Da]` | — | `[Preporuka_NoMatchingAnswers_CalculatesRecommendationForZeroPoints, Preporuka_MultipleAnswers_SumsAllPointsBeforeSelectingProduct]` |
| **Data flow coverage** | `[Da]` | — | `[Preporuka_MultipleAnswers_SumsAllPointsBeforeSelectingProduct]` |
| **Path coverage** | `[Da]` | — | `[Preporuka_MissingCategories_OmitsMissingRecommendations (uz ostale testove koji pokrivaju nezavisne izvršne puteve metode)]` |

### 2.2. Dizajnirani testni slučajevi (Pregled)

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :--- | :--- |
| **TC-01** | `Preporuka_NullAnswerIds_ReturnsBadRequest` | `odgovorIds = null` | `BadRequestObjectResult` sa porukom `"Odabrani odgovori nisu ispravni."` | **P1**: `1 -> 3 -> 30` |
| **TC-02** | `Preporuka_NegativeAnswerId_ReturnsBadRequest` | `odgovorIds = [-1]` | `BadRequestObjectResult` sa porukom o neispravnim odgovorima | **P2**: `1 -> 2 -> 3 -> 30` |
| **TC-03** | `Preporuka_ValidAnswerIds_ContinuesToRecommendationCalculation` | `odgovorIds = [1]; odgovor 1 ima 2 boda; Šampon ima poeniPr = 2` | `JsonResult` sa tačno jednom preporukom za Šampon | **P5**: `1 -> 2 -> 4 -> 5 -> 6 -> 5 -> 7 -> 8 -> 9 -> 10 -> 11 -> 12 -> 20 -> 8 -> 21 -> 22 -> 23 -> 24 -> 26 -> 27 -> 29 -> 30` |
| **TC-04** | `Preporuka_NoMatchingAnswers_CalculatesRecommendationForZeroPoints` | `odgovorIds = [999]; nema odgovora sa tim ID-em; Šampon ima poeniPr = 0` | `JsonResult` sa Šamponom za nula bodova | **P5 – grana Šampon** (petlja odgovora 0 iteracija): `1 -> 2 -> 4 -> 5 -> 7 -> 8 -> 9 -> 10 -> 11 -> 12 -> 20 -> 8 -> 21 -> 22 -> 23 -> 24 -> 26 -> 27 -> 29 -> 30` |
| **TC-05** | `Preporuka_MultipleAnswers_SumsAllPointsBeforeSelectingProduct` | `odgovorIds = [1, 2]; odgovori imaju 1 i 3 boda; Regenerator ima poeniPr = 4` | `JsonResult` sa proizvodom `Proizvod sa četiri boda` | **P7 – grana Regenerator** (petlja odgovora 2 iteracije): `1 -> 2 -> 4 -> 5 -> 6 -> 5 -> 6 -> 5 -> 7 -> 8 -> 9 -> 10 -> 13 -> 14 -> 15 -> 20 -> 8 -> 21 -> 23 -> 24 -> 25 -> 26 -> 27 -> 29 -> 30` |
| **TC-06** | `Preporuka_CloserShampooReplacesFartherCandidate` | `ukupno bodova = 3; Šamponi imaju poeniPr = 8 i 4` | vraća bliži Šampon sa poeniPr = 4 umjesto Šampona sa poeniPr = 8 | **P6**: `1 -> 2 -> 4 -> 5 -> 6 -> 5 -> 7 -> 8 -> 9 -> 10 -> 11 -> 12 -> 20 -> 8 -> 9 -> 10 -> 11 -> 12 -> 20 -> 8 -> 21 -> 22 -> 23 -> 24 -> 26 -> 27 -> 29 -> 30` |
| **TC-07** | `Preporuka_FartherShampooDoesNotReplaceCloserCandidate` | `ukupno bodova = 3; Šamponi imaju poeniPr = 3 i 9` | vraća prvi, najbliži Šampon sa poeniPr = 3 | **P5/P6 – grana Šampon** (drugi kandidat se odbacuje): `1 -> 2 -> 4 -> 5 -> 6 -> 5 -> 7 -> 8 -> 9 -> 10 -> 11 -> 12 -> 20 -> 8 -> 9 -> 10 -> 11 -> 20 -> 8 -> 21 -> 22 -> 23 -> 24 -> 26 -> 27 -> 29 -> 30` |
| **TC-08** | `Preporuka_MaskaCategory_SelectsMaskClosestToScore` | `ukupno bodova = 2; Maska ima poeniPr = 6 i 2; Ulje ima poeniPr = 1` | vraća bližu Masku sa poeniPr = 2 | **P9/P10/P11 – grane Maska i Ulje**: `1 -> 2 -> 4 -> 5 -> 6 -> 5 -> 7 -> 8 -> 9 -> 10 -> 13 -> 16 -> 18 -> 19 -> 20 -> 8 -> 9 -> 10 -> 13 -> 16 -> 18 -> 19 -> 20 -> 8 -> 9 -> 10 -> 13 -> 16 -> 17 -> 18 -> 20 -> 8 -> 21 -> 23 -> 24 -> 26 -> 27 -> 28 -> 29 -> 30` |
| **TC-09** | `Preporuka_UljeCategory_ReachesSharedMaskaUljeBranch` | `ukupno bodova = 5; Ulje ima poeniPr = 5` | vraća proizvod `Odabrano ulje` | **P10**: `1 -> 2 -> 4 -> 5 -> 6 -> 5 -> 7 -> 8 -> 9 -> 10 -> 13 -> 16 -> 17 -> 18 -> 19 -> 20 -> 8 -> 21 -> 23 -> 24 -> 26 -> 27 -> 28 -> 29 -> 30` |
| **TC-10** | `Preporuka_MissingCategories_OmitsMissingRecommendations` | `odgovorIds = [1]; poeni = 1; baza ima samo Ulje sa poeniPr = 1` | `JsonResult` sa jednom preporukom, bez `sampon` i `regenerator` preporuka | **P10**: `1 -> 2 -> 4 -> 5 -> 6 -> 5 -> 7 -> 8 -> 9 -> 10 -> 13 -> 16 -> 17 -> 18 -> 19 -> 20 -> 8 -> 21 -> 23 -> 24 -> 26 -> 27 -> 28 -> 29 -> 30` |

### 2.3. Dokaz izvršavanja i pokrivenosti
 **Screenshot Test Runner-a i Code Coverage alata:**
 ![Test Runner](dodatak_izvjestaju/irma_ibrovic/test-runner.png)
![Code Coverage](dodatak_izvjestaju/irma_ibrovic/code-coverage.png)

---

## 3. Code Tuning (Optimizacija performansi)

 **Alat korišten za mjerenje:** `[BenchmarkDotNet]`


### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline (prije tuninga)** | f513b0b | Početno stanje metode. | 415.6 μs | 309.78 KB | 15 | 43 |
| **1. Tuning podataka i petlji (`AsNoTracking` + `SumAsync`)** | ab840de | Bodovi se sabiraju direktno upitom bez učitavanja liste odgovora i ručne petlje. | 293.5 μs | 210.55 KB | 14 | 44 |
| **2. Tuning logičkih izraza i alokacija liste** | 4cb8377 | Validacija koristi `for` petlju s ranim prekidom, a preporuke se dodaju u unaprijed alociranu listu; čitanje proizvoda koristi `AsNoTracking()`. | 251.0 μs | 115.74 KB | 15 | 42 |
| **3. Filtriranje proizvoda prije materijalizacije** | fb65e55 | EF upit učitava samo proizvode iz kategorija koje mogu biti preporučene. | 201.2 μs | 65.69 KB | 18 | 41 |

### 3.2. Diskusija (Performanse vs. Kvalitet koda)
 **Git commit hash sa implementiranim promjenama:** ec5a362
 **Kratka analiza (maksimalno 4 rečenice):** U benchmarku sa 100 odgovora i 103 proizvoda, vrijeme izvršavanja i alokacije memorije smanjivale su se kroz svaku fazu, uz najbolje performanse u P3. P1 je blago poboljšao i metrike kvaliteta koda, ali složenost raste, a indeks održavanja opada u P2 i naročito P3, što predstavlja kompromis između brzine i održivosti. P3 rezultat uključuje sintetičke proizvode s nevažećom kategorijom u benchmark-fixtureu, pa učinak filtriranja ne mora se prenijeti na katalog koji sadrži samo validne kategorije.

---

## 4. Refaktoring

 **Finalni Git commit hash (nakon refaktoringa):** `[unijeti hash]`

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | Extract Method (`FindClosestProducts`, `CreateRecommendationList`) | Routine Level: **Extract a routine** | Odabir najbližih proizvoda i formiranje JSON preporuka izdvojeni su iz akcije u pomoćne rutine. |
| **2.** | Extract boolean validation (`AreAnswerIdsValid`) | Statement Level: **Move a complex boolean expression into a well-named boolean function** | Provjera null liste i neispravnih ID-eva izdvojena je u funkciju jasnog naziva, uz očuvanje istih pravila validacije. |
| **3.** | Replace magic number with named constant (`RecommendationCapacity`) | Data Level: **Replace a magic number with a named constant** | Kapacitet liste preporuka `3` zamijenjen je imenovanom konstantom koja opisuje broj mogućih preporuka.

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | 18 | 5 | -13 |
| **Broj linija koda (LOC)** | 84 | 27 | -57 |
| **Indeks održavanja (MI)** | 41 | 58 | +17 |

 **Screenshot finalnog stanja Code Metrics alata:**
   ![Refactoring](dodatak_izvjestaju/irma_ibrovic/refactoring.png)

### 4.3. Zaključak o refaktoringu
 **Kratka analiza (maksimalno 3 rečenice):** Refaktoring P3 izdvojio je validaciju, odabir proizvoda i formiranje odgovora u jasnije dijelove te zamijenio broj `3` imenovanom konstantom. Prema Code Metrics rezultatima, ciklomatska kompleksnost je pala sa 18 na 5, LOC sa 84 na 27, a indeks održavanja porastao je sa 41 na 58, što pokazuje poboljšanje izmjerenih pokazatelja održivosti. Cilj je postignut bez namjeravane promjene ponašanja metode.
