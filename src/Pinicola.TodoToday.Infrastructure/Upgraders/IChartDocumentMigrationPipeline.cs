using Pinicola.TodoToday.Infrastructure.Documents.V3;

namespace Pinicola.TodoToday.Infrastructure.Upgraders;

public interface IChartDocumentMigrationPipeline
{
    int CurrentVersion { get; }

    (ChartDocumentV3 Document, bool WasUpgraded) DeserializeAndUpgrade(string json);
}
