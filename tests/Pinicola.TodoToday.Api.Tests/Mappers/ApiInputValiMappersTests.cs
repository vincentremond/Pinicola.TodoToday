using System.Collections.Immutable;
using Pinicola.LinqValiMapper.Model;
using Pinicola.TodoToday.Api.Mappers;
using ApiModels = Pinicola.TodoToday.Api.Models;
using DomainChartUseCases = Pinicola.TodoToday.Domain.UseCases.Charts;
using DomainModels = Pinicola.TodoToday.Domain.Models;
using DomainMonads = Pinicola.TodoToday.Domain.Models.Monads;
using DomainTodoUseCases = Pinicola.TodoToday.Domain.UseCases.Todos;

namespace Pinicola.TodoToday.Api.Tests.Mappers;

[TestFixture]
public class ApiInputValiMappersTests
{
    private RecurrenceRuleValiMapper _recurrenceRuleMapper = null!;
    private DueDateValiMapper _dueDateMapper = null!;
    private CreateChartRequestValiMapper _createChartMapper = null!;
    private UpdateChartRequestValiMapper _updateChartMapper = null!;
    private CreateTodoItemRequestValiMapper _createTodoMapper = null!;
    private UpdateTodoItemRequestValiMapper _updateTodoMapper = null!;
    private MoveTodoItemRequestValiMapper _moveTodoMapper = null!;
    private ReorderTodoItemsRequestValiMapper _reorderTodoMapper = null!;

    [SetUp]
    public void SetUp()
    {
        var patternMapper = new RecurrencePatternValiMapper();
        var statusMapper = new TodoItemStatusValiMapper();
        var quadrantMapper = new QuadrantTypeValiMapper();

        _recurrenceRuleMapper = new RecurrenceRuleValiMapper(patternMapper);
        _dueDateMapper = new DueDateValiMapper(
            new OptionValiMapper<ApiModels.RecurrenceRule, DomainModels.RecurrenceRule>(_recurrenceRuleMapper)
        );
        _createChartMapper = new CreateChartRequestValiMapper();
        _updateChartMapper = new UpdateChartRequestValiMapper();
        _createTodoMapper = new CreateTodoItemRequestValiMapper(
            new OptionValiMapper<ApiModels.DueDate, DomainModels.DueDate>(_dueDateMapper),
            quadrantMapper
        );
        _updateTodoMapper = new UpdateTodoItemRequestValiMapper(_dueDateMapper, statusMapper);
        _moveTodoMapper = new MoveTodoItemRequestValiMapper(quadrantMapper);
        _reorderTodoMapper = new ReorderTodoItemsRequestValiMapper();
    }

    [Test]
    public async Task CreateChartRequest_ValidInput_MapsToDomain()
    {
        // Arrange
        var request = new ApiModels.CreateChartRequest { Name = "Daily Focus" };

        // Act
        var result = await _createChartMapper.ValiMap(request, CancellationToken.None);

        // Assert
        var mapped = result.Value.Should().BeOfType<Mapped<DomainChartUseCases.CreateChartRequest>>().Subject;
        mapped.Value.Name.Should().Be("Daily Focus");
    }

    [Test]
    public async Task CreateChartRequest_WhitespaceName_ReturnsFailed()
    {
        // Arrange
        var request = new ApiModels.CreateChartRequest { Name = "   " };

        // Act
        var result = await _createChartMapper.ValiMap(request, CancellationToken.None);

        // Assert
        var failed = result.Value.Should().BeOfType<Failed>().Subject;
        failed.Errors.Should().ContainSingle(e => e.PropertyPath == "Name");
    }

    [Test]
    public async Task UpdateChartRequest_WhitespaceName_ReturnsFailed()
    {
        // Arrange
        var request = new ApiModels.UpdateChartRequest { Name = "" };

        // Act
        var result = await _updateChartMapper.ValiMap(request, CancellationToken.None);

        // Assert
        var failed = result.Value.Should().BeOfType<Failed>().Subject;
        failed.Errors.Should().ContainSingle(e => e.PropertyPath == "Name");
    }

    [Test]
    public async Task RecurrenceRule_InvalidFields_AccumulatesAllErrors()
    {
        // Arrange
        var rule = new ApiModels.RecurrenceRule
        {
            Pattern = (ApiModels.RecurrencePattern)999,
            Interval = 0,
            Offset = -2,
        };

        // Act
        var result = await _recurrenceRuleMapper.ValiMap(rule, CancellationToken.None);

        // Assert
        var failed = result.Value.Should().BeOfType<Failed>().Subject;
        failed.Errors.Select(e => e.PropertyPath).Should().BeEquivalentTo(["Pattern", "Interval", "Offset"]);
    }

    [Test]
    public async Task DueDate_ValidWithoutRecurrence_MapsWithNone()
    {
        // Arrange
        var dueDate = new ApiModels.DueDate
        {
            Date = new DateOnly(2026, 12, 31),
            Recurrence = null,
        };

        // Act
        var result = await _dueDateMapper.ValiMap(dueDate, CancellationToken.None);

        // Assert
        var mapped = result.Value.Should().BeOfType<Mapped<DomainModels.DueDate>>().Subject;
        mapped.Value.Date.Should().Be(new DateOnly(2026, 12, 31));
        mapped.Value.Recurrence.Value.Should().BeOfType<DomainMonads.None>();
    }

