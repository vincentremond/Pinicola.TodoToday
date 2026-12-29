using Pinicola.LinqValiMapper.Model;
using Pinicola.TodoToday.Api.Mappers;
using ApiModels = Pinicola.TodoToday.Api.Models;
using DomainModels = Pinicola.TodoToday.Domain.Models;
using DomainMonads = Pinicola.TodoToday.Domain.Models.Monads;

namespace Pinicola.TodoToday.Api.Tests.Mappers;

[TestFixture]
public class DueDateValiMapperTests
{
    private DueDateValiMapper _sut = null!;

    [SetUp]
    public void SetUp()
    {
        var ruleMapper = new RecurrenceRuleValiMapper(new RecurrencePatternValiMapper());
        _sut = new DueDateValiMapper(
            new OptionValiMapper<ApiModels.RecurrenceRule, DomainModels.RecurrenceRule>(ruleMapper)
        );
    }

    [Test]
    public async Task ValiMap_ValidWithoutRecurrence_MapsWithNone()
    {
        // Arrange
        var dueDate = new ApiModels.DueDate
        {
            Date = new DateOnly(2026, 12, 31),
            Recurrence = null,
        };

        // Act
        var result = await _sut.ValiMap(dueDate, CancellationToken.None);

        // Assert
        var mapped = result.Value.Should().BeOfType<Mapped<DomainModels.DueDate>>().Subject;
        mapped.Value.Date.Should().Be(new DateOnly(2026, 12, 31));
        mapped.Value.Recurrence.Value.Should().BeOfType<DomainMonads.None>();
    }

    [Test]
    public async Task ValiMap_ValidWithRecurrence_MapsWithRule()
    {
        // Arrange
        var dueDate = new ApiModels.DueDate
        {
            Date = new DateOnly(2026, 12, 31),
            Recurrence = new ApiModels.RecurrenceRule
            {
                Pattern = ApiModels.RecurrencePattern.Daily,
                Interval = 3,
                Offset = null,
            },
        };

        // Act
        var result = await _sut.ValiMap(dueDate, CancellationToken.None);

        // Assert
        var mapped = result.Value.Should().BeOfType<Mapped<DomainModels.DueDate>>().Subject;
        mapped.Value.Date.Should().Be(new DateOnly(2026, 12, 31));
        var rule = mapped.Value.Recurrence.Value.Should().BeOfType<DomainModels.RecurrenceRule>().Subject;
        rule.Pattern.Should().Be(DomainModels.RecurrencePattern.Daily);
        rule.Interval.Should().Be(3);
    }

    [Test]
    public async Task ValiMap_DefaultDateAndInvalidRecurrence_PrefixesNestedErrorPaths()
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
        var result = await _sut.ValiMap(dueDate, CancellationToken.None);

        // Assert
        var failed = result.Value.Should().BeOfType<Failed>().Subject;
        failed.Errors.Select(e => e.PropertyPath).Should().BeEquivalentTo(["Date", "Recurrence.Interval"]);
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
