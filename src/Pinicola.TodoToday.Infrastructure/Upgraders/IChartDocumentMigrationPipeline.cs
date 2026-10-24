using Pinicola.TodoToday.Infrastructure.Documents.V2;

namespace Pinicola.TodoToday.Infrastructure.Upgraders;

public interface IChartDocumentMigrationPipeline
{
    int CurrentVersion { get; }

    (ChartDocumentV2 Document, bool WasUpgraded) DeserializeAndUpgrade(string json);
}
