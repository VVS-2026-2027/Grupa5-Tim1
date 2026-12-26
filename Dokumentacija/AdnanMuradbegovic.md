# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** [Adnan Muradbegović]
* **Broj indeksa:** [19928]
* **Tim / Grupa:** [Grupa 5-Tim 1] 
* **Analizirana metoda:** `ProizvodiController.Create(Proizvod, IFormFile?, int[], int[])` 

---

## 1. McCabe metrika i kontrolni graf 

**Početni Git commit hash (baseline):** `[62b1b12]`

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | `[8]` | `[8]` | `[Identično; V(G) = E - N + 2 = 20 - 14 + 2 = 8;]` |
| **Broj linija koda (LOC)** | - | `[48]` | - |
| **Indeks održavanja (MI)** | - | `[48]` | - |
| **Dubina nasljeđivanja / Coupling** | - | `[3/13]` | - |

### 1.2. Kontrolni graf i IDE Code Metrics
* **Rukom nacrtan kontrolni graf (CFG):** 

  ![Kontrolni graf](dodatak_izvjestaju/adnan_muradbegovic/graf.jpg)

* **Screenshot IDE Code Metrics alata:**
![alt text](dodatak_izvjestaju/adnan_muradbegovic/metrics.png)

* **Raspisane putanje u kontrolom grafu:** 

* P1 (ModelState nije validan – proizvod se ne sprema, vraća se forma): 1 -> 13 -> 14

* P2 (validan model, bez slike, benefitIds i sastojakIds su null): 1 -> 2 -> 5 -> 6 -> 9 -> 12 -> 14

* P3 (slika postoji, ali je prazna – slika.Length = 0, grana 3 -> 5): 1 -> 2 -> 3 -> 5 -> 6 -> 9 -> 12 -> 14

* P4 (slika postoji i nije prazna – upload slike): 1 -> 2 -> 3 -> 4 -> 5 -> 6 -> 9 -> 12 -> 14

* P5 (benefitIds je prazan niz – 0 iteracija petlje benefita): 1 -> 2 -> 5 -> 6 -> 7 -> 9 -> 12 -> 14

* P6 (benefitIds sadrži jedan ID – 1 iteracija petlje benefita): 1 -> 2 -> 5 -> 6 -> 7 -> 8 -> 7 -> 9 -> 12 -> 14

* P7 (sastojakIds je prazan niz – 0 iteracija petlje sastojaka): 1 -> 2 -> 5 -> 6 -> 9 -> 10 -> 12 -> 14

* P8 (sastojakIds sadrži jedan ID – 1 iteracija petlje sastojaka): 1 -> 2 -> 5 -> 6 -> 9 -> 10 -> 11 -> 10 -> 12 -> 14

* P9 (slika, više benefita i više sastojaka – sve grane i više iteracija obje petlje): 1 -> 2 -> 3 -> 4 -> 5 -> 6 -> 7 -> 8 -> 7 -> 8 -> 7 -> 9 -> 10 -> 11 -> 10 -> 11 -> 10 -> 12 -> 14

### 1.3. Diskusija kvaliteta koda
 **Kratka analiza (maksimalno 3 rečenice):** `[Radi se o metodi niske ciklomatičke kompleksnosti. To znači da je jednostavna za održavanje i testiranje. Zapravo, kompleksnost joj je samo za jedan viša od minimalne smislene za ovaj zadatak.]`

---

## 2. White-box testiranje

 **Git commit hash sa implementiranim testovima:** `[a224aa4]`

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) | Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :--- |
| **Statement coverage** | `[Da]` | — | `[Create_InvalidModelState_ReturnsViewWithoutSaving, Create_ImageAndMultipleLinks_SavesEverything]` |
| **Branch (Decision) coverage** | `[Da]` | — | `[Create_InvalidModelState_ReturnsViewWithoutSaving, Create_NoImageAndNullIds_SavesProductWithoutLinks, Create_EmptyImage_SavesProductWithoutUpload, Create_ImageAndMultipleLinks_SavesEverything]` |
| **Condition coverage** | `[Da]` | — | `[Create_NoImageAndNullIds_SavesProductWithoutLinks, Create_EmptyImage_SavesProductWithoutUpload, Create_ValidImage_UploadsFileAndSetsImagePath]` |
| **MCDC coverage** | `[Da]` | — | `[Create_NoImageAndNullIds_SavesProductWithoutLinks, Create_EmptyImage_SavesProductWithoutUpload, Create_ValidImage_UploadsFileAndSetsImagePath]` |
| **Loop coverage** | `[Da]` | — | `[Create_EmptyBenefitIds_SavesNoBenefitLinks, Create_OneBenefitId_SavesOneBenefitLink, Create_EmptySastojakIds_SavesNoIngredientLinks, Create_OneSastojakId_SavesOneIngredientLink, Create_ImageAndMultipleLinks_SavesEverything]` |
| **Data flow coverage** | `[Da]` | — | `[Create_ValidImage_UploadsFileAndSetsImagePath, Create_OneBenefitId_SavesOneBenefitLink, Create_OneSastojakId_SavesOneIngredientLink, Create_ImageAndMultipleLinks_SavesEverything]` |
| **Path coverage** | `[Ne]` | `[Beskonačan broj puteva zbog dvije foreach petlje; umjesto toga primijenjen basis path testing – 8 nezavisnih putanja P1–P8 (V(G) = 8) uz dodatnu putanju P9.]` | — |

