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
  - Efter åtgärd (commit `2be645e`): _kör manuellt i Postman och fyll i_
- **Status:** Ej godkänt före åtgärd. Efter åtgärd: _fyll i_
- **Automatiserat?** Ja:
  - Enhetstest: `SimpleAuctions.UnitTests/Rules/BidRulesTests.cs` (regeln isolerat, inklusive lika bud och inga bud)
  - Integrationstest: `SimpleAuctions.IntegrationTests/BidRepositoryTests.cs` (att lägre bud inte sparas i databasen)
  - Manuellt API-test: Postman, mapp 2, "Bud lägre än högsta"
