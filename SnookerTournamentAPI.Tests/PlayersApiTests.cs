using System.Net;
using System.Net.Http.Json;
using SnookerTournamentAPI.Models;

namespace SnookerTournamentAPI.Tests
{
    // Integrationstester mot riktig HTTP och testdatabas.
    // Krav: KRAV-01 (registrera, dubblett nekas) och KRAV-02 (hämta spelare).
    public class PlayersApiTests : IClassFixture<TestWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public PlayersApiTests(TestWebApplicationFactory factory)
        {
            factory.ResetDatabase();
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task PostPlayer_ValidPlayer_Returns201AndPlayerCanBeFetched()
        {
            // Arrange
            var player = NewPlayer("ronnie@snooker.com");

            // Act
            var response = await _client.PostAsJsonAsync("/api/players", player);
            var created = await response.Content.ReadFromJsonAsync<Player>();
            var fetched = await _client.GetAsync($"/api/players/{created!.Id}");

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            Assert.Equal(HttpStatusCode.OK, fetched.StatusCode);
        }

        [Fact]
        public async Task PostPlayer_DuplicateEmail_Returns409()
        {
            // Arrange
            await _client.PostAsJsonAsync("/api/players", NewPlayer("judd@snooker.com"));

            // Act
            var response = await _client.PostAsJsonAsync("/api/players", NewPlayer("judd@snooker.com"));

            // Assert
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        }

        [Fact]
        public async Task GetAllPlayers_AfterPost_Returns200AndContainsPlayer()
        {
            // Arrange
            var posted = await _client.PostAsJsonAsync("/api/players", NewPlayer("alla@snooker.com"));
            var created = await posted.Content.ReadFromJsonAsync<Player>();

            // Act
            var response = await _client.GetAsync("/api/players");
            var players = await response.Content.ReadFromJsonAsync<List<Player>>();

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Single(players!);
            Assert.Equal(created!.Id, players![0].Id);
        }

        [Fact]
        public async Task GetPlayerById_UnknownId_Returns404()
        {
            // Act
            var response = await _client.GetAsync("/api/players/999");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        private static Player NewPlayer(string email) => new()
        {
            FirstName = "Testspelare",
            LastName = "Test",
            Email = email
        };
    }
}
