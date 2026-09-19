using Pinicola.TodoToday.Api.Services;
using Pinicola.TodoToday.Api.UseCases.Charts;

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
        storageMock.Setup(s => s.DeleteChartAsync(id, CancellationToken.None)).ReturnsAsync(false);

        // Act
        var result = await sut.ExecuteAsync(id, CancellationToken.None);

        // Assert
        (result is DeleteChartResult.NotFound).Should().BeTrue();
        storageMock.Verify(s => s.DeleteChartAsync(id, CancellationToken.None), Times.Once);
    }
}
