using Pinicola.TodoToday.Domain.Models;
using Pinicola.TodoToday.Domain.Services;
using Pinicola.TodoToday.Domain.UseCases.Charts;

namespace Pinicola.TodoToday.Api.Tests.UseCases.Charts;

[TestFixture]
public class CreateChartUseCaseTests
{
    [Test]
    public async Task ExecuteAsync_CreatesAndSavesNewChart()
    {
        // Arrange
        var storageMock = StrictMock.For<IChartStorageService>();
        storageMock.Setup(s => s.SaveChartAsync(It.IsAny<Chart>(), CancellationToken.None)).ReturnsAsync((Chart c, CancellationToken _) => c);
        var sut = new CreateChartUseCase(storageMock.Object);
        var request = new CreateChartRequest { Name = "New Eisenhower Chart" };

        // Act
        var result = await sut.ExecuteAsync(request, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().NotBe(Guid.Empty);
        result.Name.Should().Be("New Eisenhower Chart");
        result.Quadrants.UrgentImportant.Should().BeEmpty();
        result.Quadrants.ImportantNotUrgent.Should().BeEmpty();
        result.Quadrants.UrgentNotImportant.Should().BeEmpty();
        result.Quadrants.NotUrgentNotImportant.Should().BeEmpty();
        result.Quadrants.Inbox.Should().BeEmpty();

        storageMock.Verify(s => s.SaveChartAsync(It.Is<Chart>(c => c.Name == "New Eisenhower Chart"), CancellationToken.None), Times.Once);
    }
}
