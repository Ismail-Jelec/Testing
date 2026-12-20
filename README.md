# Simple Auctions

En liten startpunkt för kursprojektet i **Test, integration, leverans**. C#/.NET 10 Minimal API, MySQL och explicita SQL-frågor med MySqlConnector. Strukturen följer [MovieAPI](https://github.com/no92one/MovieAPI) och kursguiderna om REST och sessionsinloggning.

## Kom igång

Du behöver .NET 10 SDK. Gruppen använder skolans MySQL-databas `user06` (tabellerna är redan skapade med `Database/script.sql`).

1. Klona repositoryt.
2. Spara anslutningen lokalt med user-secrets (lösenordet får aldrig checkas in):

```bash
cd SimpleAuctions
dotnet user-secrets set "ConnectionStrings:AuctionDatabase" "Server=77.42.0.155;Port=3366;Database=user06;User ID=user06;Password=<lösenord från läraren>;"
dotnet run
```

API:et kör på `http://localhost:5000`. Konfiguration kan också ges med miljövariabeln `ConnectionStrings__AuctionDatabase`.

## Tester

Från repots rotmapp:

| Testtyp | Projekt/fil | Kommando | Kräver |
| --- | --- | --- | --- |
| Enhetstester (xUnit + NSubstitute) | `SimpleAuctions.UnitTests` | `dotnet test SimpleAuctions.UnitTests` | Ingenting |
| Integrationstester (xUnit + MySQL) | `SimpleAuctions.IntegrationTests` | `dotnet test SimpleAuctions.IntegrationTests` | En testdatabas, se nedan |
| API-tester (Postman/Newman) | `postman/SimpleAuctions.postman_collection.json` | `newman run postman/SimpleAuctions.postman_collection.json --folder "1 Happy path (kör i ordning)"` | API igång |

`dotnet test` utan argument kör både enhets- och integrationstester.

**Testdatabas:** integrationstesterna skapar och återställer en separat databas vars namn måste sluta på `_test`. Standard är lokal Docker-MySQL (`localhost:3306`, `root`/`root`, databas `simple_auctions_test`). För gruppens testdatabas på skolans server:

```bash
export TEST_DB_CONNECTION="Server=77.42.0.155;Port=3366;Database=user06_test;User ID=user06;Password=<lösenord>;"
dotnet test SimpleAuctions.IntegrationTests
```

**CI:** `.github/workflows/ci.yml` körs vid push och pull request mot `main`. Tre kontrolljobb körs parallellt, och därefter `deploy`:

- `build-and-test`: bygger och kör enhets-, integrations- och API-tester mot en MySQL-container. Testresultaten laddas upp som artefakten `testresultat`.
- `dependency-gate`: kontrollerar alla NuGet-paket, även indirekta, mot kända sårbarheter. Regel: leveransen stoppas om något paket har en sårbarhet med allvarlighetsgrad High eller Critical. Rapporten sparas som artefakten `beroenderapport`.
- `codeql`: statisk kodanalys av C#-koden. Fynd visas under Security → Code scanning.
- `deploy`: körs bara vid push till `main` och först när de tre jobben ovan är gröna. Anropar Renders Deploy Hook (GitHub Secret `RENDER_DEPLOY_HOOK_URL`) och verifierar att `GET /` svarar. API:et är live på https://simple-auctions-2h45.onrender.com.

`main` är skyddad: en pull request kräver ett godkännande och att `build-and-test` är grön.

## Struktur

| Del | Ansvar |
| --- | --- |
| `SimpleAuctions/Program.cs` | Konfiguration, DI, session och registrering av endpoints |
| `SimpleAuctions/Models/` | User, Auction och Bid som records |
| `SimpleAuctions/DTOs/` | Data in till API:et och användarsvar utan lösenordshash |
| `SimpleAuctions/Endpoints/` | HTTP, session, grundvalidering och svar |
| `SimpleAuctions/Repositories/` | Parameteriserad SQL och mappning från MySQL |
| `SimpleAuctions/Rules/BidRules.cs` | Budregler som kan testas utan databas |
| `Database/script.sql` | Databas och fem tabeller |
| `SimpleAuctions.UnitTests/` | Enhetstester (xUnit, NSubstitute) |
| `SimpleAuctions.IntegrationTests/` | Integrationstester mot testdatabas |
| `postman/` | Postman-collection för manuella och automatiserade API-tester |
| `docs/` | Regler, testplan, observationer, testmanus, arbetsfördelning |
| `.github/workflows/ci.yml` | CI-pipeline |

