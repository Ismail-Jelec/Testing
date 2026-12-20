# Inventering – 14 december 2026

Läget i projektet när alla tester pausades. Underlaget är `main` (senaste merge 13/12) plus branchen `jele/budregler`.

## 1. Tester

| Testtyp | Var | Antal | Vad som täcks | Körs i CI |
| --- | --- | --- | --- | --- |
| Enhetstester (xUnit + NSubstitute) | `SimpleAuctions.UnitTests` | 11 testfall | Budregler: max två decimaler, bud högre än högsta bud (B2, endast på `jele/budregler`). GET auktion: 404/200 med mockade repositories | Ja |
| Integrationstester (xUnit + MySQL) | `SimpleAuctions.IntegrationTests` | 2 | `AuctionRepository`: spara + hämta, saknad auktion. Separat testdatabas (`*_test`) som återställs före varje test | Ja |
| API-tester, happy path (Postman/Newman) | `postman/SimpleAuctions.postman_collection.json` | 16 anrop, 28 kontroller | Registrering, inloggning/utloggning, skapa och lista auktioner, bud, budhistorik, nekad åtkomst (401) | Ja |
| API-tester, utforskande (Postman) | samma fil, mapp 2 | 9 anrop | Felaktiga anrop som borde ge fel: negativt bud, tre decimaler, lägre bud, passerad sluttid, tomt namn m.m. | Nej, manuellt |

Senaste CI-körningarna på `main` och PR-brancher: alla gröna (6/6).

## 2. Funktioner – krav mot implementation

| Krav i uppgiften | Status |
| --- | --- |
| Registrera, logga in, logga ut | Finns |
| Lista aktiva auktioner, sortering | Delvis: lista finns, ingen sortering |
| Visa auktion med budhistorik, pågående/avslutad, vinnare | Finns |
| Filtrera på kategori/status | Saknas (kategori finns inte i databasen) |
| Skapa auktion med beskrivning, startpris, sluttid | Delvis: namn och sluttid, ingen beskrivning eller startpris |
| Se egna auktioner | Finns sedan 16/12: `GET /api/users/me/auctions` (regler S1–S6) |
| Lägga bud som inloggad | Finns |
| Se auktioner man budat på | Finns sedan 16/12: `GET /api/users/me/bids` (regler M1–M6) |
| Admin-åtgärd (t.ex. avbryta auktion) | Saknas (ingen admin-roll) |

## 3. Kända avvikelser och risker

| # | Avvikelse / risk | Allvar | Påverkar |
| --- | --- | --- | --- |
| A1 | Bud efter auktionens sluttid godtas | Hög | Fel vinnare – **åtgärdad 14/12** (B5, B6), se TM-04 |
| A2 | Negativa bud och 0 godtas | Hög | Budregler – **åtgärdad 14/12** (B3), se TM-02 |
| A3 | Bud lägre än högsta bud godtas i API:et | Hög | Budregler – **åtgärdad 14/12** på `jele/budregler` (commit `2be645e`), se TM-01 |
| A4 | Säljaren kan buda på sin egen auktion | Medel | Budregler – **åtgärdad 14/12** (B4), se TM-03 |
| A5 | Utforskande Postman-testerna (mapp 2) har inga dokumenterade resultat | Medel | Testplan |
| A6 | API-tester skriver testanvändare och auktioner till den delade databasen `user06` | Låg | Testdata |

## 4. CI/CD och säkerhet

