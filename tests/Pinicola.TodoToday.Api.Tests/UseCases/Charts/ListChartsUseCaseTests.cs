using System.Collections.Immutable;
using Pinicola.TodoToday.Domain.Models;
using Pinicola.TodoToday.Domain.Services;
using Pinicola.TodoToday.Domain.UseCases.Charts;

namespace Pinicola.TodoToday.Api.Tests.UseCases.Charts;

[TestFixture]
public class ListChartsUseCaseTests
{
    [Test]
    public async Task ExecuteAsync_ReturnsSummariesFromStorage()
    {
        // Arrange
        var storageMock = StrictMock.For<IChartStorageService>();
        var sut = new ListChartsUseCase(storageMock.Object);
        var chart1 = new Chart
        {
            Id = Guid.NewGuid(),
            Name = "Chart 1",
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow,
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
        var expectedCharts = ImmutableList.Create(chart1);
        storageMock.Setup(s => s.ListChartsAsync(CancellationToken.None)).ReturnsAsync(expectedCharts);

        // Act
        var result = await sut.ExecuteAsync(CancellationToken.None);

        // Assert
        result.Charts.Should().HaveCount(1);
        result.Charts[0].Id.Should().Be(chart1.Id);
        result.Charts[0].Name.Should().Be("Chart 1");
        result.Charts[0].ItemCount.Should().Be(0);
        storageMock.Verify(s => s.ListChartsAsync(CancellationToken.None), Times.Once);
    }
}