En budläggning går från endpoint till BidRepository, som kontrollerar att auktionen finns, anropar `BidRules.Validate(amount)` och sparar budet. Budreglerna är avsiktligt ofullständiga: studenterna ska undersöka och vidareutveckla dem.

## Databas och regler

| Tabell | Kolumner |
| --- | --- |
| users | id, email (unik), password_hash |
| auctions | id, name, end_time, seller_id, category, description, start_price |
| bids | id, amount, time, buyer_id, auction_id |
| admins | user_id |
| auction_cancellations | auction_id, cancelled_at, cancelled_by |

- Auktioner startar direkt och måste ha namn och en framtida sluttid.
- Budregel att beloppet får ha högst två decimaler.
- Inloggning krävs för att skapa auktioner och bud.
- Alla tider lagras i UTC. Skicka `endTime` som ISO 8601 med `Z` eller explicit offset.
- Säljare och köpare tas från sessionen. Budets tid sätts av servern.
- Auktionens status härleds från tiden.
- Auktioner kan ha kategori (standard "Övrigt"), beskrivning (max 1000 tecken) och startpris (0 eller mer). Startpriset sparas och visas, men används inte i budreglerna än.
- Det finns inga reservationspriser, dolda bud, ändrings-/raderingsfunktioner eller alternativa auktionstyper.
- En användare är admin om den finns i tabellen `admins`. Admin skapas med SQL och kan avbryta pågående auktioner.

`GET /api/auctions/{id}` visar även `ended`, `currentPrice`, `winnerId` och `bids`. Pris är `null` före första budet och vinnare är `null` före avslut eller om bud saknas. Dessa värden lagras inte separat.

## Endpoints

| Metod | URL | Funktion |
| --- | --- | --- |
| POST | /api/users | Registrera användare |
| GET | /api/users/{id} | Visa egen användare (inloggning krävs) |
| POST | /api/auth/login | Logga in |
| GET | /api/auth/login | Kontrollera inloggning |
| DELETE | /api/auth/login | Logga ut |
| GET | /api/auctions | Lista pågående auktioner, den som slutar först överst. `?status=ended` visar avslutade (senast avslutad först), annan status ger 400. `?category=` filtrerar på kategori (skiftlägesokänsligt) |
| GET | /api/auctions/{id} | Visa auktion, bud och resultat |
| POST | /api/auctions | Skapa auktion |
| GET | /api/auctions/{id}/bids | Visa öppna bud |
| POST | /api/auctions/{id}/bids | Lägg bud |
| GET | /api/users/me/bids | Auktioner jag budat på, med status (inloggning krävs) |
| GET | /api/users/me/auctions | Mina auktioner: egna auktioner med antal bud, högsta bud och vinnare (inloggning krävs) |
| POST | /api/auctions/{id}/cancel | Avbryt auktion (endast admin) |

Exempel på request bodies:

```json
{ "email": "seller@example.test", "password": "DemoPassword123!" }
```

Samma format används för registrering och inloggning.

```json
{ "name": "En gammal synt", "endTime": "2030-01-01T12:00:00Z", "category": "Musik", "description": "Fungerar fint", "startPrice": 500 }
```

`category`, `description` och `startPrice` är frivilliga.

## Avgränsning

Sessionsinloggningen följer kursens pedagogiska exempel med `HttpContext.Session`. Lösenord hashats med ASP.NET Cores `PasswordHasher`, och hash returneras aldrig till klienten. Sessioner finns i processens minne, försvinner vid omstart och delas inte mellan instanser. Produktionsläge kräver HTTPS för cookien. Produktionsautentisering, sessionsrotation, CSRF-skydd och inloggningsbegränsning behöver behandlas före verklig användning. 

Vidareutveckla startpunkten med testning, dokumentation och små funktionella steg enligt projektuppgiften.
