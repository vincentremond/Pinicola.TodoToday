using Pinicola.LinqValiMapper.Model;
using Pinicola.TodoToday.Api.Mappers;
using ApiModels = Pinicola.TodoToday.Api.Models;
using DomainModels = Pinicola.TodoToday.Domain.Models;

namespace Pinicola.TodoToday.Api.Tests.Mappers;

[TestFixture]
public class TodoItemStatusValiMapperTests
{
    private TodoItemStatusValiMapper _sut = null!;

    [SetUp]
    public void SetUp()
    {
        _sut = new TodoItemStatusValiMapper();
    }

    [TestCase(ApiModels.TodoItemStatus.Active, DomainModels.TodoItemStatus.Active)]
    [TestCase(ApiModels.TodoItemStatus.Done, DomainModels.TodoItemStatus.Done)]
    [TestCase(ApiModels.TodoItemStatus.Cancelled, DomainModels.TodoItemStatus.Cancelled)]
    [TestCase(ApiModels.TodoItemStatus.Postponed, DomainModels.TodoItemStatus.Postponed)]
    public async Task ValiMap_DefinedValue_MapsToDomain(
        ApiModels.TodoItemStatus input,
        DomainModels.TodoItemStatus expected
    )
    {
        // Arrange & Act
        var result = await _sut.ValiMap(input, CancellationToken.None);

        // Assert
        var mapped = result.Value.Should().BeOfType<Mapped<DomainModels.TodoItemStatus>>().Subject;
        mapped.Value.Should().Be(expected);
    }

    [Test]
    public async Task ValiMap_UndefinedValue_ReturnsFailed()
    {
        // Arrange
        var invalid = (ApiModels.TodoItemStatus)999;

        // Act
        var result = await _sut.ValiMap(invalid, CancellationToken.None);

        // Assert
        result.Value.Should().BeOfType<Failed>();
    }
}
