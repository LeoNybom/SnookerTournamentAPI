# Red → Green → Refactor: logg per krav

Varje krav följde cykeln: skriv test (RED), se det falla av rätt anledning, skriv minsta kod (GREEN), städa upp och kör alla tester igen (REFACTOR).

## KRAV-01: Registrera spelare (dubblett-e-post nekas)

- **RED:** `Create_DuplicateEmail_ReturnsConflict` fallerade med `InvalidOperationException`. Rätt anledning: controllern hanterade inte felet.
- **GREEN:** `PlayersController.Create` fångar `InvalidOperationException` och returnerar `Conflict`.
- **REFACTOR:** Ingen ändring. Felhanteringen ligger där den hör hemma, i controllern. `PlayerService` var redan korrekt.

## KRAV-04: Dubbelanmälan

- **RED:** `RegisterPlayerAsync_PlayerAlreadyRegistered_ReturnsAlreadyRegisteredAndDoesNotAdd` fick `Success` i stället för `AlreadyRegistered`. Rätt anledning: ingen kontroll fanns.
- **GREEN:** `TournamentService` kontrollerar `IsPlayerRegisteredAsync` och returnerar `AlreadyRegistered`. TODO-kommentaren togs bort.
- **REFACTOR:** Ingen ändring. Metoden fanns redan i repositoryt, så ingen ny kod behövdes.

## KRAV-05: Max 16 deltagare

- **RED:** `RegisterPlayerAsync_TournamentFull_ReturnsTournamentFullAndDoesNotAdd` fick `Success` i stället för `TournamentFull`. Rätt anledning: ingen gräns fanns.
- **GREEN:** Kontroll av `GetRegistrationCountAsync(...) >= 16` returnerar `TournamentFull`.
- **REFACTOR:** Talet 16 ersattes med konstanten `MaxParticipants`. Samma värde, men namnet förklarar regeln.
- **Gränsvärde:** `RegisterPlayerAsync_FifteenRegistered_ReturnsSuccessAndAdds` passerade direkt. Det är ett skydd mot att gränsen flyttas av misstag, inte en egen RED-cykel.

## KRAV-07: Lottning

- **RED:** Sex tester fallerade med `NotImplementedException`. Rätt anledning: lottningen var inte implementerad. Positiva fall (8 och 16) och negativa fall (0, 1, 7, 9) skrevs i samma steg.
- **GREEN:** `CreateDraw` kastar `InvalidOperationException` vid färre än 8 eller ojämnt antal. Annars blandas spelarna och paras två och två.
- **REFACTOR:**
  - Talet 8 ersattes med konstanten `MinParticipantsForDraw`.
  - En gammal kommentar ("Vad händer om någon försöker lotta sju spelare?") som redan var besvarad togs bort.
  - Controllern fångar felet och returnerar `BadRequest` (400).

## Resultat

Alla 22 tester passerar före och efter REFACTOR-steget. REFACTOR ändrade inte beteendet, bara namn och struktur.
