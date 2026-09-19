using Pinicola.TodoToday.Api.Models;
using Pinicola.TodoToday.Api.Services;
using Pinicola.TodoToday.Api.UseCases.Charts;

namespace Pinicola.TodoToday.Api.Tests.UseCases.Charts;

[TestFixture]
public class CreateChartUseCaseTests
{
    private Mock<IChartStorageService> _storageMock = null!;
    private CreateChartUseCase _useCase = null!;
    private static readonly CancellationToken Ct = CancellationToken.None;

    [SetUp]
    public void SetUp()
    {
        _storageMock = new Mock<IChartStorageService>();
        _useCase = new CreateChartUseCase(_storageMock.Object);
    }

    [Test]
    public async Task ExecuteAsync_CreatesAndSavesNewChart()
    {
        // Arrange
        var request = new CreateChartRequest { Name = "New Eisenhower Chart" };

        // Act
        var result = await _useCase.ExecuteAsync(request, Ct);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().NotBe(Guid.Empty);
        result.Name.Should().Be("New Eisenhower Chart");
        result.Quadrants.UrgentImportant.Should().BeEmpty();
        result.Quadrants.ImportantNotUrgent.Should().BeEmpty();
        result.Quadrants.UrgentNotImportant.Should().BeEmpty();
        result.Quadrants.NotUrgentNotImportant.Should().BeEmpty();

        _storageMock.Verify(s => s.SaveChartAsync(It.Is<Chart>(c => c.Name == "New Eisenhower Chart"), Ct), Times.Once);
    }
}
