using System.Collections.Immutable;
using Pinicola.TodoToday.Api.Models;
using Pinicola.TodoToday.Api.Services;
using Pinicola.TodoToday.Api.UseCases.Charts;

namespace Pinicola.TodoToday.Api.Tests.UseCases.Charts;

[TestFixture]
public class UpdateChartUseCaseTests
{
    private Mock<IChartStorageService> _storageMock = null!;
    private UpdateChartUseCase _useCase = null!;
    private static readonly CancellationToken Ct = CancellationToken.None;

    [SetUp]
    public void SetUp()
    {
        _storageMock = new Mock<IChartStorageService>();
        _useCase = new UpdateChartUseCase(_storageMock.Object);
    }

    [Test]
    public async Task ExecuteAsync_WhenChartExists_UpdatesNameAndSaves()
    {
        // Arrange
        var id = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        var existingChart = new Chart
        {
            Id = id,
            Name = "Old Name",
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
        _storageMock.Setup(s => s.GetChartAsync(id, Ct)).ReturnsAsync(existingChart);
        var request = new UpdateChartRequest { Name = "Updated Name" };

        // Act
        var result = await _useCase.ExecuteAsync(id, request, Ct);

        // Assert
        result.Should().NotBeNull();
        result!.Name.Should().Be("Updated Name");
        _storageMock.Verify(s => s.SaveChartAsync(It.Is<Chart>(c => c.Id == id && c.Name == "Updated Name"), Ct), Times.Once);
    }

    [Test]
    public async Task ExecuteAsync_WhenChartDoesNotExist_ReturnsNull()
    {
        // Arrange
        var id = Guid.NewGuid();
        _storageMock.Setup(s => s.GetChartAsync(id, Ct)).ReturnsAsync((Chart?)null);
        var request = new UpdateChartRequest { Name = "Updated Name" };

        // Act
        var result = await _useCase.ExecuteAsync(id, request, Ct);

        // Assert
        result.Should().BeNull();
        _storageMock.Verify(s => s.SaveChartAsync(It.IsAny<Chart>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
