using Pinicola.LinqValiMapper.Model;
using Pinicola.TodoToday.Api.Mappers;
using ApiModels = Pinicola.TodoToday.Api.Models;
using DomainModels = Pinicola.TodoToday.Domain.Models;

namespace Pinicola.TodoToday.Api.Tests.Mappers;

[TestFixture]
public class RecurrencePatternValiMapperTests
{
    private RecurrencePatternValiMapper _sut = null!;

    [SetUp]
    public void SetUp()
    {
        _sut = new RecurrencePatternValiMapper();
    }

    [TestCase(ApiModels.RecurrencePattern.Daily, DomainModels.RecurrencePattern.Daily)]
    [TestCase(ApiModels.RecurrencePattern.WorkingDays, DomainModels.RecurrencePattern.WorkingDays)]
    [TestCase(ApiModels.RecurrencePattern.Weekly, DomainModels.RecurrencePattern.Weekly)]
    [TestCase(ApiModels.RecurrencePattern.Monthly, DomainModels.RecurrencePattern.Monthly)]
    [TestCase(ApiModels.RecurrencePattern.MonthlyWorkingDayFromStart, DomainModels.RecurrencePattern.MonthlyWorkingDayFromStart)]
    [TestCase(ApiModels.RecurrencePattern.MonthlyWorkingDayBeforeEnd, DomainModels.RecurrencePattern.MonthlyWorkingDayBeforeEnd)]
    [TestCase(ApiModels.RecurrencePattern.Yearly, DomainModels.RecurrencePattern.Yearly)]
    public async Task ValiMap_DefinedValue_MapsToDomain(
        ApiModels.RecurrencePattern input,
        DomainModels.RecurrencePattern expected
    )
    {
        // Arrange & Act
        var result = await _sut.ValiMap(input, CancellationToken.None);

        // Assert
        var mapped = result.Value.Should().BeOfType<Mapped<DomainModels.RecurrencePattern>>().Subject;
        mapped.Value.Should().Be(expected);
    }

    [Test]
    public async Task ValiMap_UndefinedValue_ReturnsFailed()
    {
        // Arrange
        var invalid = (ApiModels.RecurrencePattern)999;

        // Act
        var result = await _sut.ValiMap(invalid, CancellationToken.None);

        // Assert
        result.Value.Should().BeOfType<Failed>();
    }
}
