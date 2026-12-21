# Test Plan: Snooker Tournament API

## 1. Purpose and scope

This test plan describes how the Snooker Tournament API is tested against requirements KRAV-01 to KRAV-07.

**In scope:**
- Player registration and retrieval (KRAV-01, KRAV-02)
- Tournament registration, duplicate prevention, and maximum participants (KRAV-03, KRAV-04, KRAV-05)
- Participant list (KRAV-06)
- Match draw (KRAV-07)

**Out of scope:**
- Frontend (none exists)
- Notifications (KRAV-VG01, not implemented)
- Performance, security, and load testing

## 2. Test objects

| Component | Files |
|---|---|
| Controllers | `PlayersController`, `TournamentsController` |
| Services | `PlayerService`, `TournamentService` |
| Repositories | `PlayerRepository`, `TournamentRepository` |
| Database | `ApplicationDbContext` (EF Core, migrations) |

## 3. Test levels

| Level | Tool | Purpose |
|---|---|---|
| Unit | xUnit, Moq | Business rules in services and controllers, with repositories mocked |
| Integration | xUnit, `WebApplicationFactory<Program>`, `HttpClient` | HTTP status codes and the full flow through the API, EF Core, and a database |

System and acceptance testing are covered by the integration tests and by the acceptance assessment.

## 4. Test environment

- Windows 11, .NET 8 SDK, xUnit 2.5.3, Moq 4.21.0
- Unit tests: no database
- Integration tests: SQLite in-memory, one database per test class. SQL Server (`SnookerMatchDb`) is never used by tests.
- Environment name `Testing` disables seed data (`DataInitializer`).

## 5. Test cases

| ID | Requirement | Test | Level | Type | Expected result |
|---|---|---|---|---|---|
| TC-01 | KRAV-01 | `PostPlayer_ValidPlayer_Returns201AndPlayerCanBeFetched` | Integration | Positive | 201, player can be fetched |
| TC-02 | KRAV-01 | `PostPlayer_DuplicateEmail_Returns409` | Integration | Negative | 409 |
| TC-03 | KRAV-01 | `CreateAsync_DuplicateEmail_ThrowsAndDoesNotSave` | Unit | Negative | Exception, no save |
| TC-04 | KRAV-01 | `CreateAsync_NewEmail_SavesPlayerAndReturnsIt` | Unit | Positive | Player saved |
| TC-05 | KRAV-01 | `Create_DuplicateEmail_ReturnsConflict` | Unit | Negative | ConflictObjectResult |
| TC-06 | KRAV-02 | `GetPlayerById_UnknownId_Returns404` | Integration | Negative | 404 |
| TC-07 | KRAV-03 | `RegisterPlayer_RegisteredPlayer_Returns200AndAppearsInParticipantList` | Integration | Positive | 200, player in list |
| TC-08 | KRAV-03 | `RegisterPlayer_UnregisteredPlayer_Returns404` | Integration | Negative | 404 |
| TC-09 | KRAV-03 | `RegisterPlayerAsync_FifteenRegistered_ReturnsSuccessAndAdds` | Unit | Boundary | Success, added |
| TC-10 | KRAV-04 | `RegisterPlayer_SamePlayerTwice_Returns409` | Integration | Negative | 409 |
| TC-11 | KRAV-04 | `RegisterPlayerAsync_PlayerAlreadyRegistered_ReturnsAlreadyRegisteredAndDoesNotAdd` | Unit | Negative | AlreadyRegistered, not added |
| TC-12 | KRAV-05 | `RegisterPlayer_SeventeenthPlayer_Returns409` | Integration | Boundary | 409 |
| TC-13 | KRAV-05 | `RegisterPlayerAsync_TournamentFull_ReturnsTournamentFullAndDoesNotAdd` | Unit | Boundary | TournamentFull, not added |
| TC-14 | KRAV-06 | Checked in TC-07 (participant list) | Integration | Positive | Player in list |
| TC-15 | KRAV-07 | `DrawMatchesAsync_ValidCount_PairsEachPlayerExactlyOnce` (8 and 16) | Unit | Positive | Half as many matches, each player once |
| TC-16 | KRAV-07 | `DrawMatchesAsync_InvalidCount_ThrowsAndDoesNotSave` (0, 1, 7, 9) | Unit | Negative | Exception, nothing saved |
| TC-17 | KRAV-07 | `DrawMatches_SevenPlayers_Returns400` | Integration | Negative | 400 |
| TC-18 | KRAV-07 | `DrawMatches_EightPlayers_Returns200AndFourMatches` | Integration | Positive | 200, 4 matches |
| TC-19 | KRAV-02 | `GetAllPlayers_AfterPost_Returns200AndContainsPlayer` | Integration | Positive | 200, player in list |
| TC-20 | Existing | `GetAllTournaments_AfterSeed_Returns200AndContainsTournament` | Integration | Positive | 200, tournament in list |
| TC-21 | Existing | `GetTournamentById_ExistingId_Returns200AndTournament` | Integration | Positive | 200, correct tournament |
| TC-22 | Existing | `GetTournamentById_UnknownId_Returns404` | Integration | Negative | 404 |
| TC-23 | KRAV-03 | `RegisterPlayerAsync_PlayerNotRegistered_ReturnsPlayerNotFoundAndDoesNotAdd` | Unit | Negative | PlayerNotFound, not added |
| TC-24 | KRAV-01, KRAV-03, KRAV-06 | `CreatePlayerThenRegister_PlayerAppearsInParticipantList` | Integration | Positive | Player created via API, registered, and listed |

Note: TC-09, TC-14 and TC-23 pass on the first run. The code already implemented that behavior when the tests were written.

## 6. Test data

- All test data is created by the test itself, through the database or through HTTP.
- No seed data is used. Tests are independent and repeatable.
- Players use the email addresses `spelare{n}@test.se` and `Email` values chosen per test.
- Boundary values: 0, 1, 7, 8, 9, 15, 16, 17 players.

## 7. Risks

| Risk | Impact | Mitigation |
|---|---|---|
| SQLite behaves differently from SQL Server | Integration tests may pass while SQL Server fails | Run the application once against SQL Server (not yet done) |
| Concurrent registrations can exceed 16 | Tournament overfilled | Not tested. Known limitation. |
| Draw can be run more than once per tournament | Duplicate matches | Not in requirements. Not tested. |
| Random draw | Non-deterministic order | Tests check invariants (count, unique players), not order |

## 8. Acceptance criteria

The system is accepted when:
- All unit and integration tests pass (`dotnet test`)
- Each of KRAV-01 to KRAV-07 has at least one passing test
- At least one API test is linked to a requirement (TC-07)
- The application starts against SQL Server
- Known defects are documented in the bug report (`Felrapport.md`)

## 9. Exit criteria

Testing is complete when:
- All planned test cases (TC-01 to TC-24) have been run
- No open blocking defects remain
- The acceptance assessment is documented for KRAV-01 to KRAV-07
- Test results are recorded
