# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** Zlatan Ljutika
* **Broj indeksa:** 20043
* **Tim / Grupa:** Grupa5-Tim1
* **Analizirana metoda:** `RacunController.Create()` 


> **Napomena za studente:** Popunjavajte isključivo polja označena u uglastim zagradama `[...]`. Držite se ograničenja broja rečenica - duži generički tekstovi se neće čitati niti bodovati. Svi dokazi (slike, logovi) moraju biti commitovani u repozitorij u folderu `/dodatak_izvjestaju/ime_studenta`.

---

## 0. Proširenje metode

<!--U slučaju da je kompleksnost odabrane metode manja od 7, potrebno je proširiti i obrazložiti na koji je način to urađeno. Metoda mora da se kompajlira. -->
Ciklomatska kompleksnost je 6, zato sam proširio metodu s funkcionalnosti da provjeri je li šifra kojom korisnik hoće da se registruje jednostavna šifra koja se nalazi u bazi od 1000000 šifri, koje su preuzete s [repozitorija](https://github.com/danielmiessler/SecLists/blob/master/Passwords/Common-Credentials/Pwdb_top-100000.txt).  

## 1. McCabe metrika i kontrolni graf 

**Početni Git commit hash (baseline):** `b457ef1`

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | `[8]` | `[8]` | `[Identično]` |
| **Broj linija koda (LOC)** | - | `[24]` | - |
| **Indeks održavanja (MI)** | - | `[49]` | - |
| **Dubina nasljeđivanja / Coupling** | - | `[0]` | - |

### 1.2. Kontrolni graf i IDE Code Metrics
* **Rukom nacrtan kontrolni graf (CFG):** 
  ![Kontrolni graf](dodatak_izvjestaju/zlatan_ljutika/McCabe_graf.jpg)
* **Screenshot IDE Code Metrics alata:**
  ![CodeMetricSS](dodatak_izvjestaju/zlatan_ljutika/CodeMetricSS.png)
* **Raspisane putanje u kontrolom grafu:** *(Iz nacrtanog kontrolnog grafa raspisati sve moguće putanje izvršenja koda na osnovu kojih će u nastavku biti kreirani testni slučajevi)*

P1 (Model nije validan): 1 -> 18 -> kraj

P2 (Lozinka je u listi LakeSifre): 1 -> 2 -> 3 -> 4 -> 5 -> Kraj

P3 (LakeSifre je prazna, CreateAsync ne uspije): 1 -> 2 -> 6 -> 7 -> 8 -> 16 -> (17 -> 16)* -> 18 -> Kraj

P4 (Lozinka nije u listi, CreateAsync ne uspije (npr. korisničko ime već postoji)): 1 -> 2 -> 3 -> 2 -> 6 -> 7 -> 8 -> 16 -> (17 -> 16)* -> 18 -> Kraj

P5 (Uspješno kreiranje, korisnik pronađen, uloga postoji): 1 -> 2 -> (3 -> 2)* -> 6 -> 7 -> 8 -> 9 -> 10 -> 11 -> 12 -> 13 -> 14 -> 15 -> Kraj

P6 (Uspješno kreiranje, korisnik pronađen, uloga prazna): 1 -> 2 -> (3 -> 2)* -> 6 -> 7 -> 8 -> 9 -> 10 -> 11 -> 12 -> 13 -> 15 -> Kraj

P7 (Uspješno kreiranje, FindByIdAsync vraća null, uloga postoji): 1 -> 2 -> (3 -> 2)* -> 6 -> 7 -> 8 -> 9 -> 10 -> 13 -> 14 -> 15 -> Kraj



### 1.3. Diskusija kvaliteta koda
 **Kratka analiza (maksimalno 3 rečenice):** `[Ovdje objasniti šta dobijene vrijednosti govore o održivosti i testabilnosti metode.]`
 Ciklomatska kompleksnost je 8, što predstavlja umjereno kompleksnu metodu; Broj linija 24 je relativno malo; Indeks održavanja je 49 što govori da je kod relativno težak za održavananje i da bi se logika trebala pojednostaviti. Možemo zaključiti da metoda nije posve jednostavna za održavati, ali bi mogla biti relativno jednostava za održavati.  

---

## 2. White-box testiranje

 **Git commit hash sa implementiranim testovima:** `1054643`

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) |Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :---: |
| **Statement coverage** | Da | Coverlet: 38/38 izvršivih linija metode `Create` (100%). | `Create_InvalidModel_ReturnsView`; `Create_WeakPassword_ReturnsViewWithoutCreatingUser`; `Create_IdentityCreationFailsWithoutErrors_ReturnsView`; `Create_IdentityCreationFails_AddsEachErrorAndReturnsView`; `Create_ValidUserFoundAfterCreation_UpdatesHashAndAssignsRole`; `Create_ValidUserNotFoundAfterCreation_AssignsRoleAndRedirects` |
| **Branch (Decision) coverage** | Da | Cobertura izvještava 14/14 branch ishoda (100%). P6 iz ručnog CFG-a nije ostvariv kao ulaz u aktuelnom modelu jer `Uloga.ToString()` ne može biti prazan. | Isti testovi kao za statement coverage |
| **Condition coverage** | Da | Cobertura pokriva prijavljene ishode uslova; nema složenih logičkih izraza. Ograničenje P6 je navedeno u 2.2. | `Create_InvalidModel_ReturnsView`; `Create_WeakPassword_ReturnsViewWithoutCreatingUser`; `Create_IdentityCreationFailsWithoutErrors_ReturnsView`; `Create_IdentityCreationFails_AddsEachErrorAndReturnsView`; `Create_ValidUserFoundAfterCreation_UpdatesHashAndAssignsRole`; `Create_ValidUserNotFoundAfterCreation_AssignsRoleAndRedirects` |
| **MCDC coverage** | Ne | Metoda nema složene uslove za zaseban MCDC test; P6 je neizvodiv zbog enum tipa. | — |
| **Loop coverage** | Da | Oba `foreach` ciklusa testirana su sa 0, 1 i 2 iteracijama: `LakeSifre` i `result.Errors`. | `Create_WeakPassword_ReturnsViewWithoutCreatingUser`; `Create_IdentityCreationFailsWithoutErrors_ReturnsView`; `Create_IdentityCreationFails_AddsEachErrorAndReturnsView` |
| **Data flow coverage** | Ne | Nije napravljena potpuna definicija–upotreba matrica; testovi pokrivaju glavne tokove `korisnik`, `result`, `createdUser` i greške. | Testovi `Create_*` navedeni iznad |
| **Path coverage** | Ne | Zbog petlji postoji neograničen broj putanja; ostvarive bazne putanje P1–P5 i P7 su testirane, P6 je neizvodiva. | Testovi TC-01–TC-06 iz tabele 2.2 |


