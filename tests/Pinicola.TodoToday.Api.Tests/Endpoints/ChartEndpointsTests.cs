using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Pinicola.TodoToday.Api.Models;
using Pinicola.TodoToday.Domain.Services;
using Pinicola.TodoToday.Domain.UseCases.Charts;
using Pinicola.TodoToday.Infrastructure.Services;
using Pinicola.TodoToday.Infrastructure.Upgraders;

namespace Pinicola.TodoToday.Api.Tests.Endpoints;

[TestFixture]
public class ChartEndpointsTests
{
    private WebApplicationFactory<Program> _factory = null!;
    private HttpClient _client = null!;
    private string _testDir = null!;

    [SetUp]
    public void SetUp()
    {
        _testDir = Path.Combine(Path.GetTempPath(), "TodoTodayApiTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_testDir);

        _factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
                {
                    builder.ConfigureServices(services =>
                        {
                            // Replace the storage service with one using a temp directory
                            var descriptor = services.SingleOrDefault(d =>
                                d.ServiceType == typeof(IChartStorageService)
                            );
                            if (descriptor != null)
                            {
                                services.Remove(descriptor);
                            }

                            services.AddSingleton<IChartStorageService>(sp =>
                                new ChartStorageService(_testDir, sp.GetRequiredService<IChartDocumentMigrationPipeline>())
                            );
                        }
                    );
                }
            );

        _client = _factory.CreateClient();
    }

    [TearDown]
    public void TearDown()
    {
        _client.Dispose();
        _factory.Dispose();
        if (Directory.Exists(_testDir))
        {
            Directory.Delete(_testDir, recursive: true);
        }
    }

    [Test]
    public async Task ListCharts_Empty_ReturnsEmptyArray()
    {
        // Arrange & Act
        var response = await _client.GetAsync("/api/charts");
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<ListChartsResult>();

        // Assert
        result.Should().NotBeNull();
        result.Charts.Should().BeEmpty();
    }

    [Test]
    public async Task CreateChart_ReturnsCreatedChart()
    {
        // Arrange
        var requestPayload = new { Name = "Test Chart" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/charts", requestPayload);
        var chart = await response.Content.ReadFromJsonAsync<Chart>();

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        chart.Should().NotBeNull();
        chart!.Name.Should().Be("Test Chart");
        chart.Id.Should().NotBe(Guid.Empty);
    }

    [Test]
    public async Task GetChart_AfterCreate_ReturnsChart()
    {
        // Arrange
        var createResponse = await _client.PostAsJsonAsync("/api/charts", new { Name = "My Chart" });
        var created = await createResponse.Content.ReadFromJsonAsync<Chart>();

        // Act
        var getResponse = await _client.GetAsync($"/api/charts/{created!.Id}");
        getResponse.EnsureSuccessStatusCode();
        var chart = await getResponse.Content.ReadFromJsonAsync<Chart>();

        // Assert
        chart.Should().NotBeNull();
        chart!.Name.Should().Be("My Chart");
    }

    [Test]
    public async Task GetChart_NonExistent_ReturnsNotFound()
    {
        // Arrange & Act
        var response = await _client.GetAsync($"/api/charts/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Test]
    public async Task UpdateChart_ChangesName()
    {
        // Arrange
        var createResponse = await _client.PostAsJsonAsync("/api/charts", new { Name = "Original" });
        var created = await createResponse.Content.ReadFromJsonAsync<Chart>();

        // Act
        var updateResponse = await _client.PutAsJsonAsync(
            $"/api/charts/{created!.Id}",
            new { Name = "Updated" }
        );
        updateResponse.EnsureSuccessStatusCode();
        var updated = await updateResponse.Content.ReadFromJsonAsync<Chart>();

        // Assert
        updated.Should().NotBeNull();
        updated!.Name.Should().Be("Updated");
    }

    [Test]
    public async Task DeleteChart_ReturnsNoContent()
    {
        // Arrange
        var createResponse = await _client.PostAsJsonAsync("/api/charts", new { Name = "To Delete" });
        var created = await createResponse.Content.ReadFromJsonAsync<Chart>();

        // Act
        var deleteResponse = await _client.DeleteAsync($"/api/charts/{created!.Id}");
        var getResponse = await _client.GetAsync($"/api/charts/{created.Id}");

        // Assert
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);
        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Test]
    public async Task DeleteChart_NonExistent_ReturnsNotFound()
    {
        // Arrange & Act
        var response = await _client.DeleteAsync($"/api/charts/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Test]
    public async Task ListCharts_AfterCreatingMultiple_ReturnsAll()
    {
        // Arrange
        await _client.PostAsJsonAsync("/api/charts", new { Name = "Chart 1" });
        await _client.PostAsJsonAsync("/api/charts", new { Name = "Chart 2" });

        // Act
        var response = await _client.GetAsync("/api/charts");
        var result = await response.Content.ReadFromJsonAsync<ListChartsResult>();

        // Assert
        result.Should().NotBeNull();
        result.Charts.Should().HaveCount(2);
    }

    [Test]
    public async Task CreateChart_WhitespaceName_ReturnsValidationProblem()
    {
        // Arrange
        var requestPayload = new { Name = "   " };

        // Act
        var response = await _client.PostAsJsonAsync("/api/charts", requestPayload);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        problem.Should().NotBeNull();
        problem!.Errors.Should().ContainKey("Name");
    }

    [Test]
    public async Task UpdateChart_WhitespaceName_ReturnsValidationProblem()
    {
        // Arrange
        var createResponse = await _client.PostAsJsonAsync("/api/charts", new { Name = "Original" });
        var created = await createResponse.Content.ReadFromJsonAsync<Chart>();

        // Act
        var updateResponse = await _client.PutAsJsonAsync(
            $"/api/charts/{created!.Id}",
            new { Name = "" }
        );
        var problem = await updateResponse.Content.ReadFromJsonAsync<ValidationProblemDetails>();

        // Assert
        updateResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        problem.Should().NotBeNull();
        problem!.Errors.Should().ContainKey("Name");
    }

    [Test]
    public async Task Root_RedirectsToSwagger()
    {
        // Arrange
        using var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        // Act
        var response = await client.GetAsync("/");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Redirect);
        response.Headers.Location.Should().Be(new Uri("/swagger", UriKind.Relative));
    }
}
