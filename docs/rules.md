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
| A3 | Vilka åtgärder kräver admin? (t.ex. avbryta auktion) | Att bestämma |
| A4 | Hur blir en användare admin? (t.ex. seedad i testdata) | Att bestämma |

## Auktioner

| ID | Regel | Status |
|---|---|---|
| R1 | Obligatoriska fält: namn, beskrivning, startpris, sluttid, kategori | Att bestämma |
| R2 | Sluttid måste ligga i framtiden (minst X minuter?) | Att bestämma |
| R3 | Status: ej påbörjad / pågående / avslutad / avbruten – hur härleds den? | Att bestämma |
| R4 | Sortering av aktiva auktioner (sluttid, pris, antal bud) | Att bestämma |
| R5 | Filtrering (kategori, status) | Att bestämma |

## Bud

| ID | Regel | Status |
|---|---|---|
| B1 | Giltigt första bud: minst startpriset? | Att bestämma |
| B2 | Ett bud måste vara **högre än** nuvarande högsta bud. Ett bud lika med högsta bud nekas. Saknar auktionen bud godtas budet (se B1 för minsta första bud). | Implementerad: `BidRules.Validate(amount, highestBid)` och `BidRepository.Create` (branch `jele/budregler`) |
| B3 | Beloppet måste vara **större än 0** och ha högst två decimaler. 0 och negativa belopp nekas med 400. | Decimaler fanns i startprojektet. Positivt belopp: under arbete (branch `jele/budregler`) |
| B4 | Säljaren får **inte** buda på sin egen auktion. Bud från säljaren nekas med 400 och sparas inte. | Under arbete (branch `jele/budregler`) |
| B5 | Ett bud som kommer **exakt vid sluttiden** är **inte** giltigt. Auktionen räknas som avslutad från och med sluttiden (samma som `ended` i GET auktion). | Under arbete (branch `jele/budregler`) |
| B6 | Bud på en **avslutad** auktion nekas med 400 och sparas inte. (Avbruten auktion: kommer med admin-funktionen.) | Under arbete (branch `jele/budregler`) |
| B7 | Får man höja sitt eget högsta bud? | Att bestämma |
| B8 | Minsta höjning jämfört med högsta bud (t.ex. 10 kr) | Att bestämma |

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
| V1 | Vinnare = högsta giltiga bud vid sluttid | Att bestämma |
| V2 | Inga bud → ingen vinnare | Att bestämma |
| V3 | Lika bud → först inkomna vinner? | Att bestämma |
| V4 | Samtidiga bud – hur hanteras de? | Att bestämma |

## Avgränsningar

- Betalningar och fullständig kontohantering ingår inte.
