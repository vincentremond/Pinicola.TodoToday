using Pinicola.LinqValiMapper.Model;
using Pinicola.TodoToday.Api.Mappers;
using ApiModels = Pinicola.TodoToday.Api.Models;
using DomainChartUseCases = Pinicola.TodoToday.Domain.UseCases.Charts;

namespace Pinicola.TodoToday.Api.Tests.Mappers;

[TestFixture]
public class UpdateChartRequestValiMapperTests
{
    private UpdateChartRequestValiMapper _sut = null!;

    [SetUp]
    public void SetUp()
    {
        _sut = new UpdateChartRequestValiMapper();
    }

    [Test]
    public async Task ValiMap_ValidInput_MapsToDomain()
    {
        // Arrange
        var request = new ApiModels.UpdateChartRequest { Name = "Renamed Chart" };

        // Act
        var result = await _sut.ValiMap(request, CancellationToken.None);

        // Assert
        var mapped = result.Value.Should().BeOfType<Mapped<DomainChartUseCases.UpdateChartRequest>>().Subject;
        mapped.Value.Name.Should().Be("Renamed Chart");
    }

    [TestCase("")]
    [TestCase("   ")]
    public async Task ValiMap_WhitespaceName_ReturnsFailed(string name)
    {
        // Arrange
        var request = new ApiModels.UpdateChartRequest { Name = name };

        // Act
        var result = await _sut.ValiMap(request, CancellationToken.None);

        // Assert
        var failed = result.Value.Should().BeOfType<Failed>().Subject;
        failed.Errors.Should().ContainSingle(e => e.PropertyPath == "Name");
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
