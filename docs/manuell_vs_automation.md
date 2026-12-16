# Manuell och automatiserad testning

## Syfte

Syftet med testning är att hitta fel i programmet, både nuvarande fel och fel som kan uppstå i framtiden. Därför har vi automatiserade tester som körs vid varje push. När ett av dem börjar faila betyder det troligtvis att någon har mergat kod som har förstört något. Utan automatiserade tester skulle vi märka felen mycket senare. Manuella tester är bra i början, eftersom man kan testa koden på många olika sätt innan man skickar ut den.

## Manuell testning

Vi testade API:et manuellt med Postman, där vi skickade anrop och kollade svaren, och med DataGrip, där vi kollade vad som faktiskt sparades i databasen. Vi använde utforskande testning: vi prövade konstiga och felaktiga värden, till exempel negativa bud, för låga bud, bud på avslutade auktioner och `?status=banan`. Allt vi hittade skrev vi ner i [observationer.md](observationer.md).

## Automatiserad testning

Vi har tre typer av automatiserade tester:

- **Enhetstester (xUnit):** testar reglerna utan databas, till exempel sortering och filtrering av auktioner. De är snabbast att skriva och köra.
- **Integrationstester:** testar mot en riktig testdatabas (`user06_test`), till exempel att kategori och startpris sparas och kan läsas tillbaka. De är långsammare eftersom de använder en riktig databas.
- **API-tester (Postman/Newman):** testar hela flödet, alltså registrera, logga in, skapa auktion, buda och logga ut.

Alla tester körs automatiskt i GitHub Actions, och en PR kan inte mergas om något test är rött.

## Exempel på testfall

Vi hade många testfall. Ett av dem var att man kunde lägga ett negativt bud (-50) och att det sparades. Först hittade vi felet med ett manuellt test i Postman. Sen gjorde vi ett automatiserat test för det, så att vi märker direkt om det går sönder igen i framtiden på grund av någon merge.

## Jämförelse

| | Manuell testning | Automatiserad testning |
|---|---|---|
| Hittar nya, oväntade fel | Bra | Dåligt, testar bara det man har tänkt på |
| Upprepa samma test | Långsamt och tråkigt | Snabbt, tar några sekunder |
| Körs vid varje push | Nej | Ja, i CI (GitHub Actions) |
| Kräver | En människa som testar | Att någon skriver testet först |
| Verktyg i projektet | Postman, DataGrip | xUnit, NSubstitute, Newman |

Manuell testning hittar felen och automatiserad testning ser till att de inte kommer tillbaka, därför behövs båda.

## Resultat och observationer

Med hjälp av manuell testning hittade vi runt 4 buggar, och alla gjordes om till automatiserade tester med TDD. Vi hade också ett problem när röda tester hamnade i main, för då slutade main att fungera för alla. Därför lade vi till en quality gate som stoppar en merge om testerna inte är gröna. Vi skrev också ett integrationstest för kategori, och det visade att databasen saknade en kolumn innan koden kunde gå ut.
