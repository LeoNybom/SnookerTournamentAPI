# Snooker Tournament API

Startprojekt för den individuella examinationen i **Testdriven utveckling (TDD)** – Systemutvecklare .NET, Systementor AB.

Projektet är ett **ASP.NET Core Web API** för att hantera spelare, snookerturneringar och tävlingsanmälningar. En del funktionalitet är redan implementerad. Andra affärsregler är avsiktligt ofärdiga och ska utvecklas och testas utifrån den separata inlämningsuppgiften.

## Tekniker

- .NET 8 / ASP.NET Core Web API
- Entity Framework Core med SQL Server
- Code First och migrations
- Dependency Injection (DI)
- Controllers, services och repositories
- Swagger för manuell API-testning

## Förutsättningar

- .NET 8 SDK och exempelvis Visual Studio
- En lokalt installerad och startad **SQL Server** som kan nås via `localhost`
- Behörighet att skapa databasen med Windows-autentisering

## Kom igång

1. Klona repositoryt:

   ```bash
   git clone https://github.com/robertjohansson-sys/SnookerTournamentAPI.git
   ```

2. Öppna `SnookerTournamentAPI.slnx` i Visual Studio.
3. Kontrollera anslutningssträngen i `SnookerTournamentAPI/appsettings.json`:

   ```text
   Server=localhost;Database=SnookerMatchDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True
   ```

4. Starta **SnookerTournamentAPI** med utvecklingsprofilen `http` eller `https`.
5. Öppna Swagger. Med `http`-profilen är adressen normalt:

   **http://localhost:5233/swagger**

Vid uppstart använder `DataInitializer` Entity Framework Cores `MigrateAsync()` för att applicera befintliga migrations och skapa databasen om den saknas. Därefter läggs grunddata in om respektive tabell är tom. Det behövs därför normalt inte något manuellt `Update-Database` för det medföljande databasschemat.

**Obs:** SQL Server måste vara installerad, igång och tillgänglig. Om din instans inte heter `localhost` behöver anslutningssträngen anpassas.

## Grunddata

Vid första uppstart skapas bland annat turneringen **Karlstad Snooker Open** och nio spelare, exempelvis Ronnie O'Sullivan, Judd Trump och Mark Selby. Spelarna är inte automatiskt anmälda till turneringen.

Grunddata är till för manuell kontroll i Swagger. Automatiserade tester ska skapa och isolera sin egen testdata.

## API-endpoints

| Metod | Endpoint | Beskrivning |
|---|---|---|
| GET | `/api/players` | Hämta alla spelare |
| GET | `/api/players/{id}` | Hämta spelare med ID |
| POST | `/api/players` | Registrera spelare |
| GET | `/api/tournaments` | Hämta turneringar |
| GET | `/api/tournaments/{id}` | Hämta turnering med ID |
| POST | `/api/tournaments/{id}/registrations` | Anmäl en spelare till turneringen |
| GET | `/api/tournaments/{id}/players` | Hämta turneringens deltagare |
| POST | `/api/tournaments/{id}/draw` | Lotta deltagare till matcher (minst 8 och jämnt antal) |

Vid anmälan tar `POST /api/tournaments/{id}/registrations` emot ett **heltal** (`playerId`) som JSON i request body, till exempel `1` – inte ett objekt som `{ "playerId": 1 }`.

## Implementerade krav

Alla affärsregler KRAV-01 till KRAV-07 är implementerade med TDD. Se [TestPlan.md](TestPlan.md) för testfallen, [Acceptansbedömning.md](Acceptansbedömning.md) för resultatet och [Felrapport.md](Felrapport.md) för dokumenterade fel.

## Testning

Kör alla tester från projektmappen:

```bash
dotnet test SnookerTournamentAPI.slnx
```

Testerna är uppdelade i två grupper:

- **Enhetstester** (`PlayerServiceTests`, `TournamentServiceTests`, `PlayersControllerTests`) använder **Moq** för att mocka repositories. Ingen databas behövs.
- **Integrationstester** (`PlayersApiTests`, `TournamentsApiTests`) använder `WebApplicationFactory` och `HttpClient`. De körs mot en **SQLite in-memory-databas**, aldrig mot `SnookerMatchDb`. Miljön `Testing` hoppar över startdata, och varje testklass skapar sin egen testdata.

Testerna är oberoende av startdatan och kan köras upprepade gånger med samma resultat.
