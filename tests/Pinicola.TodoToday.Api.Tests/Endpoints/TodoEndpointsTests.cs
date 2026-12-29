using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Pinicola.TodoToday.Api.Models;
using Pinicola.TodoToday.Domain.Services;
using Pinicola.TodoToday.Infrastructure.Services;
using Pinicola.TodoToday.Infrastructure.Upgraders;

namespace Pinicola.TodoToday.Api.Tests.Endpoints;

[TestFixture]
public class TodoEndpointsTests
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
                    var descriptor = services.SingleOrDefault(d =>
                        d.ServiceType == typeof(IChartStorageService));
                    if (descriptor != null)
                    {
                        services.Remove(descriptor);
                    }

                    services.AddSingleton<IChartStorageService>(sp =>
                        new ChartStorageService(_testDir, sp.GetRequiredService<IChartDocumentMigrationPipeline>()));
                });
            });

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

    private async Task<Chart> CreateTestChartAsync()
    {
        var response = await _client.PostAsJsonAsync("/api/charts", new { Name = "Test Chart" });
        return (await response.Content.ReadFromJsonAsync<Chart>())!;
    }

    [Test]
    public async Task CreateTodoItem_AddsToCorrectQuadrant()
    {
        // Arrange
        var chart = await CreateTestChartAsync();
        var request = new CreateTodoItemRequest { Title = "My Task", Quadrant = QuadrantType.UrgentImportant };

        // Act
        var response = await _client.PostAsJsonAsync($"/api/charts/{chart.Id}/items", request);
        var item = await response.Content.ReadFromJsonAsync<TodoItem>();
        var getResponse = await _client.GetAsync($"/api/charts/{chart.Id}");
        var loaded = await getResponse.Content.ReadFromJsonAsync<Chart>();

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        item.Should().NotBeNull();
        item!.Title.Should().Be("My Task");
        item.Status.Should().Be(TodoItemStatus.Active);
        loaded.Should().NotBeNull();
        loaded!.Quadrants.UrgentImportant.Should().ContainSingle();
    }

    [Test]
    public async Task CreateTodoItem_InvalidQuadrant_ReturnsBadRequest()
    {
        // Arrange
        var chart = await CreateTestChartAsync();

        // Act
        var response = await _client.PostAsJsonAsync(
            $"/api/charts/{chart.Id}/items",
            new { Title = "Task", Quadrant = "invalid" });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Test]
    public async Task UpdateTodoItem_ChangesTitle()
    {
        // Arrange
        var chart = await CreateTestChartAsync();
        var createResponse = await _client.PostAsJsonAsync(
            $"/api/charts/{chart.Id}/items",
            new CreateTodoItemRequest { Title = "Original", Quadrant = QuadrantType.UrgentImportant });
        var item = await createResponse.Content.ReadFromJsonAsync<TodoItem>();

        // Act
        var updateResponse = await _client.PutAsJsonAsync(
            $"/api/charts/{chart.Id}/items/{item!.Id}",
            new { Title = "Updated" });
        updateResponse.EnsureSuccessStatusCode();
        var updated = await updateResponse.Content.ReadFromJsonAsync<TodoItem>();

        // Assert
        updated.Should().NotBeNull();
        updated!.Title.Should().Be("Updated");
    }

    [Test]
    public async Task UpdateTodoItem_ChangesStatus()
    {
        // Arrange
        var chart = await CreateTestChartAsync();
        var createResponse = await _client.PostAsJsonAsync(
            $"/api/charts/{chart.Id}/items",
            new CreateTodoItemRequest { Title = "Task", Quadrant = QuadrantType.UrgentImportant });
        var item = await createResponse.Content.ReadFromJsonAsync<TodoItem>();

        // Act
        var updateResponse = await _client.PutAsJsonAsync(
            $"/api/charts/{chart.Id}/items/{item!.Id}",
            new { Status = "done" });
        updateResponse.EnsureSuccessStatusCode();
        var updated = await updateResponse.Content.ReadFromJsonAsync<TodoItem>();

        // Assert
        updated.Should().NotBeNull();
        updated!.Status.Should().Be(TodoItemStatus.Done);
    }

    [Test]
    public async Task UpdateTodoItem_ChangesDescriptionAndDueDate_AndCanClearDueDate()
    {
        // Arrange
        var chart = await CreateTestChartAsync();
        var createResponse = await _client.PostAsJsonAsync(
            $"/api/charts/{chart.Id}/items",
            new CreateTodoItemRequest { Title = "Task", Quadrant = QuadrantType.UrgentImportant });
        var item = await createResponse.Content.ReadFromJsonAsync<TodoItem>();

        // Act - Set description, due date, and recurrence
        var updateResponse = await _client.PutAsJsonAsync(
            $"/api/charts/{chart.Id}/items/{item!.Id}",
            new
            {
                Description = "Detailed description",
                DueDate = new
                {
                    Date = "2026-12-31",
                    Recurrence = new { Pattern = "weekly", Interval = 2, Offset = (int?)null },
                },
            });
        updateResponse.EnsureSuccessStatusCode();
        var updated = await updateResponse.Content.ReadFromJsonAsync<TodoItem>();

        // Assert
        updated.Should().NotBeNull();
        updated!.Description.Should().Be("Detailed description");
        updated.DueDate.Should().NotBeNull();
        updated.DueDate!.Date.Should().Be(new DateOnly(2026, 12, 31));
        updated.DueDate.Recurrence.Should().NotBeNull();
        updated.DueDate.Recurrence!.Pattern.Should().Be(RecurrencePattern.Weekly);
        updated.DueDate.Recurrence.Interval.Should().Be(2);

        // Act - Clear due date (also clears recurrence)
        var clearResponse = await _client.PutAsJsonAsync(
            $"/api/charts/{chart.Id}/items/{item.Id}",
            new { ClearDueDate = true });
        clearResponse.EnsureSuccessStatusCode();
        var cleared = await clearResponse.Content.ReadFromJsonAsync<TodoItem>();

        // Assert
        cleared.Should().NotBeNull();
        cleared!.Description.Should().Be("Detailed description");
        cleared.DueDate.Should().BeNull();
    }

    [Test]
    public async Task DeleteTodoItem_RemovesItem()
    {
        // Arrange
        var chart = await CreateTestChartAsync();
        var createResponse = await _client.PostAsJsonAsync(
            $"/api/charts/{chart.Id}/items",
            new CreateTodoItemRequest { Title = "To Delete", Quadrant = QuadrantType.UrgentImportant });
        var item = await createResponse.Content.ReadFromJsonAsync<TodoItem>();

        // Act
        var deleteResponse = await _client.DeleteAsync($"/api/charts/{chart.Id}/items/{item!.Id}");
        var getResponse = await _client.GetAsync($"/api/charts/{chart.Id}");
        var loaded = await getResponse.Content.ReadFromJsonAsync<Chart>();

        // Assert
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);
        loaded.Should().NotBeNull();
        loaded!.Quadrants.UrgentImportant.Should().BeEmpty();
    }

    [Test]
    public async Task ReorderItems_MovesItemBetweenQuadrants()
    {
        // Arrange
        var chart = await CreateTestChartAsync();
        var r1 = await _client.PostAsJsonAsync(
            $"/api/charts/{chart.Id}/items",
            new CreateTodoItemRequest { Title = "Task 1", Quadrant = QuadrantType.UrgentImportant });
        var item1 = await r1.Content.ReadFromJsonAsync<TodoItem>();

        var r2 = await _client.PostAsJsonAsync(
            $"/api/charts/{chart.Id}/items",
            new CreateTodoItemRequest { Title = "Task 2", Quadrant = QuadrantType.UrgentImportant });
        var item2 = await r2.Content.ReadFromJsonAsync<TodoItem>();

        var reorderPayload = new
        {
            UrgentImportant = new[] { item2!.Id },
            ImportantNotUrgent = new[] { item1!.Id },
            UrgentNotImportant = Array.Empty<Guid>(),
            NotUrgentNotImportant = Array.Empty<Guid>(),
            Inbox = Array.Empty<Guid>(),
        };

        // Act
        var reorderResponse = await _client.PutAsJsonAsync($"/api/charts/{chart.Id}/reorder", reorderPayload);
        reorderResponse.EnsureSuccessStatusCode();
        var result = await reorderResponse.Content.ReadFromJsonAsync<Chart>();

        // Assert
        result.Should().NotBeNull();
        result!.Quadrants.UrgentImportant.Should().ContainSingle();
        result.Quadrants.UrgentImportant[0].Title.Should().Be("Task 2");
        result.Quadrants.ImportantNotUrgent.Should().ContainSingle();
        result.Quadrants.ImportantNotUrgent[0].Title.Should().Be("Task 1");
    }

    [Test]
    public async Task CreateTodoItem_WhitespaceTitleAndInvalidRecurrence_ReturnsValidationProblem()
    {
        // Arrange
        var chart = await CreateTestChartAsync();
        var request = new
        {
            Title = "   ",
            Quadrant = "urgentImportant",
            DueDate = new
            {
                Date = "2026-12-31",
                Recurrence = new { Pattern = "weekly", Interval = 0, Offset = (int?)null },
            },
        };

        // Act
        var response = await _client.PostAsJsonAsync($"/api/charts/{chart.Id}/items", request);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        problem.Should().NotBeNull();
        problem!.Errors.Should().ContainKey("Title");
        problem.Errors.Should().ContainKey("DueDate.Recurrence.Interval");
    }

    [Test]
    public async Task MoveTodoItem_NegativeTargetIndex_ReturnsValidationProblem()
    {
        // Arrange
        var chart = await CreateTestChartAsync();
        var createResponse = await _client.PostAsJsonAsync(
            $"/api/charts/{chart.Id}/items",
            new CreateTodoItemRequest { Title = "Task", Quadrant = QuadrantType.UrgentImportant });
        var item = await createResponse.Content.ReadFromJsonAsync<TodoItem>();

        // Act
        var response = await _client.PutAsJsonAsync(
            $"/api/charts/{chart.Id}/items/{item!.Id}/move",
            new { TargetQuadrant = "inbox", TargetIndex = -1 });
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        problem.Should().NotBeNull();
        problem!.Errors.Should().ContainKey("TargetIndex");
    }

    [Test]
    public async Task ReorderItems_EmptyGuidInQuadrant_ReturnsValidationProblem()
    {
        // Arrange
        var chart = await CreateTestChartAsync();
        var reorderPayload = new
        {
            UrgentImportant = new[] { Guid.Empty },
            ImportantNotUrgent = Array.Empty<Guid>(),
            UrgentNotImportant = Array.Empty<Guid>(),
            NotUrgentNotImportant = Array.Empty<Guid>(),
            Inbox = Array.Empty<Guid>(),
        };

        // Act
        var response = await _client.PutAsJsonAsync($"/api/charts/{chart.Id}/reorder", reorderPayload);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        problem.Should().NotBeNull();
        problem!.Errors.Should().ContainKey("UrgentImportant[0]");
    }
}
