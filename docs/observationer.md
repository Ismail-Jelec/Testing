# Observationer från utforskande testning

> Pröva, observera och analysera. Skriv ner allt som avviker från vad ni förväntar er.

| # | Datum | Vem | Test (anrop + data) | Förväntat | Faktiskt | Avvikelse? | Åtgärd |
|---|---|---|---|---|---|---|---|
| 1 | | | POST /api/auctions/1/bids `{"amount":-50}` | 400 | | | |
| 2 | | | POST /api/auctions/1/bids `{"amount":100.555}` | 400 | | | |
| 3 | | | Bud lägre än högsta bud | 400 | | | |
| 4 | | | Säljaren budar på egen auktion | ? | | | |
| 5 | | | POST /api/auctions med passerad endTime | 400 | | | |
| 6 | | | Bud utan inloggning | 401 | | | |
| 7 | | | Bud på /api/auctions/999/bids | 404 | | | |
| 8 | | | Registrera samma e-post två gånger | 409/400 | | | |
