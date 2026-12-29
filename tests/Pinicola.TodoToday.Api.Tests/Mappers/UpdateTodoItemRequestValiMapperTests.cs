using Pinicola.LinqValiMapper.Model;
using Pinicola.TodoToday.Api.Mappers;
using ApiModels = Pinicola.TodoToday.Api.Models;
using DomainModels = Pinicola.TodoToday.Domain.Models;
using DomainTodoUseCases = Pinicola.TodoToday.Domain.UseCases.Todos;

namespace Pinicola.TodoToday.Api.Tests.Mappers;

[TestFixture]
public class UpdateTodoItemRequestValiMapperTests
{
    private UpdateTodoItemRequestValiMapper _sut = null!;

    [SetUp]
    public void SetUp()
    {
        var ruleMapper = new RecurrenceRuleValiMapper(new RecurrencePatternValiMapper());
        var dueDateMapper = new DueDateValiMapper(
            new OptionValiMapper<ApiModels.RecurrenceRule, DomainModels.RecurrenceRule>(ruleMapper)
        );
        _sut = new UpdateTodoItemRequestValiMapper(dueDateMapper, new TodoItemStatusValiMapper());
    }

    [Test]
    public async Task ValiMap_AllOptionalFieldsNull_MapsSuccessfully()
    {
        // Arrange
        var request = new ApiModels.UpdateTodoItemRequest();

        // Act
        var result = await _sut.ValiMap(request, CancellationToken.None);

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
    public async Task ValiMap_AllFieldsPopulated_MapsToDomain()
    {
        // Arrange
        var request = new ApiModels.UpdateTodoItemRequest
        {
            Title = "Updated Title",
            Description = "Updated Description",
            DueDate = new ApiModels.DueDate
            {
                Date = new DateOnly(2027, 1, 15),
                Recurrence = null,
            },
            ClearDueDate = false,
            Status = ApiModels.TodoItemStatus.Done,
            IsStarted = true,
        };

        // Act
        var result = await _sut.ValiMap(request, CancellationToken.None);

        // Assert
        var mapped = result.Value.Should().BeOfType<Mapped<DomainTodoUseCases.UpdateTodoItemRequest>>().Subject;
        mapped.Value.Title.Should().Be("Updated Title");
        mapped.Value.Description.Should().Be("Updated Description");
        mapped.Value.DueDate.Should().NotBeNull();
        mapped.Value.DueDate!.Date.Should().Be(new DateOnly(2027, 1, 15));
        mapped.Value.ClearDueDate.Should().BeFalse();
        mapped.Value.Status.Should().Be(DomainModels.TodoItemStatus.Done);
        mapped.Value.IsStarted.Should().BeTrue();
    }

    [Test]
    public async Task ValiMap_WhitespaceTitleAndInvalidStatus_ReturnsFailed()
    {
        // Arrange
        var request = new ApiModels.UpdateTodoItemRequest
        {
            Title = "   ",
            Status = (ApiModels.TodoItemStatus)999,
        };

        // Act
        var result = await _sut.ValiMap(request, CancellationToken.None);

        // Assert
        var failed = result.Value.Should().BeOfType<Failed>().Subject;
        failed.Errors.Select(e => e.PropertyPath).Should().BeEquivalentTo(["Title", "Status"]);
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
