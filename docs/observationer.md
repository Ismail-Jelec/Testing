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
| 10 | 2026-12-16 | Albin | GET /api/users/me/bids som köpare, efter auktionens sluttid | `ended: true`, `Won` (M4, M5) | Som förväntat | Nej | – |
| 11 | 2026-12-16 | Albin | GET /api/users/me/bids som säljare utan bud | 200, `[]` (M2) | Som förväntat | Nej | – |
| 12 | 2026-12-16 | Albin | Bud på två auktioner, en avslutad och en pågående | Avslutad först (M6), pågående `Leading` | Som förväntat | Nej | – |
| 13 | 2026-12-16 | Albin | Samma bud (100) skickat två gånger i följd | Andra nekas (B2) | Första 201, andra 400 "Bid must be higher than the current highest bid." | Nej | Dubbelklick skapar inte dubbla bud. Samtidiga anrop hanteras inte, se testplan avsnitt 6 |
| 14 | 2026-12-16 | Albin | Överbjuden av en annan köpare (150 mot 100) | `Outbid`, myHighestBid 100, highestBid 150 (M3, M4) | Som förväntat. Svaret visar inte vem som bjöd | Nej | Se TM-06 |
| 15 | 2026-12-16 | Albin | Nytt eget bud (200) efter att ha blivit överbjuden | En rad, myHighestBid 200, `Leading` (M2–M4) | Som förväntat | Nej | – |
| 16 | 2026-12-16 | Albin | GET /api/auctions/2 jämfört med /me/bids | Samma avslutad/vinnare | `winnerId: 5` stämmer med `Won` | Nej | – |
| 17 | 2026-12-16 | Albin | POST /api/users/me/bids, GET /api/users/me/bid, GET /api/users/me | Felkod, inget 500 | 405, 404, 404, alla med tom body | Delvis | Felsvar har olika format: 400 ger JSON `{message}`, 404/405 tomt. Låg prioritet |
| 18 | 2026-12-16 | Albin | Belopp i svar: POST bud jämfört med GET | Samma format | POST ger `150`, GET ger `150.00` | Ja (låg) | Samma värde, olika format. Ingen åtgärd |