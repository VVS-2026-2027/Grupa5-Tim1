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

- **Putanja do kolekcije:** `postman/Tool Shop API Tests.postman_collection.json`
- **GitHub Actions workflow:** `.github/workflows/postman-cli.yml`
- **Link na uspješan workflow run:** [Postman CLI API Tests #1](https://github.com/VVS-2026-2027/Grupa5-Tim1/actions/runs/53178280168)
- **Komanda za lokalno izvršavanje:** `postman collection run "postman/Tool Shop API Tests.postman_collection.json"`

### 3.1. Pregled API testova

| Request | HTTP metoda | Endpoint | Funkcionalnost (GitHub issue) | Šta testovi provjeravaju |
| :--- | :---: | :--- | :---: | :--- |
| Get Products | `GET` | `/products` | `#15` | Status `200`, `data` je niz i nije prazan (`length > 0`), sprema `productId` (`254 ms`) |
| Search Products | `GET` | `/products/search?q=hammer` | `#15` | Status `200`, `data` je niz i nije prazan, prvi rezultat sadrži `"hammer"` (`90 ms`) |
| Get Single Product | `GET` | `/products/{{productId}}` | `#15` | Status `200`, `id` odgovara `productId`, postoje `name` i `price` (`83 ms`) |
| Get Nonexistant product | `GET` | `/products/999999999999` | `#15` | Status `404`, `message` je `"Requested item not found"` (`66 ms`) |
| Register User | `POST` | `/users/register` | `#16` | Pre-request generiše jedinstveni `userEmail`; status `201`, postoje `id` i `email` (`== userEmail`) (`410 ms`) |
| Login User | `POST` | `/users/login` | `#16` | Status `200`, postoji `access_token` i sprema se u `token` (`HTTP/1.1`, `259 ms`) |
| Login Invalid Password Negative | `POST` | `/users/login` | `#16` | Negativni test s pogrešnom lozinkom; status `401`, postoji `error` (`170 ms`) |
| Create Cart | `POST` | `/carts` | `#17` | Bearer auth (`{{token}}`); status `201`, postoji `id` i sprema se u `cartId` (`74 ms`) |
| Add Item to Cart | `POST` | `/carts/{{cartId}}` | `#17` | Bearer auth (`{{token}}`); status `200`, `result` je `"item added or updated"` (`93 ms`) |
| Get Cart | `GET` | `/carts/{{cartId}}` | `#17` | Bearer auth (`{{token}}`); status `200`, `cart_items` nije prazan, prvi artikl ima `quantity === 1` (`83 ms`) |
| Update Cart Quantity | `PUT` | `/carts/{{cartId}}/product/quantity` | `#17` | Bearer auth (`{{token}}`); status `200`, `result` je `"item added or updated"` (ažurira na `3`, `77 ms`) |
| Delete Item from Cart | `DELETE` | `/carts/{{cartId}}/product/{{productId}}` | `#17` | Bearer auth (`{{token}}`); status `204` (`81 ms`) |

*Napomena:* Vrijednosti u `ms` su jednokratno očitane iz pojedinačnog pokretanja zahtjeva i ne predstavljaju CI assertion prag.

### 3.2. Dokaz izvršavanja

**Screenshot rezultata workflow runa (tab Actions):**

![run](dodatak_izvjestaju/run.png)
---

## 4. Load testiranje

* **Alat:** `Grafana k6`


### 4.1. Konfiguracija testa

| Parametar | Vrijednost |
| :--- | :--- |
| **Testirani URL / scenarij** | `https://api.practicesoftwaretesting.com/products (Accept: application/json)` |
| **Broj virtuelnih korisnika (max)** | `50 VUs` |
| **Ramp-up** | `0 → 20 za 15 s, 20 → 50 za 30 s, 50 → 0 za 15 s)` |
| **Trajanje testa** | `1 min` |

### 4.2. Rezultati

| Metrika | Vrijednost |
| :--- | :---: |
| **Prosječno vrijeme odziva** | `237.25 ms` |
| **Maksimalno vrijeme odziva** | `1554.11 ms` |
| **Propusnost (zahtjeva/s)** | `21.17 req/s` |
| **Procenat neuspjelih zahtjeva** | `0.00%` |

**Grafovi (vrijeme odziva i broj korisnika kroz vrijeme):**

* **Slike zaslona `report.html` (zbirni prikaz):** `k6-1.png`–`k6-3.png` prikazuju generisani Grafana k6 izvještaj (sažetak metrika, pragove, provjere i agregirane faze zahtjeva).

  ![k6-1](dodatak_izvjestaju/k6-1.png)
  ![k6-2](dodatak_izvjestaju/k6-2.png)
  ![k6-3](dodatak_izvjestaju/k6-3.png)

  * **Python grafovi iz `results.json` (vremenski prikaz):** `vrijeme-odaziva.png` i `vus-kroz-vrijeme.png` iscrtani su iz sirovog JSON izlaza koji čuva pojedinačna mjerenja kroz trajanje testa, što omogućava precizniji uvid u skokove latencije i dinamiku VU-ova nego što nudi sam HTML sažetak.

  ![vrijeme-odaziva](dodatak_izvjestaju/vrijeme-odziva.png)
  ![vus-kroz-vrijeme](dodatak_izvjestaju/vus-kroz-vrijeme.png)

### 4.3. Analiza rezultata
 **Kratka analiza (maksimalno 4 rečenice):** Aplikacija zadržava 0% neuspjelih HTTP zahtjeva kroz sve faze opterećenja i ispunjava definisane k6 pragove (p(95) < 1500 ms ostvaren na 637.40 ms), pri čemu većina latencije otpada na čekanje servera (http_req_waiting prosjek 234.38 ms od 237.25 ms ukupno). Mrežni i TLS troškovi su zanemarivi nakon uspostavljanja konekcije. Degradacija se javlja prvenstveno u repu latencije (maksimalnih 1554.11 ms), što je dovelo do jednog neuspjelog check-a (< 1500 ms) od 1279 zahtjeva. Rezultati ukazuju na dobru osnovnu stabilnost API-ja za ~50 istovremenih korisnika, uz povremene serverske skokove koje vrijedi pratiti u dužim testovima.
