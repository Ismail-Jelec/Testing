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
| B2 | Minsta höjning jämfört med högsta bud (t.ex. 10 kr) | Att bestämma |
| B3 | Belopp: positivt, högst två decimaler | Finns i startprojektet (decimaler) |
| B4 | Får säljaren buda på egen auktion? | Att bestämma |
| B5 | Bud exakt vid sluttiden – giltigt eller inte? | Att bestämma |
| B6 | Bud på avslutad eller avbruten auktion | Att bestämma |
| B7 | Får man höja sitt eget högsta bud? | Att bestämma |

## Avslut och vinnare

| ID | Regel | Status |
|---|---|---|
| V1 | Vinnare = högsta giltiga bud vid sluttid | Att bestämma |
| V2 | Inga bud → ingen vinnare | Att bestämma |
| V3 | Lika bud → först inkomna vinner? | Att bestämma |
| V4 | Samtidiga bud – hur hanteras de? | Att bestämma |

## Avgränsningar

- Betalningar och fullständig kontohantering ingår inte.