### 2.2. Dizajnirani testni slučajevi (Pregled)

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :--- | :--- |
| **TC-01 (P1)** | `Create_InvalidModel_ReturnsView` | ModelState nevažeći; dodana greška za email. | `ViewResult`; `CreateAsync` se ne poziva. | `1 → 18 → KRAJ` |
| **TC-02 (P2)** | `Create_WeakPassword_ReturnsViewWithoutCreatingUser` | Važeći korisnik; lozinka se nalazi u listi `LakeSifre`. | `ViewResult`; greška dodana uz `lozinka`; `CreateAsync` se ne poziva. | `1 → 2 → 3 → 4 → 5 → KRAJ` |
| **TC-03 (P3)** | `Create_IdentityCreationFailsWithoutErrors_ReturnsView` | Važeći korisnik; prazna lista `LakeSifre`; `CreateAsync` ne uspije i vraća 0 grešaka. | `ViewResult`; nema Identity grešaka u ModelState. | `1 → 2 → 6 → 7 → 8 → 16 → 18 → KRAJ` |
| **TC-04 (P4)** | `Create_IdentityCreationFails_AddsEachErrorAndReturnsView` (Theory: errorCount = 1, 2) | Lozinka ne odgovara dvjema stavkama `LakeSifre`; `CreateAsync` ne uspije sa 1 ili 2 Identity greške. | `ViewResult`; sve Identity greške dodane u ModelState. | `1 → 2 → (3 → 2)* → 6 → 7 → 8 → 16 → (17 → 16)* → 18 → KRAJ` |
| **TC-05 (P5)** | `Create_ValidUserFoundAfterCreation_UpdatesHashAndAssignsRole` | Važeći korisnik; kreiranje uspije; `FindByIdAsync` vrati korisnika; uloga `Frizer`. | Hash kopiran u `lozinka`; `UpdateAsync` i `AddToRoleAsync` pozvani; preusmjeravanje na `Index`. | `1 → 2 → 6 → 7 → 8 → 9 → 10 → 11 → 12 → 13 → 14 → 15 → KRAJ` |
| **P6 (neizvodivo)** | — | Nije moguć ulaz: `ulogaKorisnika` je `Uloga`, a njene vrijednosti imaju neprazan `ToString()`. | Putanja se ne može izvršiti bez promjene modela/produkcijskog uslova; nije dodan lažni test. | Teorijski: `… → 13 → 15`; grana nije dostižna s aktuelnim enumom. |
| **TC-06 (P7)** | `Create_ValidUserNotFoundAfterCreation_AssignsRoleAndRedirects` | Važeći korisnik; kreiranje uspije; `FindByIdAsync` vrati `null`; uloga `Frizer`. | Nema ažuriranja hasha; uloga se dodijeli; preusmjeravanje na `Index`. | `1 → 2 → 6 → 7 → 8 → 9 → 10 → 13 → 14 → 15 → KRAJ` |


