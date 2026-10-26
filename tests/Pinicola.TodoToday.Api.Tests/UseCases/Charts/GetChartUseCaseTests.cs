using System.Collections.Immutable;
using Pinicola.TodoToday.Domain.Models;
using Pinicola.TodoToday.Domain.Services;
using Pinicola.TodoToday.Domain.UseCases.Charts;

namespace Pinicola.TodoToday.Api.Tests.UseCases.Charts;

[TestFixture]
public class GetChartUseCaseTests
{
    [Test]
    public async Task ExecuteAsync_WhenChartExists_ReturnsChart()
    {
        // Arrange
        var storageMock = StrictMock.For<IChartStorageService>();
        var sut = new GetChartUseCase(storageMock.Object);
        var id = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        var expectedChart = new Chart
        {
            Id = id,
            Name = "My Chart",
            CreatedAt = now,
            UpdatedAt = now,
            IsReadOnly = false,
            Quadrants = new Quadrants
            {
                UrgentImportant = ImmutableList<TodoItem>.Empty,
                ImportantNotUrgent = ImmutableList<TodoItem>.Empty,
                UrgentNotImportant = ImmutableList<TodoItem>.Empty,
                NotUrgentNotImportant = ImmutableList<TodoItem>.Empty,
                Inbox = ImmutableList<TodoItem>.Empty,
            },
        };
        storageMock.Setup(s => s.GetChartAsync(id, CancellationToken.None)).ReturnsAsync(expectedChart);

        // Act
        var result = await sut.ExecuteAsync(id, CancellationToken.None);

        // Assert
        (result is GetChartResult.Success).Should().BeTrue();
        if (result is GetChartResult.Success(var chart))
        {
            chart.Should().Be(expectedChart);
        }
        storageMock.Verify(s => s.GetChartAsync(id, CancellationToken.None), Times.Once);
    }

    [Test]
    public async Task ExecuteAsync_WhenChartDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var storageMock = StrictMock.For<IChartStorageService>();
        var sut = new GetChartUseCase(storageMock.Object);
        var id = Guid.NewGuid();
        storageMock.Setup(s => s.GetChartAsync(id, CancellationToken.None)).ReturnsAsync((Chart?)null);

        // Act
        var result = await sut.ExecuteAsync(id, CancellationToken.None);

        // Assert
        (result is GetChartResult.NotFound).Should().BeTrue();
        storageMock.Verify(s => s.GetChartAsync(id, CancellationToken.None), Times.Once);
    }
}