### 2.2. Dizajnirani testni slučajevi (Pregled)

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :--- | :--- |
| **TC-01** | `Create_InvalidModelState_ReturnsViewWithoutSaving` | `ModelState` sa greškom; slika, `benefitIds = [1]`, `sastojakIds = [1]` | `ViewResult` sa istim proizvodom i `ViewData` listama benefita i sastojaka; ništa se ne sprema u bazu | **P1**: `1 -> 13 -> 14` |
| **TC-02** | `Create_NoImageAndNullIds_SavesProductWithoutLinks` | validan proizvod; `slika = null`, `benefitIds = null`, `sastojakIds = null` | `RedirectToActionResult` na `Index`; proizvod spremljen bez slike i bez veza | **P2**: `1 -> 2 -> 5 -> 6 -> 9 -> 12 -> 14` |
| **TC-03** | `Create_EmptyImage_SavesProductWithoutUpload` | validan proizvod; slika sa `Length = 0` | proizvod spremljen, `slikaPutanja = null`, folder `img` se ne kreira | **P3**: `1 -> 2 -> 3 -> 5 -> 6 -> 9 -> 12 -> 14` |
| **TC-04** | `Create_ValidImage_UploadsFileAndSetsImagePath` | validan proizvod; slika `proizvod.jpg` sa 4 bajta | fajl zapisan u `img` sa istim sadržajem; `slikaPutanja` = ime fajla sa ekstenzijom `.jpg` | **P4**: `1 -> 2 -> 3 -> 4 -> 5 -> 6 -> 9 -> 12 -> 14` |
| **TC-05** | `Create_EmptyBenefitIds_SavesNoBenefitLinks` | validan proizvod; `benefitIds = []` | proizvod spremljen, nema veza sa benefitima (0 iteracija) | **P5**: `1 -> 2 -> 5 -> 6 -> 7 -> 9 -> 12 -> 14` |
| **TC-06** | `Create_OneBenefitId_SavesOneBenefitLink` | validan proizvod; `benefitIds = [2]` | jedna veza `ProizvodBenefit` sa `proizvodId` = ID novog proizvoda i `benefitId = 2` | **P6**: `1 -> 2 -> 5 -> 6 -> 7 -> 8 -> 7 -> 9 -> 12 -> 14` |
| **TC-07** | `Create_EmptySastojakIds_SavesNoIngredientLinks` | validan proizvod; `sastojakIds = []` | proizvod spremljen, nema veza sa sastojcima (0 iteracija) | **P7**: `1 -> 2 -> 5 -> 6 -> 9 -> 10 -> 12 -> 14` |
| **TC-08** | `Create_OneSastojakId_SavesOneIngredientLink` | validan proizvod; `sastojakIds = [1]` | jedna veza `ProizvodSastojak` sa `proizvodId` = ID novog proizvoda i `sastojakId = 1` | **P8**: `1 -> 2 -> 5 -> 6 -> 9 -> 10 -> 11 -> 10 -> 12 -> 14` |
| **TC-09** | `Create_ImageAndMultipleLinks_SavesEverything` | validan proizvod; slika sa 3 bajta, `benefitIds = [1, 2]`, `sastojakIds = [1, 2]` | slika zapisana; po dvije veze sa benefitima i sastojcima za novi proizvod | **P9**: `1 -> 2 -> 3 -> 4 -> 5 -> 6 -> 7 -> 8 -> 7 -> 8 -> 7 -> 9 -> 10 -> 11 -> 10 -> 11 -> 10 -> 12 -> 14` |

### 2.3. Dokaz izvršavanja i pokrivenosti
 **Screenshot Test Runner-a i Code Coverage alata:**
![alt text](dodatak_izvjestaju/adnan_muradbegovic/pokretanje_testova.png)
![alt text](dodatak_izvjestaju/adnan_muradbegovic/pokrivenost.png)
---

## 3. Code Tuning (Optimizacija performansi)

 **Alat korišten za mjerenje:** `[BenchmarkDotNet v0.15.8 sa [MemoryDiagnoser], Release konfiguracija (.NET 10.0.16, X64 RyuJIT), EF Core InMemory; 1000 poziva po iteraciji; broj mjernih iteracija N = 15–94 (određuje BenchmarkDotNet), sve verzije mjerene u istom pokretanju]`


### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline (prije tuninga)** | `[bff7edb]` | Početno stanje metode `Create` | `[136.6 μs]` | `[60.83 KB]` | `[8]` | `[48]` |
| **1. Isključivanje automatskog praćenja promjena (EF Core AutoDetectChanges) – izbjegavanje nepotrebnog posla** | `[adb8926]` | `[Create1 isključuje ChangeTracker.AutoDetectChangesEnabled, pa SaveChangesAsync ne prolazi kroz sve praćene entitete jer se oni samo dodaju.]` | `[108.6 μs]` | `[54.31 KB]` | `[8]` | `[48]` |
| **2. Grupno dodavanje veza (AddRange, batching) uz unaprijed alocirane liste** | `[ab67ac8]` | `[Create2 skuplja veze u liste unaprijed poznatog kapaciteta i dodaje ih u kontekst jednim AddRange pozivom umjesto zasebnog Add za svaku vezu.]` | `[109.4 μs]` | `[54.27 KB]` | `[8]` | `[46]` |
| **3. Oslobađanje praćenih entiteta nakon prvog spremanja (ChangeTracker.Clear) – smanjenje posla u drugom SaveChanges** | `[14ae46a]` | `[Create3 nakon spremanja proizvoda poziva ChangeTracker.Clear(), pa drugi SaveChangesAsync obrađuje samo nove veze, a ne i već spremljeni proizvod.]` | `[99.3 μs]` | `[52.13 KB]` | `[8]` | `[45]` |

### 3.2. Diskusija (Performanse vs. Kvalitet koda)
 **Git commit hash sa implementiranim promjenama:** `[14ae46a]`
 **Kratka analiza (maksimalno 4 rečenice):** `[Code tuning je ubrzao metodu Create sa 136.6 μs na 99.3 μs (-27%) i smanjio alociranu memoriju sa 60.83 KB na 52.13 KB (-14%). Ciklomatska kompleksnost je ostala 8 jer nijedna tehnika nije dodala niti uklonila naredbu grananja. MI (indeks održavanja) je pao sa 48 na 45 jer svaka tehnika dodaje nove linije koda i nove operacije.]`

---

## 4. Refaktoring

 **Finalni Git commit hash (nakon refaktoringa):** `[38aff90]`

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | `[Replace Nested Conditional with Guard Clause]` | `[Statement-level: Replace a complicated conditional / nested if with a guard clause (early return)]` | `[Umjesto da je cijela logika spremanja ugniježđena u if (ModelState.IsValid), Create3 na početku za neispravan model odmah vraća formu, pa glavni tok ide bez dodatnog nivoa uvlačenja.]` |
| **2.** | `[Extract Method]` | `[Routine-level: Extract a routine]` | `[Upload slike izdvojen je u SacuvajSlikuAsync, a dodavanje veza u DodajBenefite i DodajSastojke; uslovi i petlje iz Create3 prešli su u te metode, uz zadržane tuning tehnike (AddRange, unaprijed alocirane liste).]` |
| **3.** | `[Extract Method]` | `[Routine-level: Extract a routine]` | `[Punjenje ViewData lista benefita i sastojaka za prikaz forme izdvojeno je u PripremiPodatkeZaFormu.]` |
| **4.** | `[Replace Magic Number (string) with Named Constant]` | `[Data-level: Replace a magic number/string with a named constant]` | `[Naziv foldera "img" zamijenjen je konstantom FolderSlika.]` |
| **5.** | `[Testovi prije i poslije refaktoringa]` | `[Start and end with passing tests; Add tests before refactoring]` | `[Dodana su 3 testa za Create3 (guard clause, slika sa vezama, prazna slika i null ID-evi); svih 152 testova prolazi.]` |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | `[8]` | `[2]` | `[-6]` |
| **Broj linija koda (LOC)** | `[58]` | `[23]` | `[-35]` |
| **Indeks održavanja (MI)** | `[45]` | `[58]` | `[+13]` |

 **Screenshot finalnog stanja Code Metrics alata:**
  ![Code Metrics nakon refaktoringa](dodatak_izvjestaju/adnan_muradbegovic/metrike_final.PNG)

### 4.3. Zaključak o refaktoringu
 **Kratka analiza (maksimalno 3 rečenice):** `[Kvalitet koda je poboljšan tako što je izvrnuta logika provjere validnosti modela (uslov je promijenjen sa ModelState.IsValid na !ModelState.IsValid) što je omogućilo da se kod prerasporedi i smanji količina ugniježdenih naredbi grananja. Također je dodavanje slike, benefita i sastojaka izdvojeno u zasebne metode. Ciklomatska kompleksnost metode smanjena je sa 8 na 2, LOC sa 58 na 23, a MI (maintainability index, indeks održavanja) je povećan sa 45 na 58.]`
