# Testplan

> Underhålls löpande under projektet.

## 1. Vad ska verifieras och prioriterade risker

| Risk | Varför viktig | Prioritet | Testas med |
|---|---|---|---|
| Ogiltiga bud godtas (för lågt, negativt, efter sluttid) | Fel vinnare/pris | Hög | Enhet + API |
| Åtkomst utan inloggning/admin | Säkerhet | Hög | API |
| Fel vinnare vid sluttid / lika bud | Kärnregel | Hög | Enhet + integration |
| Data sparas/hämtas fel i databasen | Dataintegritet | Medel | Integration |
| Auktion avbryts av icke-admin, eller avslutad auktion avbryts (R6) | Säkerhet, behörighet | Hög | Enhet + integration + manuellt (TM-07) |

## 2. Testnivåer och motivering

| Nivå | Verktyg | Vad | Varför |
|---|---|---|---|
| Manuell/utforskande | Postman | Hela API:et, oväntade anrop | Hittar beteenden vi inte förutsett |
| Enhetstester | xUnit + NSubstitute | Budregler, validering, handlers | Snabba, isolerade, TDD |
| Integrationstester | xUnit + testdatabas (MySQL) | Repositories + SQL | Verifierar riktig databasåtkomst |
| API-tester | Postman/Newman | Statuskoder, svar, inloggning, behörighet | Testar hela HTTP-flödet |

## 3. Testdata och testmiljö

- Gemensam utvecklingsdatabas: `user06` på skolans MySQL-server
- Separat testdatabas: `user06_test` (eller lokal Docker-MySQL), återställs före varje integrationstest av `TestDatabaseFixture`
- Testanvändare: skapas via `POST /api/users` i Postman-collectionen. För R6 (TM-07): `admin-ayaan@test.se` (id 15, finns i `admins`) och `saljare-ayaan@test.se` (id 16)
- CI: GitHub Actions med MySQL-service

## 4. Resultat