### 2.3. Dokaz izvršavanja i pokrivenosti
 **Screenshot Test Runner-a i Code Coverage alata:**
  ![Test Runner](dodatak_izvjestaju/zlatan_ljutika/TestRunner.png)
  ![Code Coverage](dodatak_izvjestaju/zlatan_ljutika/CodeCoverageWB.png)

---

## 3. Code Tuning (Optimizacija performansi)

 **Alat korišten za mjerenje:** `BenchmarkDotNet`


### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline (prije tuninga)** | `e01f993` | Početno stanje metode | ` 226.545 us` | `1.19 KB` | `8` | `49` |
| **1. HashSet lookup** | `26e3295` | `Array se zamjenio s HashMap` | `3.555 us` | `1.19 KB` | `7` | `49` |
| **2. Lazy evaluation + procesni cache** | `0cc8491` | `Create2 koristi thread-safe Lazy<HashSet>; konstruktor ne učitava listu` | `Create1 13.696 ms → Create2 4.253 us` | `8,090.6 KB → 1.77 KB` | `7` | `49` |
| **3. Predodređeni kapacitet** | `012e4c2` | `Create3 koristi Lazy skup; InitLakeSifre3 puni HashSet kapaciteta 100.000 bez privremene liste` | `InitLakeSifre2 10.313 ms → InitLakeSifre3 11.774 ` | `7.90 MB → 5.89 MB` | `7` | `49` |

### 3.2. Diskusija (Performanse vs. Kvalitet koda)
 **Git commit hash sa implementiranim promjenama:** `012e4c2`
 **Kratka analiza (maksimalno 4 rečenice):** `
Veliku razliku u vremenskim perfrmansama je učinila iteracija, koja je implementirala Heširanje kroz hashMap i postigla ubrzanje od 62.23 puta. Lazy evaluation je postigao slične rezultate po pitanju vremenskog i memorijskog utroška, čak i malo sporije i zauzima malo više memorije u odnosu na obicnu HashMap-u nakon prvog paljenja. Predodređena alokacija kapaciteta je pogoršala vremenske i memorijske performanseperformanse.
Sve iteracije u odnosu na baseline imaju vrijednost McCabe metrike 7, umjesto 8 i MI je svima bio pribliznono isti oko 49.
 `

---

## 4. Refaktoring

 **Finalni Git commit hash (nakon refaktoringa):** `d9c44fd`

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | `Rename a variable with a clearer or more informative name` | `Data Level Refactorings` | `BufferSize je preimenovan u LakeSifreReadBufferSize radi jasnijeg značenja.` |
| **2.** | `Combine similar routines by parameterizing them` | `Routine Level Refactorings` | `Create, Create1, Create2 i Create3 koriste zajednički CreateCoreAsync, kojem prosljeđuju statički keširan delegate za svoj lookup.` |
| **3.** | `Extract a routine; Separate query operations from modification operations` | `Routine Level Refactorings` | `Provjera šifre je izdvojena u lookup funkcije, a zajedničko kreiranje Identity korisnika u CreateIdentityUserAsync.` |
| **4.** | `Return as soon as you know the answer instead of assigning a return value within nested if-then-else statements; Consolidate fragments that are duplicated within different parts of a conditional` | `Statement Level Refactorings` | `CreateCoreAsync koristi rane povratke, a RejectWeakPassword centralizira zajedničku ModelState grešku.` |
| **5.** | `Replace a magic number with a named constant` | `Data Level Refactorings` | `u iteraciji 3 kapacitet 100_000 dobio je naziv LakeSifreExpectedCount, umjesto da ostane neobjašnjen broj u konstruktoru skupa.` |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$), Create3** | `7` | `1` | `−6` |
| **Broj linija koda (LOC), Create3** | `23` | `2` | `−21` |
| **Indeks održavanja (MI), Create3** | `49.31` | `86.98` | `+37.67` |

 **Screenshot finalnog stanja Code Metrics alata:**
  ![CodeMetricSS](dodatak_izvjestaju/zlatan_ljutika/FinalniCodeMetricSS.png)

### 4.3. Zaključak o refaktoringu
 **Kratka analiza (maksimalno 3 rečenice):** 
 `Ciklomatsku kompleksnost je drastično smanjio, dok je MI drastično povečao na večini novonastalih metoda, ali te metode se sastoje od 1 linije. Glavna logika se sad umjesto u Create(Korinsik) nalazi u CreateCoreAsync(Korisnik, Func<RacunController, string, bool> weakPasswordCheck) koja je sada mnogo čitljivija od stare Create(Korisnik) metode.`