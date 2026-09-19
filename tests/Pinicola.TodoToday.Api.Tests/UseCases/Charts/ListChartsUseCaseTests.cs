using System.Collections.Immutable;
using Pinicola.TodoToday.Api.Models;
using Pinicola.TodoToday.Api.Services;
using Pinicola.TodoToday.Api.UseCases.Charts;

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
        var expectedSummaries = ImmutableList.Create(
            new ChartSummary
            {
                Id = Guid.NewGuid(),
                Name = "Chart 1",
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow,
                ItemCount = 5,
            }
        );
        storageMock.Setup(s => s.ListChartsAsync(CancellationToken.None)).ReturnsAsync(expectedSummaries);

        // Act
        var result = await sut.ExecuteAsync(CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo(expectedSummaries);
        storageMock.Verify(s => s.ListChartsAsync(CancellationToken.None), Times.Once);
    }
}
