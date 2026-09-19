using System.Collections.Immutable;
using Pinicola.TodoToday.Api.Models;
using Pinicola.TodoToday.Api.Services;
using Pinicola.TodoToday.Api.UseCases.Todos;

namespace Pinicola.TodoToday.Api.Tests.UseCases.Todos;

[TestFixture]
public class CreateTodoItemUseCaseTests
{
    private Mock<IChartStorageService> _storageMock = null!;
    private CreateTodoItemUseCase _useCase = null!;
    private static readonly CancellationToken Ct = CancellationToken.None;

    [SetUp]
    public void SetUp()
    {
        _storageMock = new Mock<IChartStorageService>();
        _useCase = new CreateTodoItemUseCase(_storageMock.Object);
    }

    [Test]
    public async Task ExecuteAsync_WhenChartDoesNotExist_ReturnsChartNotFound()
    {
        // Arrange
        var chartId = Guid.NewGuid();
        _storageMock.Setup(s => s.GetChartAsync(chartId, Ct)).ReturnsAsync((Chart?)null);
        var request = new CreateTodoItemRequest { Title = "Task", Quadrant = QuadrantType.UrgentImportant };

        // Act
        var result = await _useCase.ExecuteAsync(chartId, request, Ct);

        // Assert
        (result is CreateTodoItemUseCase.Result.ChartNotFound).Should().BeTrue();
    }

    [Test]
    public async Task ExecuteAsync_WhenQuadrantIsInvalid_ReturnsInvalidQuadrant()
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
        var request = new CreateTodoItemRequest { Title = "Task", Quadrant = (QuadrantType)999 };

        // Act
        var result = await _useCase.ExecuteAsync(chartId, request, Ct);

        // Assert
        (result is CreateTodoItemUseCase.Result.InvalidQuadrant).Should().BeTrue();
    }

    [Test]
    public async Task ExecuteAsync_WhenValid_AddsItemAndSavesChart()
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
        var request = new CreateTodoItemRequest { Title = "Buy Milk", Quadrant = QuadrantType.UrgentImportant };

        // Act
        var result = await _useCase.ExecuteAsync(chartId, request, Ct);

        // Assert
        (result is CreateTodoItemUseCase.Result.Success).Should().BeTrue();
        if (result is CreateTodoItemUseCase.Result.Success(var item))
        {
            item.Title.Should().Be("Buy Milk");
            item.Status.Should().Be(TodoItemStatus.Active);
        }

        _storageMock.Verify(s => s.SaveChartAsync(
            It.Is<Chart>(c => c.Quadrants.UrgentImportant.Count == 1 && c.Quadrants.UrgentImportant[0].Title == "Buy Milk"),
            Ct), Times.Once);
    }
}
