# Izvještaj – Projektni zadatak III (Verifikacija i validacija softvera)

* **Tim / Grupa:** [Unijeti naziv/broj tima]
* **Članovi tima:**

| Ime i prezime | Broj indeksa | GitHub korisničko ime |
| :--- | :---: | :--- |
| [Ime Prezime] | [broj] | 
| [Ime Prezime] | [broj] | 
| [Ime Prezime] | [broj] | 
| [Ime Prezime] | [broj] | 

* **Testirana aplikacija:** [naziv] – [link]
* **Testiny projekat:** [link]




---

## 0. Opis aplikacije

**Kratki opis (maksimalno 4 rečenice):** `[Šta aplikacija radi i ko su njeni korisnici.]`

### 0.1. Testirane funkcionalnosti

Za svaku funkcionalnost kreirati GitHub issue sa labelom `funkcionalnost`.

| Funkcionalnost | GitHub issue | Pokrivena testovima (Testiny ID) |
| :--- | :---: | :--- |
| `[npr. Prijava korisnika]` | `[#1]` | `[npr. TC-1, TC-2]` |
| `[...]` | `[#2]` | `[...]` |
| `[...]` | `[#3]` | `[...]` |

---

## 1. Funkcionalno black-box testiranje (Testiny)

* **Link na test plan:** [link]
* **Link na test run:** [link]

### 1.1. Testni slučajevi

| Testiny ID | Naziv testnog slučaja | Tehnika black-box testiranja | Funkcionalnost (GitHub issue) | Rezultat izvršavanja | Prijavljeni bug |
| :---: | :--- | :--- | :---: | :---: | :---: |
| `[TC-1]` | `[naziv]` | `[npr. EC klase / BVA / tabela odlučivanja / prelaz stanja / use case]` | `[#1]` | `[Passed/Failed]` | `[#4 / -]` |
| `[TC-2]` | `[naziv]` | `[...]` | `[...]` | `[...]` | `[...]` |
| `[TC-3]` | `[naziv]` | `[...]` | `[...]` | `[...]` | `[...]` |
| `[TC-4]` | `[naziv]` | `[...]` | `[...]` | `[...]` | `[...]` |
| `[TC-5]` | `[naziv]` | `[...]` | `[...]` | `[...]` | `[...]` |
| `[...]` | `[...]` | `[...]` | `[...]` | `[...]` | `[...]` |

### 1.2. Primjena tehnika

Za svaku primijenjenu tehniku navesti identifikovane klase, granične vrijednosti, uslove ili stanja i testni slučaj koji ih pokriva.

| Tehnika | Funkcionalnost | Klase / granice / uslovi / stanja | Testiny ID |
| :--- | :--- | :--- | :---: |
| `[npr. EC klase]` | `[npr. Registracija – lozinka]` | `[npr. validna: 8–20 znakova; nevalidne: <8, >20]` | `[TC-3]` |
| `[...]` | `[...]` | `[...]` | `[...]` |

### 1.3. Prijavljeni bugovi

Bugovi se prijavljuju iz neuspjelog rezultata test runa u Testinyju (kreiranje GitHub issuea), sa labelom `bug`.

| GitHub issue | Naslov | Ozbiljnost | Testiny ID |
| :---: | :--- | :---: | :---: |
| `[#4]` | `[naslov]` | `[Kritična/Visoka/Srednja/Niska]` | `[TC-2]` |
| `[#5]` | `[naslov]` | `[...]` | `[...]` |

### 1.4. Dokaz izvršavanja
**Screenshot pregleda test runa u Testinyju:**
  `(slika)`

---

## 2. Automatizacija testova

### 2.1. Selenium IDE

* **Putanja do .side fajla:** `[npr. /selenium-ide/projekat.side]`

| Testiny ID | Naziv testa u Selenium IDE | Rezultat izvršavanja |
| :---: | :--- | :---: |
| `[TC-1]` | `[TC-1 Prijava validnim podacima]` | `[Passed/Failed]` |
| `[...]` | `[...]` | `[...]` |

**Screenshot izvršavanja test suitea:**
  `(slika)`

### 2.2. NUnit Selenium

* **Putanja do NUnit projekta:** `[npr. /nunit/ProjekatIII.Tests]`
* **Commit hash sa implementiranim testovima:** `[unijeti hash]`

| Testiny ID | Naziv test metode (Klasa.Metoda) | Rezultat izvršavanja |
| :---: | :--- | :---: |
| `[TC-1]` | `[LoginTests.Login_ValidniPodaci_PrikazujeKorisnika]` | `[Passed/Failed]` |
| `[...]` | `[...]` | `[...]` |

