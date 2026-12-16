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
| **Ciklomatska kompleksnost ($V(G)$)** | `[15]` | `[15]` | `[Identično]` |
| **Broj linija koda (LOC)** | - | `[33]` | - |
| **Indeks održavanja (MI)** | - | `[43]` | - |
| **Dubina nasljeđivanja / Coupling** | - | `[3/21]` | - |

### 1.2. Kontrolni graf i IDE Code Metrics
* **Rukom nacrtan kontrolni graf (CFG):** 
* 
  ![Kontrolni graf](irma_ibrovic/graf_slika.jpeg)

* **Screenshot IDE Code Metrics alata:**
* 
 ![Code metrics screenshot](irma_ibrovic/codemetrics.png)

* **Raspisane putanje u kontrolom grafu:** 
* 
* P1 (ulaz odgovorIds je null – rani prekid): 1 -> 3 -> 30
* 
* P2 (ulaz odgovorIds sadrži nevažeći ID $\le 0$): 1 -> 2 -> 3 -> 30
* 
* P3 (validan ulaz, ali nema odgovora niti proizvoda u bazi – 0 iteracija obje petlje): 1 -> 2 -> 4 -> 5 -> 7 -> 8 -> 21 -> 23 -> 24 -> 26 -> 27 -> 29 -> 30
* 
* P4 (prolazak kroz petlju odgovora 5 -> 6 -> 5, nema proizvoda u bazi): 1 -> 2 -> 4 -> 5 -> 6 -> 5 -> 7 -> 8 -> 21 -> 23 -> 24 -> 26 -> 27 -> 29 -> 30
* 
* P5 (pronađen jedan proizvod kategorije Šampon sa manjom razlikom bodova): 1 -> 2 -> 4 -> 5 -> 6 -> 5 -> 7 -> 8 -> 9 -> 10 -> 11 -> 12 -> 20 -> 8 -> 21 -> 22 -> 23 -> 24 -> 26 -> 27 -> 29 -> 30
* 
* P6 (drugi Šampon sa većom ili jednakom razlikom bodova – grana 11 -> 20): 1 -> 2 -> 4 -> 5 -> 6 -> 5 -> 7 -> 8 -> 9 -> 10 -> 11 -> 12 -> 20 -> 8 -> 9 -> 10 -> 11 -> 20 -> 8 -> 21 -> 22 -> 23 -> 24 -> 26 -> 27 -> 29 -> 30
* 
* P7 (pronađen jedan proizvod kategorije Regenerator sa manjom razlikom bodova): 1 -> 2 -> 4 -> 5 -> 6 -> 5 -> 7 -> 8 -> 9 -> 10 -> 13 -> 14 -> 15 -> 20 -> 8 -> 21 -> 23 -> 24 -> 25 -> 26 -> 27 -> 29 -> 30
* 
* P8 (drugi Regenerator sa većom ili jednakom razlikom bodova – grana 14 -> 20): 1 -> 2 -> 4 -> 5 -> 6 -> 5 -> 7 -> 8 -> 9 -> 10 -> 13 -> 14 -> 15 -> 20 -> 8 -> 9 -> 10 -> 13 -> 14 -> 20 -> 8 -> 21 -> 23 -> 24 -> 25 -> 26 -> 27 -> 29 -> 30
* 
* P9 (pronađen proizvod kategorije Maska sa manjom razlikom bodova): 1 -> 2 -> 4 -> 5 -> 6 -> 5 -> 7 -> 8 -> 9 -> 10 -> 13 -> 16 -> 18 -> 19 -> 20 -> 8 -> 21 -> 23 -> 24 -> 26 -> 27 -> 28 -> 29 -> 30
* 
* P10 (pronađen proizvod kategorije Ulje sa manjom razlikom bodova): 1 -> 2 -> 4 -> 5 -> 6 -> 5 -> 7 -> 8 -> 9 -> 10 -> 13 -> 16 -> 17 -> 18 -> 19 -> 20 -> 8 -> 21 -> 23 -> 24 -> 26 -> 27 -> 28 -> 29 -> 30
* 
* P11 (druga Maska ili Ulje sa većom ili jednakom razlikom bodova – grana 18 -> 20): 1 -> 2 -> 4 -> 5 -> 6 -> 5 -> 7 -> 8 -> 9 -> 10 -> 13 -> 16 -> 18 -> 19 -> 20 -> 8 -> 9 -> 10 -> 13 -> 16 -> 17 -> 18 -> 20 -> 8 -> 21 -> 23 -> 24 -> 26 -> 27 -> 28 -> 29 -> 30
* 
* P12 (proizvod kategorije koja nije Šampon, Regenerator, Maska ni Ulje – grana 17 -> 20): 1 -> 2 -> 4 -> 5 -> 6 -> 5 -> 7 -> 8 -> 9 -> 10 -> 13 -> 16 -> 17 -> 20 -> 8 -> 21 -> 23 -> 24 -> 26 -> 27 -> 29 -> 30
* 
* P13 (pronađen samo Šampon, dok su regenerator i maskaUlje null): 1 -> 2 -> 4 -> 5 -> 6 -> 5 -> 7 -> 8 -> 9 -> 10 -> 11 -> 12 -> 20 -> 8 -> 21 -> 22 -> 23 -> 24 -> 26 -> 27 -> 29 -> 30
* 
* P14 (pronađen samo Regenerator, dok su sampon i maskaUlje null): 1 -> 2 -> 4 -> 5 -> 6 -> 5 -> 7 -> 8 -> 9 -> 10 -> 13 -> 14 -> 15 -> 20 -> 8 -> 21 -> 23 -> 24 -> 25 -> 26 -> 27 -> 29 -> 30
* 
* P15 (pronađene sve tri preporuke: Šampon, Regenerator i Maska/Ulje): 1 -> 2 -> 4 -> 5 -> 6 -> 5 -> 7 -> 8 -> 9 -> 10 -> 11 -> 12 -> 20 -> 8 -> 9 -> 10 -> 13 -> 14 -> 15 -> 20 -> 8 -> 9 -> 10 -> 13 -> 16 -> 18 -> 19 -> 20 -> 8 -> 21 -> 22 -> 23 -> 24 -> 25 -> 26 -> 27 -> 28 -> 29 -> 30

