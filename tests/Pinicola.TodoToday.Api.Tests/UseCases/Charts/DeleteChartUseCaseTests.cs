using Pinicola.TodoToday.Domain.Services;
using Pinicola.TodoToday.Domain.UseCases.Charts;

namespace Pinicola.TodoToday.Api.Tests.UseCases.Charts;

[TestFixture]
public class DeleteChartUseCaseTests
{
    [Test]
    public async Task ExecuteAsync_WhenChartExists_ReturnsSuccess()
    {
        // Arrange
        var storageMock = StrictMock.For<IChartStorageService>();
        var sut = new DeleteChartUseCase(storageMock.Object);
        var id = Guid.NewGuid();
        var chart = new Pinicola.TodoToday.Domain.Models.Chart
        {
            Id = id,
            Name = "Test",
            CreatedAt = System.DateTimeOffset.UtcNow,
            UpdatedAt = null,
            IsReadOnly = false,
            Quadrants = new Pinicola.TodoToday.Domain.Models.Quadrants
            {
                UrgentImportant = System.Collections.Immutable.ImmutableList<Pinicola.TodoToday.Domain.Models.TodoItem>.Empty,
                ImportantNotUrgent = System.Collections.Immutable.ImmutableList<Pinicola.TodoToday.Domain.Models.TodoItem>.Empty,
                UrgentNotImportant = System.Collections.Immutable.ImmutableList<Pinicola.TodoToday.Domain.Models.TodoItem>.Empty,
                NotUrgentNotImportant = System.Collections.Immutable.ImmutableList<Pinicola.TodoToday.Domain.Models.TodoItem>.Empty,
                Inbox = System.Collections.Immutable.ImmutableList<Pinicola.TodoToday.Domain.Models.TodoItem>.Empty,
            },
        };
        storageMock.Setup(s => s.GetChartAsync(id, CancellationToken.None)).ReturnsAsync(chart);
        storageMock.Setup(s => s.DeleteChartAsync(id, CancellationToken.None)).ReturnsAsync(true);

        // Act
        var result = await sut.ExecuteAsync(id, CancellationToken.None);

        // Assert
        (result is DeleteChartResult.Success).Should().BeTrue();
        storageMock.Verify(s => s.DeleteChartAsync(id, CancellationToken.None), Times.Once);
    }

    [Test]
    public async Task ExecuteAsync_WhenChartDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var storageMock = StrictMock.For<IChartStorageService>();
        var sut = new DeleteChartUseCase(storageMock.Object);
        var id = Guid.NewGuid();
        storageMock.Setup(s => s.GetChartAsync(id, CancellationToken.None)).ReturnsAsync((Pinicola.TodoToday.Domain.Models.Chart?)null);

        // Act
        var result = await sut.ExecuteAsync(id, CancellationToken.None);

        // Assert
        (result is DeleteChartResult.NotFound).Should().BeTrue();
    }
}
