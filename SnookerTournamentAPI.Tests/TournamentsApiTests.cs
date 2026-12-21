using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using SnookerTournamentAPI.Data;
using SnookerTournamentAPI.Models;

namespace SnookerTournamentAPI.Tests
{
    // Integrationstester mot riktig HTTP och testdatabas.
    // Krav: KRAV-03 till KRAV-07 via API:t.
    public class TournamentsApiTests : IClassFixture<TestWebApplicationFactory>
    {
        private readonly TestWebApplicationFactory _factory;
        private readonly HttpClient _client;

        public TournamentsApiTests(TestWebApplicationFactory factory)
        {
            _factory = factory;
            _factory.ResetDatabase();
            _client = factory.CreateClient();
        }

        // Automatiserat API-test för KRAV-03 och KRAV-06:
        // en registrerad spelare kan anmälas och syns i deltagarlistan.
        [Fact]
        public async Task RegisterPlayer_RegisteredPlayer_Returns200AndAppearsInParticipantList()
        {
            // Arrange
            var tournamentId = SeedTournament();
            var playerId = SeedPlayers(1)[0];

            // Act
            var response = await _client.PostAsJsonAsync(
                $"/api/tournaments/{tournamentId}/registrations", playerId);
            var participants = await _client.GetFromJsonAsync<List<Player>>(
                $"/api/tournaments/{tournamentId}/players");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains(participants!, p => p.Id == playerId);
        }

        // Hela flödet enbart via API:t: skapa spelare, anmäl, hämta deltagare.
        [Fact]
        public async Task CreatePlayerThenRegister_PlayerAppearsInParticipantList()
        {
            // Arrange
            var tournamentId = SeedTournament();
            var newPlayer = new Player { FirstName = "Flöde", LastName = "Test", Email = "flode@test.se" };
            var created = await (await _client.PostAsJsonAsync("/api/players", newPlayer))
                .Content.ReadFromJsonAsync<Player>();

            // Act
            var registerResponse = await _client.PostAsJsonAsync(
                $"/api/tournaments/{tournamentId}/registrations", created!.Id);
            var participants = await _client.GetFromJsonAsync<List<Player>>(
                $"/api/tournaments/{tournamentId}/players");

            // Assert
            Assert.Equal(HttpStatusCode.OK, registerResponse.StatusCode);
            Assert.Contains(participants!, p => p.Id == created.Id);
        }

        [Fact]
        public async Task RegisterPlayer_UnregisteredPlayer_Returns404()
        {
            // Arrange
            var tournamentId = SeedTournament();

            // Act
            var response = await _client.PostAsJsonAsync(
                $"/api/tournaments/{tournamentId}/registrations", 999);

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task RegisterPlayer_SamePlayerTwice_Returns409()
        {
            // Arrange
            var tournamentId = SeedTournament();
            var playerId = SeedPlayers(1)[0];
            await _client.PostAsJsonAsync($"/api/tournaments/{tournamentId}/registrations", playerId);

            // Act
            var response = await _client.PostAsJsonAsync(
                $"/api/tournaments/{tournamentId}/registrations", playerId);

            // Assert
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        }

        [Fact]
        public async Task RegisterPlayer_SeventeenthPlayer_Returns409()
        {
            // Arrange
            var tournamentId = SeedTournament();
            var playerIds = SeedPlayers(17);
            SeedRegistrations(tournamentId, playerIds.Take(16));

            // Act
            var response = await _client.PostAsJsonAsync(
                $"/api/tournaments/{tournamentId}/registrations", playerIds[16]);

            // Assert
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        }

        [Fact]
        public async Task DrawMatches_SevenPlayers_Returns400()
        {
            // Arrange
            var tournamentId = SeedTournament();
            var playerIds = SeedPlayers(7);
            SeedRegistrations(tournamentId, playerIds);

            // Act
            var response = await _client.PostAsync(
                $"/api/tournaments/{tournamentId}/draw", null);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task DrawMatches_EightPlayers_Returns200AndFourMatches()
        {
            // Arrange
            var tournamentId = SeedTournament();
            var playerIds = SeedPlayers(8);
            SeedRegistrations(tournamentId, playerIds);

            // Act
            var response = await _client.PostAsync(
                $"/api/tournaments/{tournamentId}/draw", null);
            var matches = await response.Content.ReadFromJsonAsync<List<Match>>();

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(4, matches!.Count);
        }

        [Fact]
        public async Task GetAllTournaments_AfterSeed_Returns200AndContainsTournament()
        {
            // Arrange
            var tournamentId = SeedTournament();

            // Act
            var response = await _client.GetAsync("/api/tournaments");
            var tournaments = await response.Content.ReadFromJsonAsync<List<Tournament>>();

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains(tournaments!, t => t.Id == tournamentId);
        }

        [Fact]
        public async Task GetTournamentById_ExistingId_Returns200AndTournament()
        {
            // Arrange
            var tournamentId = SeedTournament();

            // Act
            var response = await _client.GetAsync($"/api/tournaments/{tournamentId}");
            var tournament = await response.Content.ReadFromJsonAsync<Tournament>();

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(tournamentId, tournament!.Id);
        }

        [Fact]
        public async Task GetTournamentById_UnknownId_Returns404()
        {
            // Act
            var response = await _client.GetAsync("/api/tournaments/999");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        // Testdata skapas direkt i testdatabasen så att testerna inte beror av startdata.
        private int SeedTournament()
        {
            using var scope = _factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var tournament = new Tournament { Name = "Testturnering" };
            db.Tournaments.Add(tournament);
            db.SaveChanges();
            return tournament.Id;
        }

        private List<int> SeedPlayers(int count)
        {
            using var scope = _factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var players = Enumerable.Range(1, count)
                .Select(i => new Player
                {
                    FirstName = "Spelare",
                    LastName = i.ToString(),
                    Email = $"spelare{i}@test.se"
                })
                .ToList();
            db.Players.AddRange(players);
            db.SaveChanges();
            return players.Select(p => p.Id).ToList();
        }

        private void SeedRegistrations(int tournamentId, IEnumerable<int> playerIds)
        {
            using var scope = _factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.TournamentRegistrations.AddRange(playerIds.Select(id => new TournamentRegistration
            {
                TournamentId = tournamentId,
                PlayerId = id
            }));
            db.SaveChanges();
        }
    }
}
