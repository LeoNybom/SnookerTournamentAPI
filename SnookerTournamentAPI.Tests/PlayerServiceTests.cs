using Moq;
using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Repositories;
using SnookerTournamentAPI.Services;

namespace SnookerTournamentAPI.Tests
{
    public class PlayerServiceTests
    {
        [Fact]
        public async Task CreateAsync_DuplicateEmail_ThrowsAndDoesNotSave()
        {
            // Arrange
            var repository = new Mock<IPlayerRepository>();
            repository.Setup(r => r.EmailExistsAsync("ronnie@snooker.com"))
                .ReturnsAsync(true);

            var service = new PlayerService(repository.Object);

            var player = new Player
            {
                FirstName = "Ronnie",
                LastName = "O'Sullivan",
                Email = "ronnie@snooker.com"
            };

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.CreateAsync(player));

            repository.Verify(r => r.AddAsync(It.IsAny<Player>()), Times.Never);
        }

        [Fact]
        public async Task CreateAsync_NewEmail_SavesPlayerAndReturnsIt()
        {
            // Arrange
            var repository = new Mock<IPlayerRepository>();
            repository.Setup(r => r.EmailExistsAsync("judd@snooker.com"))
                .ReturnsAsync(false);

            var service = new PlayerService(repository.Object);

            var player = new Player
            {
                FirstName = "Judd",
                LastName = "Trump",
                Email = "judd@snooker.com"
            };

            // Act
            var result = await service.CreateAsync(player);

            // Assert
            repository.Verify(r => r.AddAsync(player), Times.Once);
            Assert.Same(player, result);
        }
    }
}
