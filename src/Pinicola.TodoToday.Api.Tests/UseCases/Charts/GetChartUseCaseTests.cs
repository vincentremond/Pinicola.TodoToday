using System.Collections.Immutable;
using Pinicola.TodoToday.Api.Models;
using Pinicola.TodoToday.Api.Services;
using Pinicola.TodoToday.Api.UseCases.Charts;

namespace Pinicola.TodoToday.Api.Tests.UseCases.Charts;

[TestFixture]
public class GetChartUseCaseTests
{
    private Mock<IChartStorageService> _storageMock = null!;
    private GetChartUseCase _useCase = null!;
    private static readonly CancellationToken Ct = CancellationToken.None;

    [SetUp]
    public void SetUp()
    {
        _storageMock = new Mock<IChartStorageService>();
        _useCase = new GetChartUseCase(_storageMock.Object);
    }

    [Test]
    public async Task ExecuteAsync_WhenChartExists_ReturnsChart()
    {
        // Arrange
        var id = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        var expectedChart = new Chart
        {
            Id = id,
            Name = "My Chart",
            CreatedAt = now,
            UpdatedAt = now,
            Quadrants = new Quadrants
            {
                UrgentImportant = ImmutableList<TodoItem>.Empty,
                ImportantNotUrgent = ImmutableList<TodoItem>.Empty,
                UrgentNotImportant = ImmutableList<TodoItem>.Empty,
                NotUrgentNotImportant = ImmutableList<TodoItem>.Empty,
            },
        };
        _storageMock.Setup(s => s.GetChartAsync(id, Ct)).ReturnsAsync(expectedChart);

        // Act
        var result = await _useCase.ExecuteAsync(id, Ct);

        // Assert
        result.Should().Be(expectedChart);
        _storageMock.Verify(s => s.GetChartAsync(id, Ct), Times.Once);
    }

    [Test]
    public async Task ExecuteAsync_WhenChartDoesNotExist_ReturnsNull()
    {
        // Arrange
        var id = Guid.NewGuid();
        _storageMock.Setup(s => s.GetChartAsync(id, Ct)).ReturnsAsync((Chart?)null);

        // Act
        var result = await _useCase.ExecuteAsync(id, Ct);

        // Assert
        result.Should().BeNull();
        _storageMock.Verify(s => s.GetChartAsync(id, Ct), Times.Once);
    }
}
