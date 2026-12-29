using System.Collections.Immutable;
using Pinicola.TodoToday.Domain.Models;
using Pinicola.TodoToday.Domain.Models.Monads;
using Pinicola.TodoToday.Domain.Services;
using Pinicola.TodoToday.Domain.UseCases.Todos;

namespace Pinicola.TodoToday.Api.Tests.UseCases.Todos;

[TestFixture]
public class MoveTodoItemUseCaseTests
{
    [Test]
    public async Task ExecuteAsync_WhenChartDoesNotExist_ReturnsChartNotFound()
    {
        // Arrange
        var storageMock = StrictMock.For<IChartStorageService>();
        var sut = new MoveTodoItemUseCase(storageMock.Object);
        var chartId = Guid.NewGuid();
        storageMock.Setup(s => s.GetChartAsync(chartId, CancellationToken.None)).ReturnsAsync((Chart?)null);
        var request = new MoveTodoItemRequest { TargetQuadrant = QuadrantType.ImportantNotUrgent, TargetIndex = 0 };

        // Act
        var result = await sut.ExecuteAsync(chartId, Guid.NewGuid(), request, CancellationToken.None);

        // Assert
        (result is MoveTodoItemResult.ChartNotFound).Should().BeTrue();
    }

    [Test]
    public async Task ExecuteAsync_WhenTargetQuadrantIsInvalid_ReturnsInvalidQuadrant()
    {
        // Arrange
        var storageMock = StrictMock.For<IChartStorageService>();
        var sut = new MoveTodoItemUseCase(storageMock.Object);
        var chartId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        var chart = new Chart
        {
            Id = chartId,
            Name = "Test",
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
        storageMock.Setup(s => s.GetChartAsync(chartId, CancellationToken.None)).ReturnsAsync(chart);
        var request = new MoveTodoItemRequest { TargetQuadrant = (QuadrantType)999, TargetIndex = 0 };

        // Act
        var result = await sut.ExecuteAsync(chartId, Guid.NewGuid(), request, CancellationToken.None);

        // Assert
        (result is MoveTodoItemResult.InvalidQuadrant).Should().BeTrue();
    }

    [Test]
    public async Task ExecuteAsync_WhenItemDoesNotExist_ReturnsItemNotFound()
    {
        // Arrange
        var storageMock = StrictMock.For<IChartStorageService>();
        var sut = new MoveTodoItemUseCase(storageMock.Object);
        var chartId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        var chart = new Chart
        {
            Id = chartId,
            Name = "Test",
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
        storageMock.Setup(s => s.GetChartAsync(chartId, CancellationToken.None)).ReturnsAsync(chart);
        var request = new MoveTodoItemRequest { TargetQuadrant = QuadrantType.ImportantNotUrgent, TargetIndex = 0 };

        // Act
        var result = await sut.ExecuteAsync(chartId, Guid.NewGuid(), request, CancellationToken.None);

        // Assert
        (result is MoveTodoItemResult.ItemNotFound).Should().BeTrue();
    }

    [Test]
    public async Task ExecuteAsync_WhenValid_MovesItemToTargetQuadrantAndSaves()
    {
        // Arrange
        var storageMock = StrictMock.For<IChartStorageService>();
        var sut = new MoveTodoItemUseCase(storageMock.Object);
        var chartId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        var item = new TodoItem
        {
            Id = itemId,
            Title = "Task to move",
            Description = string.Empty,
            DueDate = None.Value,
            Status = TodoItemStatus.Active,
            SortOrder = 0,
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
                UrgentImportant = ImmutableList.Create(item),
                ImportantNotUrgent = ImmutableList<TodoItem>.Empty,
                UrgentNotImportant = ImmutableList<TodoItem>.Empty,
                NotUrgentNotImportant = ImmutableList<TodoItem>.Empty,
                Inbox = ImmutableList<TodoItem>.Empty,
            },
        };
        storageMock.Setup(s => s.GetChartAsync(chartId, CancellationToken.None)).ReturnsAsync(chart);
        storageMock.Setup(s => s.SaveChartAsync(It.IsAny<Chart>(), CancellationToken.None)).ReturnsAsync((Chart c, CancellationToken _) => c);
        var request = new MoveTodoItemRequest { TargetQuadrant = QuadrantType.ImportantNotUrgent, TargetIndex = 0 };

        // Act
        var result = await sut.ExecuteAsync(chartId, itemId, request, CancellationToken.None);

        // Assert
        (result is MoveTodoItemResult.Success).Should().BeTrue();
        if (result is MoveTodoItemResult.Success(var updatedChart))
        {
            updatedChart.Quadrants.UrgentImportant.Should().BeEmpty();
            updatedChart.Quadrants.ImportantNotUrgent.Should().ContainSingle();
            updatedChart.Quadrants.ImportantNotUrgent[0].Title.Should().Be("Task to move");
        }

        storageMock.Verify(s => s.SaveChartAsync(
            It.Is<Chart>(c => c.Quadrants.UrgentImportant.IsEmpty && c.Quadrants.ImportantNotUrgent.Count == 1),
            CancellationToken.None), Times.Once);
    }
}
