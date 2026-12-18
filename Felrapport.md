# Felrapport: Dubblett-e-post ger 500 i stället för 409

**Status:** Åtgärdad. Verifierad med integrationstestet `PostPlayer_DuplicateEmail_Returns409`.
**Krav:** KRAV-01 (Två spelare får inte registreras med samma e-postadress).
**Allvarlighetsgrad:** Medel. Kravet förhindrar dubbletter, men felet ger ett serverfel och ett oförklarligt svar.
**Upptäckt:** 2026-12-16, under enhetstestning av `PlayersController`.

## Beskrivning

`POST /api/players` med en e-postadress som redan finns i systemet ska svara `409 Conflict`. I stället kastas ett `InvalidOperationException` från `PlayerService.CreateAsync`. Controllern fångar inte undantaget, så det blir ett serverfel (500). Klienten får inget begripligt felmeddelande, och en felaktig indata ser ut som ett fel på servern.

## Återskapande steg

1. Starta API:t (`SnookerTournamentAPI`, profil `http`).
2. Öppna Swagger på `http://localhost:5233/swagger`.
3. Anropa `POST /api/players` med body:
   ```json
   { "firstName": "Test", "lastName": "Spelare", "email": "test@test.se" }
   ```
   Svar: `201 Created`.
4. Anropa exakt samma `POST /api/players` igen.

## Förväntat beteende

Steg 4 svarar `409 Conflict` med meddelandet "E-postadressen finns redan.", och ingen spelare sparas.

## Faktiskt beteende

Steg 4 kastar `InvalidOperationException: E-postadressen finns redan.` som inte hanteras. Servern svarar med ett serverfel (`500 Internal Server Error`).

Observation: Enhetstestet `Create_DuplicateEmail_ReturnsConflict` visade att undantaget bubblar upp ur controllern innan åtgärden. Själva HTTP-statuskoden 500 är inte observerad i felläget utan är en följd av ASP.NET Core:s standardhantering av ohanterade undantag.

## Frekvens

Alltid, vid varje dubblett-e-post.

## Skärmdumpar och loggar

Inga i denna rapport. Lägg till Swagger-skärmdump och serverloggen om läraren kräver det.

## Systeminformation

- Operativsystem: Windows 11 Home 10.0.26300
- Ramverk: .NET 8 (`net8.0`)
- Entity Framework Core: 8.0.33
- Testramverk: xUnit 2.5.3, Moq 4.21.0
- Databas: SQL Server (lokal `localhost`), ej testad i felläget. Testerna körs mot SQLite in-memory.

## Åtgärd och verifiering

- **Orsak:** `PlayersController.Create` saknade felhantering för `InvalidOperationException`.
- **Åtgärd:** Controllern fångar undantaget och returnerar `Conflict(ex.Message)`.
- **Test:** `Create_DuplicateEmail_ReturnsConflict` (enhetstest, RED → GREEN).
- **Retest:** `PostPlayer_DuplicateEmail_Returns409` (integrationstest) passerar.
