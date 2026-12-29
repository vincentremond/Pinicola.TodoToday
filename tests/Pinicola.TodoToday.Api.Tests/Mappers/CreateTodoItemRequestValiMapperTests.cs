using Pinicola.LinqValiMapper.Model;
using Pinicola.TodoToday.Api.Mappers;
using ApiModels = Pinicola.TodoToday.Api.Models;
using DomainModels = Pinicola.TodoToday.Domain.Models;
using DomainMonads = Pinicola.TodoToday.Domain.Models.Monads;
using DomainTodoUseCases = Pinicola.TodoToday.Domain.UseCases.Todos;

namespace Pinicola.TodoToday.Api.Tests.Mappers;

[TestFixture]
public class CreateTodoItemRequestValiMapperTests
{
    private CreateTodoItemRequestValiMapper _sut = null!;

    [SetUp]
    public void SetUp()
    {
        var ruleMapper = new RecurrenceRuleValiMapper(new RecurrencePatternValiMapper());
        var dueDateMapper = new DueDateValiMapper(
            new OptionValiMapper<ApiModels.RecurrenceRule, DomainModels.RecurrenceRule>(ruleMapper)
        );
        _sut = new CreateTodoItemRequestValiMapper(
            new OptionValiMapper<ApiModels.DueDate, DomainModels.DueDate>(dueDateMapper),
            new QuadrantTypeValiMapper()
        );
    }

    [Test]
    public async Task ValiMap_ValidMinimalInput_MapsWithNoneDueDate()
    {
        // Arrange
        var request = new ApiModels.CreateTodoItemRequest
        {
            Title = "Minimal task",
            Quadrant = ApiModels.QuadrantType.Inbox,
        };

        // Act
        var result = await _sut.ValiMap(request, CancellationToken.None);

        // Assert
        var mapped = result.Value.Should().BeOfType<Mapped<DomainTodoUseCases.CreateTodoItemRequest>>().Subject;
        mapped.Value.Title.Should().Be("Minimal task");
        mapped.Value.Description.Should().BeNull();
        mapped.Value.DueDate.Value.Should().BeOfType<DomainMonads.None>();
        mapped.Value.Quadrant.Should().Be(DomainModels.QuadrantType.Inbox);
    }

    [Test]
    public async Task ValiMap_ValidFullInput_MapsToDomain()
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
        var result = await _sut.ValiMap(request, CancellationToken.None);

        // Assert
        var mapped = result.Value.Should().BeOfType<Mapped<DomainTodoUseCases.CreateTodoItemRequest>>().Subject;
        mapped.Value.Title.Should().Be("Ship feature");
        mapped.Value.Description.Should().Be("With ValiMapper");
        mapped.Value.Quadrant.Should().Be(DomainModels.QuadrantType.UrgentImportant);
        mapped.Value.DueDate.Value.Should().BeOfType<DomainModels.DueDate>();
    }

    [Test]
    public async Task ValiMap_MultipleInvalidFields_AccumulatesErrors()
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
        var result = await _sut.ValiMap(request, CancellationToken.None);

        // Assert
        var failed = result.Value.Should().BeOfType<Failed>().Subject;
        failed.Errors.Select(e => e.PropertyPath)
            .Should()
            .BeEquivalentTo(["Title", "DueDate.Recurrence.Interval", "Quadrant"]);
    }

    [Test]
    public void ValiMap_NullSource_ThrowsArgumentNullException()
    {
        // Arrange & Act
        var act = () => _sut.ValiMap(null!, CancellationToken.None);

        // Assert
        act.Should().Throw<ArgumentNullException>().WithParameterName("source");
    }
}
