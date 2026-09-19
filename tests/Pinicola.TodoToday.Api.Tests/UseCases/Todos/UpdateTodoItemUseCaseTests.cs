using System.Collections.Immutable;
using Pinicola.TodoToday.Api.Models;
using Pinicola.TodoToday.Api.Services;
using Pinicola.TodoToday.Api.UseCases.Todos;

namespace Pinicola.TodoToday.Api.Tests.UseCases.Todos;

[TestFixture]
public class UpdateTodoItemUseCaseTests
{
    [Test]
    public async Task ExecuteAsync_WhenChartDoesNotExist_ReturnsChartNotFound()
    {
        // Arrange
        var storageMock = StrictMock.For<IChartStorageService>();
        var sut = new UpdateTodoItemUseCase(storageMock.Object);
        var chartId = Guid.NewGuid();
        storageMock.Setup(s => s.GetChartAsync(chartId, CancellationToken.None)).ReturnsAsync((Chart?)null);

        // Act
        var result = await sut.ExecuteAsync(chartId, Guid.NewGuid(), new UpdateTodoItemRequest(), CancellationToken.None);

        // Assert
        (result is UpdateTodoItemResult.ChartNotFound).Should().BeTrue();
    }

    [Test]
    public async Task ExecuteAsync_WhenItemDoesNotExist_ReturnsItemNotFound()
    {
        // Arrange
        var storageMock = StrictMock.For<IChartStorageService>();
        var sut = new UpdateTodoItemUseCase(storageMock.Object);
        var chartId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        var chart = new Chart
        {
            Id = chartId,
            Name = "Test",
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
        storageMock.Setup(s => s.GetChartAsync(chartId, CancellationToken.None)).ReturnsAsync(chart);

        // Act
        var result = await sut.ExecuteAsync(chartId, Guid.NewGuid(), new UpdateTodoItemRequest(), CancellationToken.None);

        // Assert
        (result is UpdateTodoItemResult.ItemNotFound).Should().BeTrue();
    }

    [Test]
    public async Task ExecuteAsync_WhenValid_UpdatesItemPropertiesAndSaves()
    {
        // Arrange
        var storageMock = StrictMock.For<IChartStorageService>();
        var sut = new UpdateTodoItemUseCase(storageMock.Object);
        var chartId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        var item = new TodoItem
        {
            Id = itemId,
            Title = "Old Title",
            Status = TodoItemStatus.Active,
            SortOrder = 0,
            CreatedAt = now,
            UpdatedAt = now,
        };
        var chart = new Chart
        {
            Id = chartId,
            Name = "Test",
            CreatedAt = now,
            UpdatedAt = now,
            Quadrants = new Quadrants
            {
                UrgentImportant = ImmutableList.Create(item),
                ImportantNotUrgent = ImmutableList<TodoItem>.Empty,
                UrgentNotImportant = ImmutableList<TodoItem>.Empty,
                NotUrgentNotImportant = ImmutableList<TodoItem>.Empty,
            },
        };
        storageMock.Setup(s => s.GetChartAsync(chartId, CancellationToken.None)).ReturnsAsync(chart);
        storageMock.Setup(s => s.SaveChartAsync(It.IsAny<Chart>(), CancellationToken.None)).ReturnsAsync((Chart c, CancellationToken _) => c);
        var request = new UpdateTodoItemRequest { Title = "New Title", Status = TodoItemStatus.Done };

        // Act
        var result = await sut.ExecuteAsync(chartId, itemId, request, CancellationToken.None);

        // Assert
        (result is UpdateTodoItemResult.Success).Should().BeTrue();
        if (result is UpdateTodoItemResult.Success(var updated))
        {
            updated.Title.Should().Be("New Title");
            updated.Status.Should().Be(TodoItemStatus.Done);
        }

        storageMock.Verify(s => s.SaveChartAsync(
            It.Is<Chart>(c => c.Quadrants.UrgentImportant[0].Title == "New Title" && c.Quadrants.UrgentImportant[0].Status == TodoItemStatus.Done),
            CancellationToken.None), Times.Once);
    }
}