    [Test]
    public async Task DueDate_DefaultDateAndInvalidRecurrence_PrefixesNestedErrorPaths()
    {
        // Arrange
        var dueDate = new ApiModels.DueDate
        {
            Date = default,
            Recurrence = new ApiModels.RecurrenceRule
            {
                Pattern = ApiModels.RecurrencePattern.Weekly,
                Interval = 0,
                Offset = null,
            },
        };

        // Act
        var result = await _dueDateMapper.ValiMap(dueDate, CancellationToken.None);

        // Assert
        var failed = result.Value.Should().BeOfType<Failed>().Subject;
        failed.Errors.Select(e => e.PropertyPath).Should().BeEquivalentTo(["Date", "Recurrence.Interval"]);
    }

    [Test]
    public async Task CreateTodoItemRequest_ValidInput_MapsToDomain()
    {
        // Arrange
        var request = new ApiModels.CreateTodoItemRequest
        {
            Title = "Ship feature",
            Description = "With ValiMapper",
            DueDate = new ApiModels.DueDate
            {
                Date = new DateOnly(2026, 12, 31),
                Recurrence = new ApiModels.RecurrenceRule
                {
                    Pattern = ApiModels.RecurrencePattern.Weekly,
                    Interval = 2,
                    Offset = null,
                },
            },
            Quadrant = ApiModels.QuadrantType.UrgentImportant,
        };

        // Act
        var result = await _createTodoMapper.ValiMap(request, CancellationToken.None);

        // Assert
        var mapped = result.Value.Should().BeOfType<Mapped<DomainTodoUseCases.CreateTodoItemRequest>>().Subject;
        mapped.Value.Title.Should().Be("Ship feature");
        mapped.Value.Description.Should().Be("With ValiMapper");
        mapped.Value.Quadrant.Should().Be(DomainModels.QuadrantType.UrgentImportant);
        mapped.Value.DueDate.Value.Should().BeOfType<DomainModels.DueDate>();
    }

    [Test]
    public async Task CreateTodoItemRequest_MultipleInvalidFields_AccumulatesErrors()
    {
        // Arrange
        var request = new ApiModels.CreateTodoItemRequest
        {
            Title = "  ",
            DueDate = new ApiModels.DueDate
            {
                Date = new DateOnly(2026, 12, 31),
                Recurrence = new ApiModels.RecurrenceRule
                {
                    Pattern = ApiModels.RecurrencePattern.Daily,
                    Interval = -1,
                    Offset = null,
                },
            },
            Quadrant = (ApiModels.QuadrantType)999,
        };

        // Act
        var result = await _createTodoMapper.ValiMap(request, CancellationToken.None);

        // Assert
        var failed = result.Value.Should().BeOfType<Failed>().Subject;
        failed.Errors.Select(e => e.PropertyPath)
            .Should()
            .BeEquivalentTo(["Title", "DueDate.Recurrence.Interval", "Quadrant"]);
    }

    [Test]
    public async Task UpdateTodoItemRequest_AllOptionalFieldsNull_MapsSuccessfully()
    {
        // Arrange
        var request = new ApiModels.UpdateTodoItemRequest();

        // Act
        var result = await _updateTodoMapper.ValiMap(request, CancellationToken.None);

        // Assert
        var mapped = result.Value.Should().BeOfType<Mapped<DomainTodoUseCases.UpdateTodoItemRequest>>().Subject;
        mapped.Value.Title.Should().BeNull();
        mapped.Value.Description.Should().BeNull();
        mapped.Value.DueDate.Should().BeNull();
        mapped.Value.ClearDueDate.Should().BeNull();
        mapped.Value.Status.Should().BeNull();
        mapped.Value.IsStarted.Should().BeNull();
    }

    [Test]
    public async Task UpdateTodoItemRequest_WhitespaceTitleAndInvalidStatus_ReturnsFailed()
    {
        // Arrange
        var request = new ApiModels.UpdateTodoItemRequest
        {
            Title = "   ",
            Status = (ApiModels.TodoItemStatus)999,
        };

        // Act
        var result = await _updateTodoMapper.ValiMap(request, CancellationToken.None);

        // Assert
        var failed = result.Value.Should().BeOfType<Failed>().Subject;
        failed.Errors.Select(e => e.PropertyPath).Should().BeEquivalentTo(["Title", "Status"]);
    }

    [Test]
    public async Task MoveTodoItemRequest_NegativeIndexAndInvalidQuadrant_AccumulatesErrors()
    {
        // Arrange
        var request = new ApiModels.MoveTodoItemRequest
        {
            TargetQuadrant = (ApiModels.QuadrantType)999,
            TargetIndex = -1,
        };

        // Act
        var result = await _moveTodoMapper.ValiMap(request, CancellationToken.None);

        // Assert
        var failed = result.Value.Should().BeOfType<Failed>().Subject;
        failed.Errors.Select(e => e.PropertyPath).Should().BeEquivalentTo(["TargetQuadrant", "TargetIndex"]);
    }

    [Test]
    public async Task ReorderTodoItemsRequest_EmptyGuidElement_ReturnsIndexedErrorPath()
    {
        // Arrange
        var request = new ApiModels.ReorderTodoItemsRequest
        {
            UrgentImportant = ImmutableList.Create(Guid.Empty),
            ImportantNotUrgent = ImmutableList<Guid>.Empty,
            UrgentNotImportant = ImmutableList<Guid>.Empty,
            NotUrgentNotImportant = ImmutableList<Guid>.Empty,
            Inbox = ImmutableList<Guid>.Empty,
        };

        // Act
        var result = await _reorderTodoMapper.ValiMap(request, CancellationToken.None);

        // Assert
        var failed = result.Value.Should().BeOfType<Failed>().Subject;
        failed.Errors.Should().ContainSingle(e => e.PropertyPath == "UrgentImportant[0]");
    }
}
