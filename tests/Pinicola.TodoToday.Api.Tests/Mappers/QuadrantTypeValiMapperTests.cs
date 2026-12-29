using Pinicola.LinqValiMapper.Model;
using Pinicola.TodoToday.Api.Mappers;
using ApiModels = Pinicola.TodoToday.Api.Models;
using DomainModels = Pinicola.TodoToday.Domain.Models;

namespace Pinicola.TodoToday.Api.Tests.Mappers;

[TestFixture]
public class QuadrantTypeValiMapperTests
{
    private QuadrantTypeValiMapper _sut = null!;

    [SetUp]
    public void SetUp()
    {
        _sut = new QuadrantTypeValiMapper();
    }

    [TestCase(ApiModels.QuadrantType.UrgentImportant, DomainModels.QuadrantType.UrgentImportant)]
    [TestCase(ApiModels.QuadrantType.ImportantNotUrgent, DomainModels.QuadrantType.ImportantNotUrgent)]
    [TestCase(ApiModels.QuadrantType.UrgentNotImportant, DomainModels.QuadrantType.UrgentNotImportant)]
    [TestCase(ApiModels.QuadrantType.NotUrgentNotImportant, DomainModels.QuadrantType.NotUrgentNotImportant)]
    [TestCase(ApiModels.QuadrantType.Inbox, DomainModels.QuadrantType.Inbox)]
    public async Task ValiMap_DefinedValue_MapsToDomain(
        ApiModels.QuadrantType input,
        DomainModels.QuadrantType expected
    )
    {
        // Arrange & Act
        var result = await _sut.ValiMap(input, CancellationToken.None);

        // Assert
        var mapped = result.Value.Should().BeOfType<Mapped<DomainModels.QuadrantType>>().Subject;
        mapped.Value.Should().Be(expected);
    }

    [Test]
    public async Task ValiMap_UndefinedValue_ReturnsFailed()
    {
        // Arrange
        var invalid = (ApiModels.QuadrantType)999;

        // Act
        var result = await _sut.ValiMap(invalid, CancellationToken.None);

        // Assert
        result.Value.Should().BeOfType<Failed>();
    }
}
