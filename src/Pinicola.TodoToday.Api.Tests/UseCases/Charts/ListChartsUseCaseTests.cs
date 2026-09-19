using Pinicola.TodoToday.Api.Models;
using Pinicola.TodoToday.Api.Services;
using Pinicola.TodoToday.Api.UseCases.Charts;

namespace Pinicola.TodoToday.Api.Tests.UseCases.Charts;

[TestFixture]
public class ListChartsUseCaseTests
{
    private Mock<IChartStorageService> _storageMock = null!;
    private ListChartsUseCase _useCase = null!;
    private static readonly CancellationToken Ct = CancellationToken.None;

    [SetUp]
    public void SetUp()
    {
        _storageMock = new Mock<IChartStorageService>();
        _useCase = new ListChartsUseCase(_storageMock.Object);
    }

    [Test]
    public async Task ExecuteAsync_ReturnsSummariesFromStorage()
    {
        // Arrange
        var expectedSummaries = new List<ChartSummary>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Chart 1",
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow,
                ItemCount = 5,
            },
        };
        _storageMock.Setup(s => s.ListChartsAsync(Ct)).ReturnsAsync(expectedSummaries);

        // Act
        var result = await _useCase.ExecuteAsync(Ct);

        // Assert
        result.Should().BeEquivalentTo(expectedSummaries);
        _storageMock.Verify(s => s.ListChartsAsync(Ct), Times.Once);
    }
}
