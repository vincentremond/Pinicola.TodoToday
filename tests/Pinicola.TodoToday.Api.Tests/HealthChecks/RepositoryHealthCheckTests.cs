using System.Collections.Immutable;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Pinicola.TodoToday.Api.HealthChecks;
using Pinicola.TodoToday.Domain.Models;
using Pinicola.TodoToday.Domain.Services;

namespace Pinicola.TodoToday.Api.Tests.HealthChecks;

[TestFixture]
public class RepositoryHealthCheckTests
{
    private Mock<IChartStorageService> _storageServiceMock = null!;
    private RepositoryHealthCheck _sut = null!;

    [SetUp]
    public void SetUp()
    {
        _storageServiceMock = StrictMock.For<IChartStorageService>();
        _sut = new RepositoryHealthCheck(_storageServiceMock.Object);
    }

    [Test]
    public async Task CheckHealthAsync_WhenStorageAccessible_ReturnsHealthy()
    {
        // Arrange
        _storageServiceMock
            .Setup(s => s.ListChartsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(ImmutableList<Chart>.Empty);

        var context = new HealthCheckContext();

        // Act
        var result = await _sut.CheckHealthAsync(context, CancellationToken.None);

        // Assert
        result.Status.Should().Be(HealthStatus.Healthy);
        result.Description.Should().Be("Repository is available.");
        _storageServiceMock.Verify(s => s.ListChartsAsync(CancellationToken.None), Times.Once);
    }

    [Test]
    public async Task CheckHealthAsync_WhenStorageThrowsException_ReturnsUnhealthy()
    {
        // Arrange
        var expectedException = new IOException("Disk failure");
        _storageServiceMock
            .Setup(s => s.ListChartsAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(expectedException);

        var context = new HealthCheckContext();

        // Act
        var result = await _sut.CheckHealthAsync(context, CancellationToken.None);

        // Assert
        result.Status.Should().Be(HealthStatus.Unhealthy);
        result.Description.Should().Be("Repository is unavailable.");
        result.Exception.Should().BeSameAs(expectedException);
        _storageServiceMock.Verify(s => s.ListChartsAsync(CancellationToken.None), Times.Once);
    }
}
