using Pinicola.LinqValiMapper.Model;
using Pinicola.TodoToday.Api.Mappers;
using ApiModels = Pinicola.TodoToday.Api.Models;
using DomainModels = Pinicola.TodoToday.Domain.Models;

namespace Pinicola.TodoToday.Api.Tests.Mappers;

[TestFixture]
public class RecurrenceRuleValiMapperTests
{
    private RecurrenceRuleValiMapper _sut = null!;

    [SetUp]
    public void SetUp()
    {
        _sut = new RecurrenceRuleValiMapper(new RecurrencePatternValiMapper());
    }

    [Test]
    public async Task ValiMap_ValidWithoutOffset_MapsToDomain()
    {
        // Arrange
        var rule = new ApiModels.RecurrenceRule
        {
            Pattern = ApiModels.RecurrencePattern.Weekly,
            Interval = 2,
            Offset = null,
        };

        // Act
        var result = await _sut.ValiMap(rule, CancellationToken.None);

        // Assert
        var mapped = result.Value.Should().BeOfType<Mapped<DomainModels.RecurrenceRule>>().Subject;
        mapped.Value.Pattern.Should().Be(DomainModels.RecurrencePattern.Weekly);
        mapped.Value.Interval.Should().Be(2);
        mapped.Value.Offset.Should().BeNull();
    }

    [Test]
    public async Task ValiMap_ValidWithPositiveOffset_MapsToDomain()
    {
        // Arrange
        var rule = new ApiModels.RecurrenceRule
        {
            Pattern = ApiModels.RecurrencePattern.MonthlyWorkingDayFromStart,
            Interval = 1,
            Offset = 3,
        };

        // Act
        var result = await _sut.ValiMap(rule, CancellationToken.None);

        // Assert
        var mapped = result.Value.Should().BeOfType<Mapped<DomainModels.RecurrenceRule>>().Subject;
        mapped.Value.Pattern.Should().Be(DomainModels.RecurrencePattern.MonthlyWorkingDayFromStart);
        mapped.Value.Interval.Should().Be(1);
        mapped.Value.Offset.Should().Be(3);
    }

    [Test]
    public async Task ValiMap_InvalidFields_AccumulatesAllErrors()
    {
        // Arrange
        var rule = new ApiModels.RecurrenceRule
        {
            Pattern = (ApiModels.RecurrencePattern)999,
            Interval = 0,
            Offset = -2,
        };

        // Act
        var result = await _sut.ValiMap(rule, CancellationToken.None);

        // Assert
        var failed = result.Value.Should().BeOfType<Failed>().Subject;
        failed.Errors.Select(e => e.PropertyPath).Should().BeEquivalentTo(["Pattern", "Interval", "Offset"]);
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
