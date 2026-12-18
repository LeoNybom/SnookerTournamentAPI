using Microsoft.AspNetCore.Mvc;
using Moq;
using SnookerTournamentAPI.Controllers;
using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Services;

namespace SnookerTournamentAPI.Tests
{
    public class PlayersControllerTests
    {
        [Fact]
        public async Task Create_DuplicateEmail_ReturnsConflict()
        {
            // Arrange
            var playerService = new Mock<IPlayerService>();
            playerService.Setup(s => s.CreateAsync(It.IsAny<Player>()))
                .ThrowsAsync(new InvalidOperationException("E-postadressen finns redan."));

            var controller = new PlayersController(playerService.Object);

            var player = new Player
            {
                FirstName = "Ronnie",
                LastName = "O'Sullivan",
                Email = "ronnie@snooker.com"
            };

            // Act
            var result = await controller.Create(player);

            // Assert
            Assert.IsType<ConflictObjectResult>(result);
        }
    }
}
