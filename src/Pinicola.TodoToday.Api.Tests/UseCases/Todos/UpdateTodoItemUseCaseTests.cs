using System.Collections.Immutable;
using Pinicola.TodoToday.Api.Models;
using Pinicola.TodoToday.Api.Services;
using Pinicola.TodoToday.Api.UseCases.Todos;

namespace Pinicola.TodoToday.Api.Tests.UseCases.Todos;

[TestFixture]
public class UpdateTodoItemUseCaseTests
{
    private Mock<IChartStorageService> _storageMock = null!;
    private UpdateTodoItemUseCase _useCase = null!;
    private static readonly CancellationToken Ct = CancellationToken.None;

    [SetUp]
    public void SetUp()
    {
        _storageMock = new Mock<IChartStorageService>();
        _useCase = new UpdateTodoItemUseCase(_storageMock.Object);
    }

    [Test]
    public async Task ExecuteAsync_WhenChartDoesNotExist_ReturnsNull()
    {
        // Arrange
        var chartId = Guid.NewGuid();
        _storageMock.Setup(s => s.GetChartAsync(chartId, Ct)).ReturnsAsync((Chart?)null);

        // Act
        var result = await _useCase.ExecuteAsync(chartId, Guid.NewGuid(), new UpdateTodoItemRequest(), Ct);

        // Assert
        result.Should().BeNull();
    }

    [Test]
    public async Task ExecuteAsync_WhenItemDoesNotExist_ReturnsNull()
    {
        // Arrange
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
        _storageMock.Setup(s => s.GetChartAsync(chartId, Ct)).ReturnsAsync(chart);

        // Act
        var result = await _useCase.ExecuteAsync(chartId, Guid.NewGuid(), new UpdateTodoItemRequest(), Ct);

        // Assert
        result.Should().BeNull();
    }

    [Test]
    public async Task ExecuteAsync_WhenValid_UpdatesItemPropertiesAndSaves()
    {
        // Arrange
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
        _storageMock.Setup(s => s.GetChartAsync(chartId, Ct)).ReturnsAsync(chart);
        var request = new UpdateTodoItemRequest { Title = "New Title", Status = TodoItemStatus.Done };

        // Act
        var result = await _useCase.ExecuteAsync(chartId, itemId, request, Ct);

        // Assert
        result.Should().NotBeNull();
        result!.Title.Should().Be("New Title");
        result.Status.Should().Be(TodoItemStatus.Done);

        _storageMock.Verify(s => s.SaveChartAsync(
            It.Is<Chart>(c => c.Quadrants.UrgentImportant[0].Title == "New Title" && c.Quadrants.UrgentImportant[0].Status == TodoItemStatus.Done),
            Ct), Times.Once);
    }
}
