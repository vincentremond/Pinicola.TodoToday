using Pinicola.TodoToday.Api.Services;
using Pinicola.TodoToday.Api.UseCases.Charts;

namespace Pinicola.TodoToday.Api.Tests.UseCases.Charts;

[TestFixture]
public class DeleteChartUseCaseTests
{
    private Mock<IChartStorageService> _storageMock = null!;
    private DeleteChartUseCase _useCase = null!;
    private static readonly CancellationToken Ct = CancellationToken.None;

    [SetUp]
    public void SetUp()
    {
        _storageMock = new Mock<IChartStorageService>();
        _useCase = new DeleteChartUseCase(_storageMock.Object);
    }

    [Test]
    public async Task ExecuteAsync_DelegatesToStorage()
    {
        // Arrange
        var id = Guid.NewGuid();
        _storageMock.Setup(s => s.DeleteChartAsync(id, Ct)).ReturnsAsync(true);

        // Act
        var result = await _useCase.ExecuteAsync(id, Ct);

        // Assert
        result.Should().BeTrue();
        _storageMock.Verify(s => s.DeleteChartAsync(id, Ct), Times.Once);
    }
}
