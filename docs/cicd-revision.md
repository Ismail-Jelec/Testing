# CI/CD-revision

## Syfte

CI (Continuous Integration) betyder att koden byggs och testas automatiskt vid varje push och pull request. CD (Continuous Deployment) betyder att koden driftsätts automatiskt när den har godkänts. Syftet är att fel ska upptäckas innan de når `main`, och att det som ligger i `main` alltid är det som körs live.

## CI: vad som händer vid push och pull request

Pipelinen finns i `.github/workflows/ci.yml` och har tre kontrolljobb:

- **build-and-test:** bygger projektet och kör enhets-, integrations- och API-tester mot en MySQL-container.
- **dependency-gate:** stoppar leveransen om något NuGet-paket har en känd sårbarhet med allvarlighetsgrad High eller Critical.
- **codeql:** statisk kodanalys som letar efter säkerhetsproblem i C#-koden.

`main` är skyddad: en pull request kräver ett godkännande och att `build-and-test` är grön.

## CD: driftsättning till molnet

API:et körs i en Docker-container på Render: https://simple-auctions-2h45.onrender.com

- **Dockerfile:** byggs i två steg (SDK för att bygga, mindre runtime-image för att köra). Containern körs som en icke-root-användare (`USER $APP_UID`) för att begränsa skadan om någon tar sig in.
- **deploy-jobbet:** körs bara vid push till `main` och bara när alla tre kontrolljobben är gröna (`needs`). Det anropar Renders Deploy Hook och väntar sedan och kontrollerar att `GET /` svarar. På en pull request hoppas jobbet över (Skipped).

## Secrets

Inga lösenord eller hemliga adresser finns i koden:

| Hemlighet | Var den finns |
|---|---|
| Render Deploy Hook | GitHub Secret `RENDER_DEPLOY_HOOK_URL` |
| Databasens connection string (drift) | Miljövariabel `ConnectionStrings__AuctionDatabase` i Render |
| Databasens connection string (lokalt) | `dotnet user-secrets` på egen dator |

Om deploy-hooken läckte skulle vem som helst kunna starta en ny driftsättning. Om connection string läckte skulle vem som helst kunna läsa och ändra databasen.

## Jämförelse: före och efter

| | Före | Efter |
|---|---|---|
| Driftsättning | Manuellt, eller inte alls | Automatiskt efter merge till `main` |
| Vad som körs live | Okänt | Alltid senaste godkända `main` |
| Röd kod i drift | Kunde hända | Stoppas, deploy kräver gröna jobb |
| Hemligheter | Risk att de hamnar i koden | GitHub Secrets och Render-miljövariabler |

## Resultat och observationer

- Deploy-jobbet kördes grönt efter merge till `main` och verifierade att API:et svarade. Live-API:et hämtade auktioner från `user06`.
- Under arbetet gav lokala anrop 500 på grund av fel i den lokala anslutningssträngen. Felet låg i miljön, inte i koden. Det visar varför samma konfiguration måste hanteras noga i alla miljöer.
- **Begränsning:** Render Free plan somnar efter en stunds inaktivitet, så första anropet kan ta upp till en minut. Därför väntar deploy-jobbet innan det verifierar.
- **Risk:** inloggningen saknar begränsning av antal försök, och nu när API:et är publikt är risken större. Åtgärd: rate limiting (se testplanen avsnitt 6).
