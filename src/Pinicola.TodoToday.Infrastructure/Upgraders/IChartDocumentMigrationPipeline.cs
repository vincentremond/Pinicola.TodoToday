using Pinicola.TodoToday.Infrastructure.Documents.V5;

namespace Pinicola.TodoToday.Infrastructure.Upgraders;

public interface IChartDocumentMigrationPipeline
{
    int CurrentVersion { get; }

    (ChartDocumentV5 Document, bool WasUpgraded) DeserializeAndUpgrade(string json);
}
