# Manuella testmanus

> Tas fram utifrån observationerna. Kopiera mallen för varje testfall.

## TM-01: _Titel, t.ex. Bud lägre än högsta bud nekas_

- **Krav:** _B2_
- **Förutsättningar:** _Inloggad som buyer@test.se, auktion 1 finns med högsta bud 100_
- **Testdata:** `{"amount": 50}`
- **Steg:**
  1. POST /api/auth/login med buyer
  2. POST /api/auctions/1/bids med testdata
- **Förväntat resultat:** 400 Bad Request, budet sparas inte
- **Faktiskt resultat:** _fylls i vid körning_
- **Status:** _Godkänt / Ej godkänt_
- **Automatiserat?** _Ja – enhetstest/API-test (länk) / Nej – varför_
