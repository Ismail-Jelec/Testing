# Manuella testmanus

> Tas fram utifrån observationerna. Kopiera mallen för varje testfall.

## TM-01: Bud lägre än högsta bud nekas

- **Krav:** B2
- **Förutsättningar:** Inloggad som köpare (inte säljaren), auktion 1 finns med högsta bud 100
- **Testdata:** `{"amount": 50}`
- **Steg:**
  1. POST /api/auth/login med buyer
  2. POST /api/auctions/1/bids med testdata
- **Förväntat resultat:** 400 Bad Request, budet sparas inte
- **Faktiskt resultat:**
  - 2026-12-14, före åtgärd: budet sparades (repository gav inget fel, så API:et svarar 201). Visat av integrationstestet `BidRepositoryTests.Create_ReturnsError_WhenAmountIsNotHigherThanHighestBid` som var rött (commit `66a4543`).
  - Efter åtgärd (commit `2be645e`): budet nekas och sparas inte. Verifierat av de automatiserade testerna: enhetstestet `BidRulesTests.Validate_ReturnsError_WhenAmountIsNotHigherThanHighestBid` och integrationstestet `BidRepositoryTests.Create_ReturnsError_WhenAmountIsNotHigherThanHighestBid`. CI-körning #78 på `main` (commit `cac352a`, 2026-12-18) var grön. Kört manuellt i Postman 2026-12-18 (lokalt API, auktion 26 med högsta bud 100): bud 50 gav 400 "Bid must be higher than the current highest bid."
- **Status:** Ej godkänt före åtgärd. Godkänt efter åtgärd (verifierat manuellt i Postman och automatiskt i CI).
- **Automatiserat?** Ja:
  - Enhetstest: `SimpleAuctions.UnitTests/Rules/BidRulesTests.cs` (regeln isolerat, inklusive lika bud och inga bud)
  - Integrationstest: `SimpleAuctions.IntegrationTests/BidRepositoryTests.cs` (att lägre bud inte sparas i databasen)
  - Manuellt API-test: Postman, mapp 2, "Bud lägre än högsta"

## TM-02: Bud med 0 eller negativt belopp nekas

- **Krav:** B3
- **Förutsättningar:** Inloggad som köpare, auktion finns och pågår
- **Testdata:** `{"amount": 0}` och `{"amount": -50}`
- **Steg:**
  1. POST /api/auth/login med köparen
  2. POST /api/auctions/{id}/bids med testdata
- **Förväntat resultat:** 400 Bad Request, budet sparas inte
- **Faktiskt resultat:** 2026-12-14, före åtgärd: budet sparades. Efter åtgärd: 0 och −50 nekas. Verifierat av enhetstestet `BidRulesTests.Validate_ReturnsError_WhenAmountIsNotPositive` (båda värdena). CI-körning #78 på `main` (commit `cac352a`, 2026-12-18) var grön. Kört manuellt i Postman 2026-12-18 (lokalt API, auktion 26): både 0 och −50 gav 400 "Amount must be greater than zero."
- **Status:** Godkänt efter åtgärd (verifierat manuellt i Postman och automatiskt i CI).
- **Automatiserat?** Ja – enhetstest `Validate_ReturnsError_WhenAmountIsNotPositive`. Manuellt: Postman mapp 2, "Negativt bud"

## TM-03: Säljaren får inte buda på sin egen auktion

- **Krav:** B4
- **Förutsättningar:** Inloggad som säljaren av auktionen
- **Testdata:** `{"amount": 100}`
- **Steg:**
  1. POST /api/auth/login med säljaren
  2. POST /api/auctions/{egen auktion}/bids med testdata
- **Förväntat resultat:** 400 Bad Request, budet sparas inte
- **Faktiskt resultat:** 2026-12-14, före åtgärd: budet sparades (rött integrationstest, commit `60f4ba8`). Efter åtgärd: säljarens bud nekas och sparas inte. Verifierat av enhetstestet `BidRulesTests.Validate_ReturnsError_WhenBuyerIsSeller` och integrationstestet `BidRepositoryTests.Create_ReturnsError_WhenBuyerIsSeller`. CI-körning #78 på `main` (commit `cac352a`, 2026-12-18) var grön. Kört manuellt i Postman 2026-12-18 (lokalt API, inloggad som säljaren av auktion 26): bud 200 gav 400 "Seller cannot bid on their own auction."
- **Status:** Godkänt efter åtgärd (verifierat manuellt i Postman och automatiskt i CI).
- **Automatiserat?** Ja – enhetstest `Validate_ReturnsError_WhenBuyerIsSeller`, integrationstest `BidRepositoryTests.Create_ReturnsError_WhenBuyerIsSeller`

## TM-04: Bud vid eller efter sluttiden nekas

- **Krav:** B5, B6
- **Förutsättningar:** Inloggad som köpare, auktion vars sluttid har passerat
- **Testdata:** `{"amount": 100}`
- **Steg:**
  1. Skapa en auktion som slutar om 1 minut och vänta tills den har slutat
  2. POST /api/auctions/{id}/bids med testdata
