using System.Collections.Immutable;
using Pinicola.TodoToday.Domain.Models;
using Pinicola.TodoToday.Domain.Services;
using Pinicola.TodoToday.Domain.UseCases.Charts;

namespace Pinicola.TodoToday.Api.Tests.UseCases.Charts;

[TestFixture]
public class UpdateChartUseCaseTests
{
    [Test]
    public async Task ExecuteAsync_WhenChartExists_UpdatesNameAndSaves()
    {
        // Arrange
        var storageMock = StrictMock.For<IChartStorageService>();
        var sut = new UpdateChartUseCase(storageMock.Object);
        var id = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        var existingChart = new Chart
        {
            Id = id,
            Name = "Old Name",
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
        storageMock.Setup(s => s.GetChartAsync(id, CancellationToken.None)).ReturnsAsync(existingChart);
        storageMock.Setup(s => s.SaveChartAsync(It.IsAny<Chart>(), CancellationToken.None)).ReturnsAsync((Chart c, CancellationToken _) => c);
        var request = new UpdateChartRequest { Name = "Updated Name" };

        // Act
        var result = await sut.ExecuteAsync(id, request, CancellationToken.None);

        // Assert
        (result is UpdateChartResult.Success).Should().BeTrue();
        if (result is UpdateChartResult.Success(var updated))
        {
            updated.Name.Should().Be("Updated Name");
        }
        storageMock.Verify(s => s.SaveChartAsync(It.Is<Chart>(c => c.Id == id && c.Name == "Updated Name"), CancellationToken.None), Times.Once);
    }

    [Test]
    public async Task ExecuteAsync_WhenChartDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var storageMock = StrictMock.For<IChartStorageService>();
        var sut = new UpdateChartUseCase(storageMock.Object);
        var id = Guid.NewGuid();
        storageMock.Setup(s => s.GetChartAsync(id, CancellationToken.None)).ReturnsAsync((Chart?)null);
        var request = new UpdateChartRequest { Name = "Updated Name" };

        // Act
        var result = await sut.ExecuteAsync(id, request, CancellationToken.None);

        // Assert
        (result is UpdateChartResult.NotFound).Should().BeTrue();
        storageMock.Verify(s => s.SaveChartAsync(It.IsAny<Chart>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