### 1.3. Diskusija kvaliteta koda
 **Kratka analiza (maksimalno 3 rečenice):** `[Dobijena McCabe ciklomatska kompleksnost od $V(G) = 15$ spada u zonu povišene kompleksnosti (između 10 i 20), što ukazuje na potrebu za pojačanom kontrolom i podjelom metode radi lakšeg održavanja. Veliki broj ugniježdenih uslovnih grananja i ponavljajuće logike za odabir proizvoda po kategorijama otežava čitljivost i zahtijeva najmanje 15 nezavisnih testnih slučajeva za postizanje potpunog obuhvata grana. Refaktorisanjem metode (izdvajanjem validacije i pretrage najboljeg proizvoda po kategoriji u zasebne pomoćne metode) značajno bi se smanjila kompleksnost i povećala testabilnost koda.]`

---

## 2. White-box testiranje

 **Git commit hash sa implementiranim testovima:** `[unijeti hash]`

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) |Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :---: |
| **Statement coverage** | `[Da/Ne]` | `[npr. /]` |  
| **Branch (Decision) coverage** | `[Da/Ne]` | `[npr. /]` |  |
| **Condition coverage** | `[Da/Ne]` | `[npr. Nema složenih uslova ili primijenjeno]` | |
| **MCDC coverage** | `[Da/Ne]` | `[npr. Nema složenih uslova ili primijenjeno]` | |
| **Loop coverage** | `[Da/Ne]` | `[npr. Nema petlji]` | |
| **Data flow coverage** | `[Da/Ne]` | `[npr. Nema složenih uslova ili primijenjeno]` | |
| **Path coverage** | `[Da/Ne]` | `[npr. Beskonačan broj puteva zbog petlje]` |  |

### 2.2. Dizajnirani testni slučajevi (Pregled)

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :--- | :--- |
| **TC-01** | `NazivTesta_1` | `[ulaz]` | `[izlaz]` | `[npr. 1 -> 2 -> 4 -> 8]` |
| **TC-02** | `NazivTesta_2` | `[ulaz]` | `[izlaz]` | `[npr. 1 -> 2 -> 3 -> 5 -> 8]` |
| **TC-03** | `[...]` | `[...]` | `[...]` | `[...]` |

### 2.3. Dokaz izvršavanja i pokrivenosti
 **Screenshot Test Runner-a i Code Coverage alata:**
  `(slika)`

---

## 3. Code Tuning (Optimizacija performansi)

 **Alat korišten za mjerenje:** `[npr. BenchmarkDotNet / Stopwatch (navesti broj iteracija)]`


### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline (prije tuninga)** | `[hash]` | Početno stanje metode | `[vrijeme]` | `[memorija]` | `[broj]` | `[broj]` |
| **1. [Naziv tehnike 1]** | `[hash]` | `[šta je urađeno]` | `[vrijeme]` | `[memorija]` | `[broj]` | `[broj]` |
| **2. [Naziv tehnike 2]** | `[hash]` | `[šta je urađeno]` | `[vrijeme]` | `[memorija]` | `[broj]` | `[broj]` |
| **3. [Naziv tehnike 3]** | `[hash]` | `[šta je urađeno]` | `[vrijeme]` | `[memorija]` | `[broj]` | `[broj]` |

### 3.2. Diskusija (Performanse vs. Kvalitet koda)
 **Git commit hash sa implementiranim promjenama:** `[unijeti hash]`
 **Kratka analiza (maksimalno 4 rečenice):** `[Prokomentarisati utjecaj tuninga na brzinu/memoriju i objasniti zašto je došlo do promjene McCabe metrike i Indeksa održavanja.]`

---

## 4. Refaktoring

 **Finalni Git commit hash (nakon refaktoringa):** `[unijeti hash]`

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | `[npr. Extract Method]` | `[npr. Stavka 4 - Preduga metoda]` | `[Izdvojen blok za validaciju u zasebnu metodu]` |
| **2.** | `[npr. Replace Magic Number]` | `[npr. Stavka 12 - Magični brojevi]` | `[Uvedene konstante za koeficijente]` |
| **3.** | `[...]` | `[...]` | `[...]` |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | `[broj]` | `[broj]` | `[npr. -4]` |
| **Broj linija koda (LOC)** | `[broj]` | `[broj]` | `[npr. -12]` |
| **Indeks održavanja (MI)** | `[broj]` | `[broj]` | `[npr. +15]` |

 **Screenshot finalnog stanja Code Metrics alata:**
  `(slika)`

### 4.3. Zaključak o refaktoringu
 **Kratka analiza (maksimalno 3 rečenice):** `[Kako je refaktoring utjecao na čitljivost i metrike?]`
