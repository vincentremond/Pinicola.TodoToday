using Pinicola.LinqValiMapper.Model;
using Pinicola.TodoToday.Api.Mappers;
using ApiModels = Pinicola.TodoToday.Api.Models;
using DomainModels = Pinicola.TodoToday.Domain.Models;
using DomainTodoUseCases = Pinicola.TodoToday.Domain.UseCases.Todos;

namespace Pinicola.TodoToday.Api.Tests.Mappers;

[TestFixture]
public class MoveTodoItemRequestValiMapperTests
{
    private MoveTodoItemRequestValiMapper _sut = null!;

    [SetUp]
    public void SetUp()
    {
        _sut = new MoveTodoItemRequestValiMapper(new QuadrantTypeValiMapper());
    }

    [TestCase(0)]
    [TestCase(5)]
    public async Task ValiMap_ValidInput_MapsToDomain(int targetIndex)
    {
        // Arrange
        var request = new ApiModels.MoveTodoItemRequest
        {
            TargetQuadrant = ApiModels.QuadrantType.ImportantNotUrgent,
            TargetIndex = targetIndex,
        };

        // Act
        var result = await _sut.ValiMap(request, CancellationToken.None);

        // Assert
        var mapped = result.Value.Should().BeOfType<Mapped<DomainTodoUseCases.MoveTodoItemRequest>>().Subject;
        mapped.Value.TargetQuadrant.Should().Be(DomainModels.QuadrantType.ImportantNotUrgent);
        mapped.Value.TargetIndex.Should().Be(targetIndex);
    }

    [Test]
    public async Task ValiMap_NegativeIndexAndInvalidQuadrant_AccumulatesErrors()
    {
        // Arrange
        var request = new ApiModels.MoveTodoItemRequest
        {
            TargetQuadrant = (ApiModels.QuadrantType)999,
            TargetIndex = -1,
        };

        // Act
        var result = await _sut.ValiMap(request, CancellationToken.None);

        // Assert
        var failed = result.Value.Should().BeOfType<Failed>().Subject;
        failed.Errors.Select(e => e.PropertyPath).Should().BeEquivalentTo(["TargetQuadrant", "TargetIndex"]);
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
