using System.Collections.Immutable;
using Pinicola.TodoToday.Domain.Models;
using Pinicola.TodoToday.Domain.Models.Monads;
using Pinicola.TodoToday.Domain.Services;
using Pinicola.TodoToday.Domain.UseCases.Todos;

namespace Pinicola.TodoToday.Api.Tests.UseCases.Todos;

[TestFixture]
public class ReorderTodoItemsUseCaseTests
{
    [Test]
    public async Task ExecuteAsync_WhenChartDoesNotExist_ReturnsChartNotFound()
    {
        // Arrange
        var storageMock = StrictMock.For<IChartStorageService>();
        var sut = new ReorderTodoItemsUseCase(storageMock.Object);
        var chartId = Guid.NewGuid();
        storageMock.Setup(s => s.GetChartAsync(chartId, CancellationToken.None)).ReturnsAsync((Chart?)null);
        var request = new ReorderTodoItemsRequest
        {
            UrgentImportant = ImmutableList<Guid>.Empty,
            ImportantNotUrgent = ImmutableList<Guid>.Empty,
            UrgentNotImportant = ImmutableList<Guid>.Empty,
            NotUrgentNotImportant = ImmutableList<Guid>.Empty,
            Inbox = ImmutableList<Guid>.Empty,
        };

        // Act
        var result = await sut.ExecuteAsync(chartId, request, CancellationToken.None);

        // Assert
        (result is ReorderTodoItemsResult.ChartNotFound).Should().BeTrue();
    }

    [Test]
    public async Task ExecuteAsync_WhenValid_ReordersItemsAcrossQuadrantsAndSaves()
    {
        // Arrange
        var storageMock = StrictMock.For<IChartStorageService>();
        var sut = new ReorderTodoItemsUseCase(storageMock.Object);
        var chartId = Guid.NewGuid();
        var item1Id = Guid.NewGuid();
        var item2Id = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        var item1 = new TodoItem
        {
            Id = item1Id,
            Title = "Item 1",
            Description = string.Empty,
            DueDate = None.Value,
            Status = TodoItemStatus.Active,
            SortOrder = 0,
            CreatedAt = now,
            UpdatedAt = now,
            IsStarted = false,
        };
        var item2 = new TodoItem
        {
            Id = item2Id,
            Title = "Item 2",
            Description = string.Empty,
            DueDate = None.Value,
            Status = TodoItemStatus.Active,
            SortOrder = 1,
            CreatedAt = now,
            UpdatedAt = now,
            IsStarted = false,
        };
        var chart = new Chart
        {
            Id = chartId,
            Name = "Test",
            CreatedAt = now,
            UpdatedAt = now,
            IsReadOnly = false,
            Quadrants = new Quadrants
            {
                UrgentImportant = ImmutableList.Create(item1, item2),
                ImportantNotUrgent = ImmutableList<TodoItem>.Empty,
                UrgentNotImportant = ImmutableList<TodoItem>.Empty,
                NotUrgentNotImportant = ImmutableList<TodoItem>.Empty,
                Inbox = ImmutableList<TodoItem>.Empty,
            },
        };
        storageMock.Setup(s => s.GetChartAsync(chartId, CancellationToken.None)).ReturnsAsync(chart);
        storageMock.Setup(s => s.SaveChartAsync(It.IsAny<Chart>(), CancellationToken.None)).ReturnsAsync((Chart c, CancellationToken _) => c);

        var request = new ReorderTodoItemsRequest
        {
            UrgentImportant = ImmutableList.Create(item2Id),
            ImportantNotUrgent = ImmutableList.Create(item1Id),
            UrgentNotImportant = ImmutableList<Guid>.Empty,
            NotUrgentNotImportant = ImmutableList<Guid>.Empty,
            Inbox = ImmutableList<Guid>.Empty,
        };

        // Act
        var result = await sut.ExecuteAsync(chartId, request, CancellationToken.None);

        // Assert
        (result is ReorderTodoItemsResult.Success).Should().BeTrue();
        if (result is ReorderTodoItemsResult.Success(var updatedChart))
        {
            updatedChart.Quadrants.UrgentImportant.Should().ContainSingle();
            updatedChart.Quadrants.UrgentImportant[0].Title.Should().Be("Item 2");
            updatedChart.Quadrants.ImportantNotUrgent.Should().ContainSingle();
            updatedChart.Quadrants.ImportantNotUrgent[0].Title.Should().Be("Item 1");
        }

        storageMock.Verify(s => s.SaveChartAsync(
            It.Is<Chart>(c => c.Quadrants.UrgentImportant.Count == 1 && c.Quadrants.ImportantNotUrgent.Count == 1),
            CancellationToken.None), Times.Once);
    }
}