| Moment | Status |
| --- | --- |
| Bygga + enhets-, integrations- och API-tester | Finns |
| Testdatabas i pipeline (MySQL-container) | Finns |
| Testresultat som artefakt | Finns (`testresultat`) |
| Statisk kodanalys | Finns: jobbet `codeql` (tillagt 14/12, PR #8) |
| Dependency gate | Finns: jobbet `dependency-gate`, stoppar vid High/Critical. Verifierad med avsiktligt sårbart paket (CI #14) |
| Deploy till molntjänst efter godkända kontroller | Saknas |
| Secrets för driftmiljö | Saknas (lokalt används user-secrets) |
| Identifierad säkerhetsrisk + åtgärd | Saknas |
| Skyddsregel för `main` | Finns: kräver 1 godkännande och grön `build-and-test` |


## 5. Dokumentation

| Dokument | Status |
| --- | --- |
| `docs/rules.md` (regler och gränsfall) | Mall, ej ifylld |
| `docs/testplan.md` | Mall, ej ifylld |
| `docs/observationer.md` | Mall, ej ifylld |
| `docs/testmanus.md` | Mall, ej ifylld |
| `docs/arbetsfordelning.md` | Mall, ej ifylld |
| README | Uppdaterad med start och tester, saknar deploy-adress |
| AI-paritetsexempel, avsiktlig feländring | Finns: `docs/testplan.md` avsnitt 7 och 8 |

## 6. Teknisk skuld

- `UserRepository` saknar interface och kan inte mockas i enhetstester.
- Integrationstester finns för `AuctionRepository` och `BidRepository.GetByBuyer` (16/12), men inte för användare.
- Budregler kontrolleras inne i `BidRepository` (blandat med SQL), vilket gör dem svårare att testa isolerat.

## 7. Manuell kontra automatiserad testning

- Utforskande testning i Postman hittade beteenden som inte stämmer med rimliga regler (A1–A4). De är kandidater för automatisering först när regeln är bestämd i `rules.md`.
- Regler med många gränsfall (belopp, decimaler, högsta bud, sluttid) passar enhetstester.
- Samverkan med databasen passar integrationstester. Inloggning och behörighet passar API-tester.

## 8. Prioriterat kvar att göra

1. Fyll i `rules.md` (grund för alla tester).
2. Koppla in B2 och åtgärda A1, A2, A4 med TDD.
3. Statisk analys och dependency gate i CI.
4. Deploy till molntjänst och verifiering av driftsatt API.
5. Testplan, observationer och testmanus ifyllda.
6. Avsiktlig feländring, AI-paritetsexempel, säkerhetsrisk.

## 9. Uppföljning 20 december

Avsnitt 1–8 är läget den 14 december och lämnas oförändrade. Så här har punkterna som saknades åtgärdats:

| Från inventeringen | Status 20/12 |
| --- | --- |
| Sortering av aktiva auktioner (avsnitt 2) | **Åtgärdad:** sorteras på sluttid, se R4 |
| Filtrera på kategori/status (avsnitt 2) | **Åtgärdad:** `?status=` och `?category=`, se R5 |
| Beskrivning och startpris (avsnitt 2) | **Åtgärdad:** kolumnerna `category`, `description` och `start_price` i `auctions`, se R1 |
| Admin-åtgärd (avsnitt 2) | **Åtgärdad:** `POST /api/auctions/{id}/cancel` med tabellerna `admins` och `auction_cancellations`, se R6 och TM-07 |
| Deploy till molntjänst (avsnitt 4) | **Åtgärdad:** Docker-container på Render, jobbet `deploy` körs efter gröna kontroller vid merge till `main` |
| Secrets för driftmiljö (avsnitt 4) | **Åtgärdad:** Deploy Hook i GitHub Secrets, connection string som miljövariabel i Render |
| Identifierad säkerhetsrisk (avsnitt 4) | **Åtgärdad:** brute force mot inloggningen, se testplanen avsnitt 6 |
| Dokumenten var mallar (avsnitt 5) | **Åtgärdad:** `rules.md`, testplan, observationer, testmanus och arbetsfördelning är ifyllda |
| README saknar deploy-adress (avsnitt 5) | **Åtgärdad** |
| A5: utforskande tester utan dokumenterade resultat (avsnitt 3) | **Åtgärdad:** resultat i `testmanus.md` (TM-01 till TM-07) och `observationer.md` |

Kvarstående teknisk skuld: `UserRepository` saknar interface, testdata skrivs till den delade databasen `user06` (A6), och en avbruten auktion visas fortfarande i listningen och kan få bud. Se testplanen avsnitt 6.
