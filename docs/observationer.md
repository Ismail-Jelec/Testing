# Observationer från utforskande testning

> Pröva, observera och analysera. Skriv ner allt som avviker från vad ni förväntar er.

| # | Datum | Vem | Test (anrop + data) | Förväntat | Faktiskt | Avvikelse? | Åtgärd |
|---|---|---|---|---|---|---|---|
| 1 | 2026-12-14 | Jele | POST /api/auctions/1/bids `{"amount":-50}` | 400 | Budet sparades: startprojektets regel kontrollerade bara decimaler | Ja | B3 implementerad med TDD. Se TM-02 |
| 2 | | | POST /api/auctions/1/bids `{"amount":100.555}` | 400 | | | |
| 3 | 2026-12-14 | Jele | Bud lägre än högsta bud (50 mot 100) | 400 | Budet sparades (repository gav inget fel → 201). Visat av rött integrationstest, commit `66a4543` | Ja | B2 implementerad med TDD, commit `2be645e`. Se TM-01 |
| 4 | 2026-12-14 | Jele | Säljaren budar på egen auktion | 400 (enligt B4) | Budet sparades. Visat av rött integrationstest, commit `60f4ba8` | Ja | B4 implementerad med TDD. Se TM-03 |
| 5 | | | POST /api/auctions med passerad endTime | 400 | | | |
| 6 | | | Bud utan inloggning | 401 | | | |
| 7 | | | Bud på /api/auctions/999/bids | 404 | | | |
| 8 | | | Registrera samma e-post två gånger | 409/400 | | | |
| 9 | 2026-12-14 | Jele | Bud på avslutad auktion | 400 (enligt B6) | Budet sparades: `BidRepository` kontrollerade bara att auktionen fanns | Ja | B5 + B6 implementerade med TDD. Se TM-04 |
