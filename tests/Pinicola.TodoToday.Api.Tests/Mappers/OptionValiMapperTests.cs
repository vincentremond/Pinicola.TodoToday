using Pinicola.LinqValiMapper;
using Pinicola.LinqValiMapper.Model;
using Pinicola.TodoToday.Api.Mappers;
using Pinicola.TodoToday.Domain.Models.Monads;

namespace Pinicola.TodoToday.Api.Tests.Mappers;

[TestFixture]
public class OptionValiMapperTests
{
    private Mock<IValiMapper<string, int>> _innerMapperMock = null!;
    private OptionValiMapper<string, int> _sut = null!;

    [SetUp]
    public void SetUp()
    {
        _innerMapperMock = StrictMock.For<IValiMapper<string, int>>();
        _sut = new OptionValiMapper<string, int>(_innerMapperMock.Object);
    }

    [Test]
    public async Task ValiMap_NullSource_ReturnsNoneWithoutCallingInnerMapper()
    {
        // Arrange & Act
        var result = await _sut.ValiMap(null, CancellationToken.None);

        // Assert
        var mapped = result.Value.Should().BeOfType<Mapped<Option<int>>>().Subject;
        mapped.Value.Value.Should().BeOfType<None>();
        _innerMapperMock.VerifyNoOtherCalls();
    }

    [Test]
    public async Task ValiMap_NonNullValidSource_MapsToSomeOption()
    {
        // Arrange
        _innerMapperMock
            .Setup(m => m.ValiMap("42", CancellationToken.None))
            .Returns(ValiMapResult.Mapped(42));

        // Act
        var result = await _sut.ValiMap("42", CancellationToken.None);

        // Assert
        var mapped = result.Value.Should().BeOfType<Mapped<Option<int>>>().Subject;
        mapped.Value.Value.Should().Be(42);
        _innerMapperMock.VerifyAll();
    }

    [Test]
    public async Task ValiMap_NonNullInvalidSource_PropagatesFailed()
    {
        // Arrange
        _innerMapperMock
            .Setup(m => m.ValiMap("bad", CancellationToken.None))
            .Returns(ValiMapResult.Failed<int>("Value", "Invalid integer"));

        // Act
        var result = await _sut.ValiMap("bad", CancellationToken.None);

        // Assert
        var failed = result.Value.Should().BeOfType<Failed>().Subject;
        failed.Errors.Should().ContainSingle(e => e.PropertyPath == "Value" && e.ErrorMessage == "Invalid integer");
        _innerMapperMock.VerifyAll();
    }
}
