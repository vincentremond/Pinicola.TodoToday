using System.Collections.Immutable;
using Pinicola.LinqValiMapper.Model;
using Pinicola.TodoToday.Api.Mappers;
using ApiModels = Pinicola.TodoToday.Api.Models;
using DomainTodoUseCases = Pinicola.TodoToday.Domain.UseCases.Todos;

namespace Pinicola.TodoToday.Api.Tests.Mappers;

[TestFixture]
public class ReorderTodoItemsRequestValiMapperTests
{
    private ReorderTodoItemsRequestValiMapper _sut = null!;

    [SetUp]
    public void SetUp()
    {
        _sut = new ReorderTodoItemsRequestValiMapper();
    }

    [Test]
    public async Task ValiMap_ValidLists_MapsToDomain()
    {
        // Arrange
        var id1 = Guid.NewGuid();
        var id2 = Guid.NewGuid();
        var request = new ApiModels.ReorderTodoItemsRequest
        {
            UrgentImportant = ImmutableList.Create(id1),
            ImportantNotUrgent = ImmutableList.Create(id2),
            UrgentNotImportant = ImmutableList<Guid>.Empty,
            NotUrgentNotImportant = ImmutableList<Guid>.Empty,
            Inbox = ImmutableList<Guid>.Empty,
        };

        // Act
        var result = await _sut.ValiMap(request, CancellationToken.None);

        // Assert
        var mapped = result.Value.Should().BeOfType<Mapped<DomainTodoUseCases.ReorderTodoItemsRequest>>().Subject;
        mapped.Value.UrgentImportant.Should().ContainSingle().Which.Should().Be(id1);
        mapped.Value.ImportantNotUrgent.Should().ContainSingle().Which.Should().Be(id2);
        mapped.Value.UrgentNotImportant.Should().BeEmpty();
        mapped.Value.NotUrgentNotImportant.Should().BeEmpty();
        mapped.Value.Inbox.Should().BeEmpty();
    }

    [Test]
    public async Task ValiMap_EmptyGuidElements_ReturnsIndexedErrorPaths()
    {
        // Arrange
        var request = new ApiModels.ReorderTodoItemsRequest
        {
            UrgentImportant = ImmutableList.Create(Guid.Empty),
            ImportantNotUrgent = ImmutableList<Guid>.Empty,
            UrgentNotImportant = ImmutableList<Guid>.Empty,
            NotUrgentNotImportant = ImmutableList<Guid>.Empty,
            Inbox = ImmutableList.Create(Guid.NewGuid(), Guid.Empty),
        };

        // Act
        var result = await _sut.ValiMap(request, CancellationToken.None);

        // Assert
        var failed = result.Value.Should().BeOfType<Failed>().Subject;
        failed.Errors.Select(e => e.PropertyPath).Should().BeEquivalentTo(["UrgentImportant[0]", "Inbox[1]"]);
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
