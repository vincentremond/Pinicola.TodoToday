using Pinicola.TodoToday.Infrastructure.Documents.V4;

namespace Pinicola.TodoToday.Infrastructure.Upgraders;

public interface IChartDocumentMigrationPipeline
{
    int CurrentVersion { get; }

    (ChartDocumentV4 Document, bool WasUpgraded) DeserializeAndUpgrade(string json);
}