| Datum | Testsvit | Antal | Godkända | Misslyckade | Kommentar |
|---|---|---|---|---|---|
| 2026-12-14 | Integrationstester (före B2 i `BidRepository`) | 4 | 3 | 1 | Förväntat rött: lägre bud sparades. Felet låg i koden, inte i testet |
| 2026-12-16 | Enhetstester (före R6 i `AuctionCancellation`) | 14 | 13 | 1 | Förväntat rött: `Validate` returnerade null för icke-admin. Felet låg i koden, inte i testet. Commit `68e4361` |
| 2026-12-16 | Enhetstester (efter R6) | 14 | 14 | 0 | Admin-kontroll i `AuctionCancellation.Validate` |
| 2026-12-16 | Enhetstester (före R6 avslutad auktion) | 15 | 14 | 1 | Förväntat rött: avslutad auktion kunde avbrytas |
| 2026-12-16 | Enhetstester (efter R6 avslutad auktion) | 15 | 15 | 0 | Kontroll `EndTime <= now`, samma gräns som `AuctionListing` |
| 2026-12-14 | Alla (efter B2–B6) | 24 | 24 | 0 | 18 enhetstester + 6 integrationstester, commit `7105203` |
| 2026-12-14 | Enhetstester med avsiktlig feländring | 18 | 17 | 1 | Se avsnitt 8 |
| 2026-12-14 | Enhetstester efter återställning | 18 | 18 | 0 | Regressionskörning efter att feländringen togs bort |
| 2026-12-16 | Verifiering av driftsatt API (Render) | 1 | 1 | 0 | `GET https://simple-auctions-2h45.onrender.com/` svarade 200 `{"message":"Simple Auctions API"}`. Databas ej ansluten än |
| 2026-12-16 | Enhetstester (före M2–M6, `MyBids`) | – | – | – | Förväntat rött: kompilerade inte eftersom `MyBids` saknades. Commit `a0b1f78` |
| 2026-12-16 | Enhetstester (efter M2–M6) | 21 | 21 | 0 | Commit `ae7aba9` |
| 2026-12-16 | Enhetstester med avsiktlig feländring (M5) | 21 | 20 | 1 | Se avsnitt 8 |
| 2026-12-16 | Enhetstester (eget test, tom lista) | 22 | 22 | 0 | Commit `e3032b3` |
| 2026-12-16 | Enhetstester (efter endpoint M1) | 24 | 24 | 0 | Commit `dd052ba` |
| 2026-12-16 | Alla tester i CI (PR #12) | – | alla | 0 | Integrationstester för `GetByBuyer` kördes mot MySQL i CI |
| 2026-12-16 | Driftsatt API mot databas (Render) | 1 | 1 | 0 | `GET https://simple-auctions-2h45.onrender.com/api/auctions` returnerade auktioner från `user06`. Connection string som miljövariabel i Render |
| 2026-12-16 | CI-driftsättning efter merge till main | 1 | 1 | 0 | `deploy`-jobbet körde efter gröna kontroller och verifierade `GET /` på Render |
| 2026-12-16 | Alla (före mina auktioner) | – | – | – | Rött: byggfel eftersom `MyAuctions`, `GetBySeller` och `GetMyAuctionsAsync` saknades. Commit `3eef67f` |
| 2026-12-16 | Alla (efter mina auktioner, S1–S6) | 55 | 55 | 0 | 8 nya enhetstester + 1 nytt integrationstest. Commit `c366f1f` |
| 2026-12-16 | Enhetstester (före endpoint R6, `AdminEndpointsTests`) | 57 | 51 | 6 | Förväntat rött: `CancelAuctionAsync` var inte implementerad |
| 2026-12-16 | Enhetstester (efter endpoint R6) | 57 | 57 | 0 | 401, 403, 404, 400 och 200 testade med NSubstitute-mockar |
| 2026-12-16 | Integrationstester (första körningen) | 14 | 0 | 14 | Miljöfel, inte kodfel: en gammal Docker-container med okänt lösenord använde port 3306. Löst med ny container `mysql-test` |
| 2026-12-16 | Integrationstester (före `CancellationRepository`) | 14 | 12 | 2 | Förväntat rött: repositoryt saknade SQL |
| 2026-12-16 | Integrationstester (efter `CancellationRepository`) | 14 | 14 | 0 | Parameteriserad SQL mot tabellerna `admins` och `auction_cancellations` |
| 2026-12-16 | Manuellt API-test R6 (TM-07) | 5 | 5 | 0 | 401, 403, 404, 200, 400. Först gav anropen 500 på grund av fel i den lokala anslutningssträngen (miljöfel) |

## 5. Avvikelser

Se [observationer.md](observationer.md).

## 6. Kvarvarande begränsningar och risker

- Samtidiga bud (B2): två anrop kan läsa samma högsta bud innan något sparas. Hanteras inte.
- Avsiktlig feländring (R6, 2026-12-16):
  - `!isAdmin` → `isAdmin`: upptäcktes av `Validate_ReturnsError_WhenUserIsNotAdmin` (rött). Testet fungerar.
  - `EndTime <= now` → `EndTime < now`: upptäcktes inte först, alla tester gröna. Åtgärd: lade till `Validate_ReturnsError_WhenAuctionEndsExactlyNow`. Ny feländring: testet blev rött (34 tester, 1 misslyckat). Felet upptäcks nu.
- Säkerhetsrisk: inloggningen `POST /api/auth/login` har ingen begränsning av antal försök, så lösenord kan gissas obegränsat (brute force). Nu när API:et är publikt på Render är risken större. Åtgärd: lägg till rate limiting med ASP.NET Cores inbyggda `RateLimiter`, t.ex. max 5 försök per minut per IP.
- Secrets: Render Deploy Hook ligger i GitHub Secrets (`RENDER_DEPLOY_HOOK_URL`) och databasens connection string i Renders miljövariabler, aldrig i koden. Containern körs som icke-root-användare (`USER $APP_UID`).
- Avbruten auktion (R6): visas fortfarande i `GET /api/auctions` och kan få bud. Listning och budgivning kontrollerar inte `auction_cancellations`, och inget test går över gränsen mellan funktionerna. Upptäcktes manuellt mot det driftsatta API:t (auktion 7).
- TM-07 är manuellt: admin skapas med SQL och det finns inget API för det. Kan automatiseras genom att lägga in en admin i testdatan.
- Drift: deploy går direkt till produktion utan staging-miljö, och databasändringar görs manuellt i `user06` utan migreringar. Deploy-jobbet väntar en fast tid (120 s) innan verifiering. Render Free plan somnar vid inaktivitet, så första anropet kan ta upp till en minut.
- Testdata: manuella tester och API-tester skriver till den delade databasen `user06`, så testdata blandas med övrig data.

## 7. Paritet mellan regler, kod, tester och dokumentation

**Exempel 2026-12-14 (Jele):** Vid inventeringen jämfördes `rules.md` med koden och testerna. Regeln "bud måste vara högre än högsta bud" fanns i kod och tester (märkt B2), men i `rules.md` betydde B2 "minsta höjning" och var inte bestämd. Underlagen sa alltså olika saker.

**Åtgärd:** `rules.md` uppdaterades så att B2 är "högre än högsta bud" med gränsfall, och minsta höjning flyttades till B8. Samtidigt uppdaterades `testmanus.md` (TM-01), `observationer.md` (rad 3), denna testplan och `inventering.md` (A3).

**Kontroll av AI-genererad kod:** Testerna skrevs före koden och kördes rött innan regeln implementerades, så vi såg att de faktiskt kan upptäcka felet.

### Albin: CI-säkerhet och mina bud

**Exempel 2026-12-16 (Albin):** Efter att dependency gate och CodeQL lagts till i CI (PR #8) och endpointen för mina bud mergats (PR #12) stämde dokumentationen inte längre med koden. README beskrev bara jobbet `build-and-test`, och `inventering.md` sa fortfarande att statisk analys och dependency gate saknades. Endpointen `GET /api/users/me/bids` fanns inte heller med i README:s lista över endpoints.

**Åtgärd:** Jag gick igenom README, inventeringen och testplanen och ändrade det som inte stämde. I README lade jag till de nya CI-jobben och min endpoint. I inventeringen ändrade jag "Saknas" till "Finns" för statisk analys och dependency gate, och lade till skyddsregeln. I testplanen lade jag in mina testresultat och min feländring. Allt gjordes i samma PR.

**Lärdom:** Dokumentationen borde ha uppdaterats i samma PR som koden. Nu var den fel i två dagar, och den som läste inventeringen fick intrycket att pipelinen saknade säkerhetskontroller. Framöver kan det vara bra att uppdatera dokumentation i samma PR som koden, innan den mergas.

### Ayaan: Admin avbryter auktion (R6)

**Exempel 2026-12-16:** `rules.md` sa att en admin markeras med `users.is_admin` (A4), men implementationen använder en egen tabell `admins`. Underlagen sa alltså olika saker.

**Åtgärd:** A4 i `rules.md` uppdaterades så att den stämmer med koden. Den egna tabellen valdes för att inte krocka med andras ändringar i `users` och `auctions`. I samma branch uppdaterades A3 och R6 i `rules.md`, TM-07 i `testmanus.md` och resultaten i denna testplan.

**Lärdom:** Felanalysen visade att två av problemen (14 röda integrationstester och 500 från API:t) låg i miljön, inte i koden. Att läsa felmeddelandet noga innan man ändrar kod sparade tid.

## 8. Avsiktlig feländring

**Syfte:** kontrollera att testerna faktiskt upptäcker ett fel i budregeln B2, och inte bara går igenom.

**Ändring (2026-12-14, Jele):** i `SimpleAuctions/Rules/BidRules.cs` byttes villkoret `amount <= highestBid` mot `amount < highestBid`. Det gör att ett bud **lika med** högsta budet felaktigt godtas.

**Resultat:** `dotnet test SimpleAuctions.UnitTests` gav 18 tester, **1 misslyckat**:
`Validate_ReturnsError_WhenAmountIsNotHigherThanHighestBid(amount: 100, highestBid: 100)`. Övriga 17 gick igenom.

**Slutsats:** gränsvärdestestet för lika bud fångar felet, medan testerna för lägre (50 mot 100) och högre (101 mot 100) bud inte gör det. Det visar varför gränsvärdet behöver ett eget testfall. Felet låg i koden (avsiktligt), inte i testet eller testdatan.

**Återställning:** ändringen togs bort med `git checkout`, och en ny körning gav 18 av 18 godkända. Feländringen committades aldrig.

### Albin: regel M5
**Ändring (2026-12-16, Albin):** i `SimpleAuctions/Rules/MyBids.cs` byttes `now >= auction.EndTime` mot `now > auction.EndTime` (regel M5). En auktion som slutar exakt nu räknades då felaktigt som pågående.

**Resultat:** 21 tester, **1 misslyckat**: `Summarize_CountsAuctionAsEnded_WhenEndTimeEqualsNow`. De andra åtta testerna för mina bud gick igenom, eftersom deras sluttider ligger långt från gränsen.

**Slutsats:** bara gränsvärdestestet fångade felet. Jag återställde med `git restore`, sedan blev det korrekt igen, 21 av 21 gröna.

