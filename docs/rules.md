# Krav och auktionsregler

> Fyll i tillsammans i gruppen **innan** reglerna implementeras. Varje regel får ett ID (R1, R2 …) som testerna hänvisar till.

## Auktionstyp

Vald typ: **Engelsk auktion (stigande)** – _ändra om gruppen väljer annat_

Produkter/tjänster som auktioneras: _t.ex. begagnad elektronik_

## Användare och behörighet

| ID | Regel | Status |
|---|---|---|
| A1 | Vem får registrera sig? | Att bestämma |
| A2 | Vem får skapa auktioner? | Att bestämma |
| A3 | Endast admin får avbryta en auktion. | Implementerad: `AdminEndpoints.CancelAuctionAsync` (403 om ej admin) |
| A4 | En användare är admin om den finns i tabellen `admins`. Admin skapas med SQL, det finns inget API för att bli admin. | Implementerad: `CancellationRepository.IsAdmin`. Ändrad från `users.is_admin` till egen tabell för att inte krocka med andras ändringar i `users` |
## Auktioner

| ID | Regel | Status |
|---|---|---|
| R1 | Obligatoriska fält: namn, beskrivning, startpris, sluttid, kategori | Att bestämma |
| R2 | Sluttid måste ligga i framtiden (minst X minuter?) | Att bestämma |
| R3 | Status: ej påbörjad / pågående / avslutad / avbruten – hur härleds den? | Att bestämma |
| R4 | Sortering av aktiva auktioner (sluttid, pris, antal bud) | Att bestämma |
| R5 | Filtrering (kategori, status) | Att bestämma |
| R6 | Admin kan avbryta en pågående auktion. En avslutad eller redan avbruten auktion kan inte avbrytas. Svar: 401 om ej inloggad, 403 om ej admin, 404 om auktionen saknas, 400 om den redan är avslutad/avbruten. | Implementerad: `POST /api/auctions/{id}/cancel`, `AuctionCancellation.Validate`, `CancellationRepository`. Se TM-07 |

## Bud

| ID | Regel | Status |
|---|---|---|
| B1 | Ett första bud godtas om det är större än 0 (B3). Startpriset (funktion 6) används **inte** som minsta första bud. | Ej implementerad – känd begränsning |
| B2 | Ett bud måste vara **högre än** nuvarande högsta bud. Ett bud lika med högsta bud nekas. Saknar auktionen bud godtas budet (se B1 för minsta första bud). | Implementerad: `BidRules` + `BidRepository.Create` |
| B3 | Beloppet måste vara **större än 0** och ha högst två decimaler. 0 och negativa belopp nekas med 400. | Implementerad: `BidRules.Validate(amount)` |
| B4 | Säljaren får **inte** buda på sin egen auktion. Bud från säljaren nekas med 400 och sparas inte. | Implementerad: `BidRules` + `BidRepository.Create` |
| B5 | Ett bud som kommer **exakt vid sluttiden** är **inte** giltigt. Auktionen räknas som avslutad från och med sluttiden (samma som `ended` i GET auktion). | Implementerad: `BidRules` + `BidRepository.Create` |
| B6 | Bud på en **avslutad** auktion nekas med 400 och sparas inte. Bud på en **avbruten** auktion (R6) nekas inte än – känd begränsning. | Implementerad för avslutad auktion: `BidRules` + `BidRepository.Create` |
| B7 | En köpare får höja sitt eget högsta bud, så länge det nya budet följer B2. | Implementerad (ingen spärr i `BidRules`) |
| B8 | Ingen minsta höjning utöver B2: varje bud som är högre än högsta budet godtas (minsta steg 0,01 kr enligt B3). | Bestämd – ingen extra regel |

### Gränsfall för B2

| Fall | Beteende | Verifieras av |
|---|---|---|
| Bud lägre än högsta bud (50 mot 100) | Nekas, 400, sparas inte | Enhetstest + integrationstest |
| Bud lika med högsta bud (100 mot 100) | Nekas – det först inkomna budet står kvar | Enhetstest |
| Bud högre än högsta bud (101 mot 100) | Godtas | Enhetstest + integrationstest |
| Inga bud på auktionen | Godtas | Enhetstest |
| Två bud samtidigt | **Ej hanterat.** Båda anropen kan läsa samma högsta bud innan något sparas, så båda kan godtas. Kvarvarande risk. | – |

## Avslut och vinnare

| ID | Regel | Status |
|---|---|---|
| V1 | Vinnaren är köparen med högsta budet när auktionen är avslutad (nu ≥ sluttid). Visas som `winnerId` i GET auktion och i mina auktioner. | Implementerad: `AuctionEndpoints.GetAuctionByIdAsync`, `MyAuctions` (S5) |
| V2 | Inga bud → ingen vinnare (`winnerId` är `null`). | Implementerad – testas i `MyAuctionsTests.Summarize_IncludesAuctionWithoutBids` |
| V3 | Lika bud kan inte uppstå, eftersom ett bud lika med högsta budet nekas (B2). Det först inkomna budet står kvar. | Implementerad via B2 |
| V4 | Samtidiga bud hanteras inte. Två anrop kan läsa samma högsta bud och båda godtas. Åtgärd: transaktion eller låsning i databasen. | Ej hanterat – kvarvarande risk |

## Avgränsningar

- Betalningar och fullständig kontohantering ingår inte.

## Mina bud (funktion 10, Albin)

| ID | Regel | Status |
|---|---|---|
| M1 | `GET /api/users/me/bids` kräver inloggning, annars 401 | Implementeras |
| M2 | Listan visar varje auktion där användaren lagt minst ett bud, en gång per auktion, även avslutade | Implementeras |
| M3 | Per auktion visas: id, namn, sluttid, om den är avslutad, mitt högsta bud och auktionens högsta bud | Implementeras |
| M4 | Status: pågående och mitt bud högst → `Leading`. Pågående och annans bud högre → `Outbid`. Avslutad och mitt bud högst → `Won`. Avslutad och annans bud högre → `Lost`. | Implementeras |
| M5 | En auktion räknas som avslutad när nuvarande tid är lika med eller senare än sluttiden (samma som `GET /api/auctions/{id}`) | Implementeras |
| M6 | Sorteras på sluttid, den som slutar först överst | Implementeras |

## Mina auktioner (funktion 7, Abdimajid)

| ID | Regel | Status |
|---|---|---|
| S1 | `GET /api/users/me/auctions` kräver inloggning, annars 401 | Implementerad |
| S2 | Listan visar **alla** auktioner där användaren är säljare: pågående och avslutade, med eller utan bud. Andras auktioner visas aldrig. | Implementerad |
| S3 | Per auktion visas: id, namn, sluttid, om den är avslutad, antal bud, högsta bud (`null` om inga bud) och vinnare (`null` om inga bud eller om auktionen pågår) | Implementerad |
| S4 | En auktion räknas som avslutad när nuvarande tid är lika med eller senare än sluttiden (samma som B5 och M5) | Implementerad |
| S5 | Vinnaren är köparen med högsta budet. Lika bud kan inte uppstå (B2). | Implementerad |
| S6 | Sorteras på sluttid, den som slutar först överst (samma som M6) | Implementerad |

**Avgränsning:** "ej påbörjade" auktioner finns inte i systemet. En auktion startar när den skapas, eftersom databasen saknar starttid.