- **Förväntat resultat:** 400 Bad Request, budet sparas inte
- **Faktiskt resultat:** 2026-12-14, före åtgärd: budet sparades. Efter åtgärd: bud exakt vid och efter sluttiden nekas, bud en sekund före godtas. Verifierat av enhetstesterna `Validate_ReturnsError_WhenBidArrivesExactlyAtEndTime`, `Validate_ReturnsError_WhenAuctionHasEnded` och `Validate_ReturnsNull_WhenBidArrivesJustBeforeEndTime` samt integrationstestet `BidRepositoryTests.Create_ReturnsError_WhenAuctionHasEnded`. CI-körning #78 på `main` (commit `cac352a`, 2026-12-18) var grön. Kört manuellt i Postman 2026-12-18 (lokalt API, auktion 24 efter sluttiden): bud 300 gav 400 "Auction has ended."
- **Status:** Godkänt efter åtgärd (verifierat manuellt i Postman och automatiskt i CI).
- **Automatiserat?** Ja – enhetstester för exakt vid, efter och strax före sluttiden; integrationstest `BidRepositoryTests.Create_ReturnsError_WhenAuctionHasEnded`. Gränsvärdet (exakt vid sluttiden) testas bara på enhetsnivå, eftersom tiden inte går att styra exakt i ett API-test.

## TM-05: Mina auktioner visar egna auktioner och kräver inloggning

- **Krav:** S1, S2, S3
- **Förutsättningar:** Säljaren har skapat en auktion och är inloggad
- **Testdata:** Auktionen från steg 05 i Postman-mappen "1 Happy path"
- **Steg:**
  1. POST /api/auth/login som säljaren
  2. GET /api/users/me/auctions
  3. DELETE /api/auth/login (logga ut)
  4. GET /api/users/me/auctions igen
- **Förväntat resultat:** Steg 2: 200 och den egna auktionen finns i listan med `ended: false`, `bidCount: 0` och `winnerId: null`. Steg 4: 401.
- **Faktiskt resultat:** Steg 2 gav 200 med den egna auktionen (`ended: false`, `bidCount: 0`, `winnerId: null`), steg 4 gav 401. Verifierat av Postman-testerna "06b Mina auktioner (säljare)" och "14b Mina auktioner utan inloggning (nekas)", som körs med Newman i CI. CI-körning #78 på `main` (commit `cac352a`, 2026-12-18) var grön.
- **Status:** Godkänt (kört manuellt i Postman 2026-12-18 och verifierat automatiskt i CI).
- **Automatiserat?** Ja:
  - API-test: Postman "06b Mina auktioner (säljare)" och "14b Mina auktioner utan inloggning (nekas)", körs i CI med Newman
  - Enhetstester: `MyAuctionsTests` (regeln, inklusive gränsvärdet exakt vid sluttiden) och `MyAuctionsEndpointTests` (401 och 200 med mock)
  - Integrationstest: `AuctionRepositoryTests.GetBySeller_ReturnsOnlyThatSellersAuctions_IncludingEnded`

## TM-06: Överbjuden köpare ser status Outbid

- **Krav:** M1–M4
- **Förutsättningar:** En säljare och två köpare (A och B). En pågående auktion med sluttid långt fram, skapad av säljaren.
- **Testdata:** A budar 100, B budar 150
- **Steg:**
  1. Logga in som A. POST /api/auctions/{id}/bids med `{"amount": 100}`
  2. Logga in som B. POST /api/auctions/{id}/bids med `{"amount": 150}`
  3. Logga in som A. GET /api/users/me/bids
- **Förväntat resultat:** 200. Raden för auktionen har `myHighestBid: 100`, `highestBid: 150`, `status: "Outbid"`, `ended: false`. Svaret visar inte vem som bjöd 150.
- **Faktiskt resultat:** 2026-12-16 (Albin): som förväntat, auktion 3 gav myHighestBid 100.00, highestBid 150.00, status Outbid.
- **Status:** Godkänt
- **Automatiserat?** Delvis:
  - Enhetstest: `MyBidsTests.Summarize_IsOutbid_WhenActiveAndOtherBidIsHigher` (logiken isolerat)
  - Inte i Postman/CI: kräver två köpare i följd, och happy path har bara en. Kandidat för automatisering genom att lägga till en andra köpare i collectionen.

## TM-07: Admin avbryter en auktion
- **Krav:** R6, A3, A4
- **Förutsättningar:** API:t körs lokalt mot `user06`. En admin (användare i tabellen `admins`) och en vanlig säljare med en pågående auktion (sluttid 2030-01-01).
- **Testdata:** Admin id 15, säljare id 16, auktion id 7. Cookies sparas i `admin.txt` och `saljare.txt`.
- **Steg:**
  1. POST /api/auctions/7/cancel utan att vara inloggad
  2. Logga in som säljaren. POST /api/auctions/7/cancel
  3. Logga in som admin. POST /api/auctions/999999/cancel
  4. Som admin: POST /api/auctions/7/cancel
  5. Som admin: POST /api/auctions/7/cancel igen
- **Förväntat resultat:** Steg 1: 401. Steg 2: 403. Steg 3: 404. Steg 4: 200 med `auctionId` och `cancelledAt`. Steg 5: 400 "Auction is already cancelled."
- **Faktiskt resultat:** 2026-12-16: som förväntat i alla fem steg. Steg 4 gav `{"auctionId":7,"cancelledAt":"2026-12-16T18:07:35..."}`. Innan dess gav anropen 500 på grund av fel i den lokala anslutningssträngen (miljöfel, inte kodfel).
- **Status:** Godkänt
- **Automatiserat?** Delvis:
  - Enhetstester: `AuctionCancellationTests` (regeln, inklusive gränsvärdet exakt vid sluttiden) och `AdminEndpointsTests` (401, 403, 404, 400, 200 med mock)
  - Integrationstest: `CancellationRepositoryTests` (riktig SQL mot testdatabasen)
  - Inte i Postman/CI: kräver en admin, och det finns inget API för att skapa en (A4). Kandidat för automatisering genom att lägga in en admin i testdatan.