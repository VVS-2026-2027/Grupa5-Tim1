# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** Zlatan Ljutika
* **Broj indeksa:** 20043
* **Tim / Grupa:** Grupa5-Tim1
* **Analizirana metoda:** `RacunController.Create(Korisnik korisnik)` 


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
<!--
P1 (): 1 -> KRAJ

P2 (): 1 -> 2 -> (3 -> 4) -> 5 -> KRAJ

P4 (): 1 -> 2 -> (3 -> 4) -> 6 -> 7 -> 8 -> 12 -> 13 -> 15 -> 16 -> 17 -> KRAJ

P5 (): 1 -> 2 -> (3 -> 4) -> 6 -> 7 -> 8 -> 12 -> 13 -> 15 -> 16 -> KRAJ

P4 (): 1 -> 2 -> (3 -> 4) -> 6 -> 7 -> 8 -> 12 -> 13 -> 14 -> 15 -> 16 -> 17 -> KRAJ

P5 (): 1 -> 2 -> (3 -> 4) -> 6 -> 7 -> 8 -> 12 -> 13 -> 14 -> 15 -> 16 -> KRAJ

P6 (): 1 -> 2 -> (3 -> 4) -> 6 -> 7 -> 8 -> 12 -> 13 -> 15 -> 16 ->
-->
<!--
P1 (Model nije validan): 1 -> kraj

P2 (Šifra je prejednostavna): 1 -> 2 -> (3 -> 4) -> 5 -> kraj

P3 (Kreiranje korisnika je prošlo neuspješno): 1-> 2 -> 3 -> 6 -> 7 -> 8 -> 9 -> (10 -> 11) -> kraj

P4 (): 1-> 2 -> 3 -> 6 -> 7 -> 8 -> 12 -> 14 -> 15 -> 16 -> kraj

P5 (): 1-> 2 -> 3 -> 6 -> 7 -> 8 -> 12 -> 14 -> 15 -> 16 -> 17 -> kraj

P6 (): 1-> 2 -> 3 -> 6 -> 7 -> 8 -> 12 -> 15 -> 16 -> kraj

P7 (): 1-> 2 -> 3 -> 6 -> 7 -> 8 -> 12 -> 15 -> 16 -> 17 -> kraj
-->
<!--P1 (ModelState nije validan): 1 -> 17 -> Kraj

P2 (Šifra je jednostavna i pronađena je u listi lakih šifri): 1 -> 2 -> 3 -> 4 -> 5 -> Kraj

P3 (Šifra nije pronađena u prvoj iteraciji, ali petlja se završava): 1 -> 2 -> 3 -> 4 -> 5 -> Kraj

P4 (Šifra je pronađena nakon jedne iteracije): 1 -> 2 -> 3 -> 2 -> 3 -> 4 -> 5 -> Kraj

P5 (Kreiranje korisnika nije uspjelo): 1 -> 2 -> 3 -> 2 -> 6 -> 7 -> 8 -> 16 -> 17 -> Kraj

P6 (Kreiranje korisnika je uspjelo, korisnik postoji i dodijeljena mu je uloga): 1 -> 2 -> 3 -> 2 -> 6 -> 7 -> 8 -> 9 -> 10 -> 11 -> 12 -> 13 -> 14 -> 15 -> Kraj

P7 (Kreiranje korisnika je uspjelo, ali korisnik nije pronađen u bazi): 

P8 (Kreiranje korisnika je uspjelo i uloga je dodijeljena): -->

P1 (Model nije validan): 1 -> 17 -> kraj

P2 (Lozinka je u listi LakeSifre): 1 -> 2 -> 3 -> 4 -> 5 -> Kraj

P3 (LakeSifre je prazna, CreateAsync ne uspije): 1 -> 2 -> 6 -> 7 -> 8 -> 16 -> (17 -> 16)* -> 18 -> Kraj

P4 (Lozinka nije u listi, CreateAsync ne uspije (npr. korisničko ime već postoji)): 1 -> 2 -> 3 -> 2 -> 6 -> 7 -> 8 -> 16 -> (17 -> 16)* -> 18 -> Kraj

P5 (Uspješno kreiranje, korisnik pronađen, uloga postoji): 1 -> 2 -> (3 -> 2)* -> 6 -> 7 -> 8 -> 9 -> 10 -> 11 -> 12 -> 13 -> 14 -> 15 -> Kraj

P6 (Uspješno kreiranje, korisnik pronađen, uloga prazna): 1 -> 2 -> (3 -> 2)* -> 6 -> 7 -> 8 -> 9 -> 10 -> 11 -> 12 -> 13 -> 15 -> Kraj

P7 (Uspješno kreiranje, FindByIdAsync vraća null, uloga postoji): 1 -> 2 -> (3 -> 2)* -> 6 -> 7 -> 8 -> 9 -> 10 -> 13 -> 14 -> 15 -> Kraj



<!--P4 (): 1 -> 2 -> (3 -> 4) -> 6 -> 7 -> 8 -> 9-->

### 1.3. Diskusija kvaliteta koda
 **Kratka analiza (maksimalno 3 rečenice):** `[Ovdje objasniti šta dobijene vrijednosti govore o održivosti i testabilnosti metode.]`
 Ciklomatska kompleksnost je 8, što predstavlja umjereno kompleksnu metodu; Broj linija 24 je relativno malo; Indeks održavanja je 49 što govori da je kod relativno težak za održavananje i da bi se logika trebala pojednostaviti. Možemo zaključiti da metoda nije posve jednostavna za održavati, ali bi mogla biti relativno jednostava za održavati.  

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
