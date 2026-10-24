namespace Pinicola.TodoToday.Infrastructure.Upgraders;

public interface IChartDocumentUpgrader<in TFrom, out TTo>
{
    int FromVersion { get; }
    int ToVersion { get; }
    TTo Upgrade(TFrom document);
}
