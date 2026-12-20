# Arbetsfördelning och individuella bidrag

| Person | GitHub | Funktioner (TDD) | Testansvar | Övrigt (CI/deploy/dokument) |
|---|---|---|---|---|
| Ismail Jelec | Ismail-Jelec | 3: Lista aktiva auktioner, sorterade<br>5: Filtrera på status och kategori<br>6: Beskrivning och startpris | Enhets-, integrations- och API-test för sina funktioner | |
| Albin |albinf02 | 10: Auktioner jag budat på | Enhets-, integrations- och API-test för sina funktioner | Postman-collection för befintliga endpoints<br>CI: statisk kodanalys och dependency gate |
| Abdimajid Jele | AbdimajidJele | 8: Budregler<br>7: Mina auktioner | Enhets-, integrations- och API-test för sina funktioner | Grundstruktur: testprojekt, CI-workflow, dokument |
| Ayaan | Gubuz | 11: Admin – avbryta auktion | Enhets-, integrations- och API-test för sina funktioner | CI: driftsättning till molnet med secrets |

Numren hänvisar till kraven i projektuppgiften.

### Samordning

- **Startpris (Ismail) och budregler (Abdimajid):** regeln "första budet minst startpriset" kräver startpriset. Ismails del mergas först.
- **Admin (Ayaan) och budregler (Abdimajid):** bud på en avbruten auktion ska nekas. De kommer överens om vem som skriver kontrollen.
- **Databasändringar i `auctions`:** görs av Ismail (kategori, beskrivning, startpris) för att undvika konflikter.

## Arbetssätt

- En branch per uppgift: `feature/<kort-namn>`
- Ingen direkt push till `main` – allt via pull request som granskas av minst en annan
- Varje funktion: regel i `rules.md` → test som misslyckas → kod → PR