### 2.3. Primijenjeni dizajn paterni

| Patern | Klasa / klase u kodu | Uloga u projektu (1 rečenica) |
| :--- | :--- | :--- |
| **Page Object Model** | `[npr. LoginPage, CartPage]` | `[...]` |
| **Singleton** | `[npr. DriverManager]` | `[...]` |

### 2.4. Dokaz izvršavanja
**Screenshot Test Explorera (svi NUnit testovi):**
  `(slika)`

### 2.5. Diskusija
 **Kratka analiza (maksimalno 3 rečenice):** `[Poređenje Selenium IDE i NUnit Selenium pristupa: održavanje, stabilnost, čitljivost.]`

---

## 3. API testiranje (Postman)

* **Putanja do kolekcije:** `[npr. /postman/kolekcija.json]`
* **GitHub Actions workflow:** `[npr. /.github/workflows/api-testovi.yml]`
* **Link na uspješan workflow run:** [link]
* **Komanda za lokalno izvršavanje:** `[npr. postman collection run ./postman/kolekcija.json -e ./postman/environment.json]`

### 3.1. Pregled API testova

| Request | HTTP metoda | Endpoint | Funkcionalnost (GitHub issue) | Šta testovi provjeravaju |
| :--- | :---: | :--- | :---: | :--- |
| `[npr. Login]` | `[POST]` | `[/api/login]` | `[#1]` | `[npr. status 200, token u odgovoru, vrijeme < 500 ms]` |
| `[...]` | `[...]` | `[...]` | `[...]` | `[...]` |

### 3.2. Dokaz izvršavanja
**Screenshot rezultata workflow runa (tab Actions):**
  `(slika)`

---

## 4. Load testiranje

* **Alat:** `Grafana k6`


### 4.1. Konfiguracija testa

| Parametar | Vrijednost |
| :--- | :--- |
| **Testirani URL / scenarij** | `https://api.practicesoftwaretesting.com/products (GET, Accept: application/json)` |
| **Broj virtuelnih korisnika (max)** | `50 VUs (min: 2 VUs)` |
| **Ramp-up** | `0 → 20 VUs za 15 s (zatim 50 VUs za 30 s, ramp-down 15 s)` |
| **Trajanje testa** | `~1 min (1m00.1s, 654 iteracije)` |

### 4.2. Rezultati

| Metrika | Vrijednost |
| :--- | :---: |
| **Prosječno vrijeme odziva** | `466.22 ms` |
| **Maksimalno vrijeme odziva** | `2230.87 ms` |
| **Propusnost (zahtjeva/s)** | `10.88 req/s` |
| **Procenat neuspjelih zahtjeva** | `0.00% (0 / 654; 16 neuspjelih check-ova < 1500ms)` |

**Grafovi (vrijeme odziva i broj korisnika kroz vrijeme):**

Slike zaslona rezultata Grafana k6 (report.html)

  ![k6-1](dodatak_izvjestaju/k6-1.png)
  ![k6-2](dodatak_izvjestaju/k6-2.png)
  ![k6-3](dodatak_izvjestaju/k6-3.png)

  Grafovi nacrtani pomoću python-a koristeći results.json generisan
  od strane Grafana k6, koji čuva svako zasebno mjerenje, za razliku
  od report.html koji to radi zbirno
  
  ![vrijeme-odaziva](dodatak_izvjestaju/vrijeme-odziva.png)
  ![vus-kroz-vrijeme](dodatak_izvjestaju/vus-kroz-vrijeme.png)

### 4.3. Analiza rezultata
 **Kratka analiza (maksimalno 4 rečenice):** `Kratka analiza (maksimalno 4 rečenice): Pri opterećenju do 50 virtuelnih korisnika aplikacija je zadržala 100% uspješnih HTTP 200 odgovora (654/654) i 0.00% neuspjelih zahtjeva, uz propusnost od 10.88 req/s, prosjek odziva 466.22 ms i maksimum 2230.87 ms. Degradacija se počinje jasno uočavati pri dolasku na vršno opterećenje kroz 16 neuspjelih check-ova za prag odziva < 1500ms (97.55% prolaznosti). Izražena čekanja na konekciju i TLS (blocked AVG 971.98 ms, MAX 32275.38 ms; TLS handshaking AVG 968.29 ms) ukazuju da je usko grlo prvenstveno u mrežnom/TLS sloju i varijabilnosti javnog servera. To govori da aplikacija ostaje dostupna pod ovim opterećenjem, ali bez stabilnijeg keširanja i upravljanja konekcijama gubi konzistentnost vremena odziva.`


