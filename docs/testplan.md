# Testplan

> Underhålls löpande under projektet.

## 1. Vad ska verifieras och prioriterade risker

| Risk | Varför viktig | Prioritet | Testas med |
|---|---|---|---|
| Ogiltiga bud godtas (för lågt, negativt, efter sluttid) | Fel vinnare/pris | Hög | Enhet + API |
| Åtkomst utan inloggning/admin | Säkerhet | Hög | API |
| Fel vinnare vid sluttid / lika bud | Kärnregel | Hög | Enhet + integration |
| Data sparas/hämtas fel i databasen | Dataintegritet | Medel | Integration |
| _fyll på…_ | | | |

## 2. Testnivåer och motivering

| Nivå | Verktyg | Vad | Varför |
|---|---|---|---|
| Manuell/utforskande | Postman | Hela API:et, oväntade anrop | Hittar beteenden vi inte förutsett |
| Enhetstester | xUnit + NSubstitute | Budregler, validering, handlers | Snabba, isolerade, TDD |
| Integrationstester | xUnit + testdatabas (MySQL) | Repositories + SQL | Verifierar riktig databasåtkomst |
| API-tester | Postman/Newman | Statuskoder, svar, inloggning, behörighet | Testar hela HTTP-flödet |

## 3. Testdata och testmiljö

- Gemensam utvecklingsdatabas: `user06` på skolans MySQL-server
- Separat testdatabas: `user06_test` (eller lokal Docker-MySQL), återställs före varje integrationstest av `TestDatabaseFixture`
- Testanvändare: _t.ex. seller@test.se, buyer@test.se, admin@test.se_
- CI: GitHub Actions med MySQL-service

## 4. Resultat

| Datum | Testsvit | Antal | Godkända | Misslyckade | Kommentar |
|---|---|---|---|---|---|
| | | | | | |

## 5. Avvikelser

Se [observationer.md](observationer.md).

## 6. Kvarvarande begränsningar och risker

- _fylls i mot slutet_
