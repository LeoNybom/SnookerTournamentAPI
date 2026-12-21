using Moq;
using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Repositories;
using SnookerTournamentAPI.Services;

namespace SnookerTournamentAPI.Tests
{
    public class TournamentServiceTests
    {
        [Fact]
        public async Task RegisterPlayerAsync_PlayerAlreadyRegistered_ReturnsAlreadyRegisteredAndDoesNotAdd()
        {
            // Arrange
            var tournamentRepository = new Mock<ITournamentRepository>();
            var playerRepository = new Mock<IPlayerRepository>();

            tournamentRepository.Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(new Tournament { Id = 1 });
            playerRepository.Setup(r => r.GetByIdAsync(5))
                .ReturnsAsync(new Player { Id = 5 });
            tournamentRepository.Setup(r => r.IsPlayerRegisteredAsync(1, 5))
                .ReturnsAsync(true);

            var service = new TournamentService(tournamentRepository.Object, playerRepository.Object);

            // Act
            var result = await service.RegisterPlayerAsync(1, 5);

            // Assert
            Assert.Equal(RegistrationResult.AlreadyRegistered, result);
            tournamentRepository.Verify(r => r.AddRegistrationAsync(It.IsAny<TournamentRegistration>()), Times.Never);
        }

        [Fact]
        public async Task RegisterPlayerAsync_TournamentFull_ReturnsTournamentFullAndDoesNotAdd()
        {
            // Arrange
            var tournamentRepository = new Mock<ITournamentRepository>();
            var playerRepository = new Mock<IPlayerRepository>();

            tournamentRepository.Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(new Tournament { Id = 1 });
            playerRepository.Setup(r => r.GetByIdAsync(5))
                .ReturnsAsync(new Player { Id = 5 });
            tournamentRepository.Setup(r => r.IsPlayerRegisteredAsync(1, 5))
                .ReturnsAsync(false);
            tournamentRepository.Setup(r => r.GetRegistrationCountAsync(1))
                .ReturnsAsync(16);

            var service = new TournamentService(tournamentRepository.Object, playerRepository.Object);

            // Act
            var result = await service.RegisterPlayerAsync(1, 5);

            // Assert
            Assert.Equal(RegistrationResult.TournamentFull, result);
            tournamentRepository.Verify(r => r.AddRegistrationAsync(It.IsAny<TournamentRegistration>()), Times.Never);
        }

        [Fact]
        public async Task RegisterPlayerAsync_FifteenRegistered_ReturnsSuccessAndAdds()
        {
            // Arrange
            var tournamentRepository = new Mock<ITournamentRepository>();
            var playerRepository = new Mock<IPlayerRepository>();

            tournamentRepository.Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(new Tournament { Id = 1 });
            playerRepository.Setup(r => r.GetByIdAsync(5))
                .ReturnsAsync(new Player { Id = 5 });
            tournamentRepository.Setup(r => r.IsPlayerRegisteredAsync(1, 5))
                .ReturnsAsync(false);
            tournamentRepository.Setup(r => r.GetRegistrationCountAsync(1))
                .ReturnsAsync(15);

            var service = new TournamentService(tournamentRepository.Object, playerRepository.Object);

            // Act
            var result = await service.RegisterPlayerAsync(1, 5);

            // Assert
            Assert.Equal(RegistrationResult.Success, result);
            tournamentRepository.Verify(r => r.AddRegistrationAsync(It.IsAny<TournamentRegistration>()), Times.Once);
        }

        [Fact]
        public async Task RegisterPlayerAsync_PlayerNotRegistered_ReturnsPlayerNotFoundAndDoesNotAdd()
        {
            // Arrange
            var tournamentRepository = new Mock<ITournamentRepository>();
            var playerRepository = new Mock<IPlayerRepository>();

            tournamentRepository.Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(new Tournament { Id = 1 });
            playerRepository.Setup(r => r.GetByIdAsync(99))
                .ReturnsAsync((Player?)null);

            var service = new TournamentService(tournamentRepository.Object, playerRepository.Object);

            // Act
            var result = await service.RegisterPlayerAsync(1, 99);

            // Assert
            Assert.Equal(RegistrationResult.PlayerNotFound, result);
            tournamentRepository.Verify(r => r.AddRegistrationAsync(It.IsAny<TournamentRegistration>()), Times.Never);
        }

        [Theory]
        [InlineData(8)]
        [InlineData(16)]
        public async Task DrawMatchesAsync_ValidCount_PairsEachPlayerExactlyOnce(int playerCount)
        {
            // Arrange
            var players = Enumerable.Range(1, playerCount)
                .Select(i => new Player { Id = i })
                .ToList();

            var tournamentRepository = new Mock<ITournamentRepository>();
            tournamentRepository.Setup(r => r.GetPlayersAsync(1))
                .ReturnsAsync(players);

            var service = new TournamentService(tournamentRepository.Object, new Mock<IPlayerRepository>().Object);

            // Act
            var matches = await service.DrawMatchesAsync(1);

            // Assert
            Assert.Equal(playerCount / 2, matches.Count);
            var playerIds = matches.SelectMany(m => new[] { m.Player1Id, m.Player2Id }).ToList();
            Assert.Equal(playerCount, playerIds.Distinct().Count());
            tournamentRepository.Verify(r => r.AddMatchesAsync(matches), Times.Once);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(7)]
        [InlineData(9)]
        public async Task DrawMatchesAsync_InvalidCount_ThrowsAndDoesNotSave(int playerCount)
        {
            // Arrange
            var players = Enumerable.Range(1, playerCount)
                .Select(i => new Player { Id = i })
                .ToList();

            var tournamentRepository = new Mock<ITournamentRepository>();
            tournamentRepository.Setup(r => r.GetPlayersAsync(1))
                .ReturnsAsync(players);

            var service = new TournamentService(tournamentRepository.Object, new Mock<IPlayerRepository>().Object);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.DrawMatchesAsync(1));
            tournamentRepository.Verify(r => r.AddMatchesAsync(It.IsAny<List<SnookerTournamentAPI.Models.Match>>()), Times.Never);
        }
    }
}
