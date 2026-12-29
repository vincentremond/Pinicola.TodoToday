using System.Text.Json;
using Pinicola.TodoToday.Infrastructure.Documents.V1;
using Pinicola.TodoToday.Infrastructure.Documents.V2;
using Pinicola.TodoToday.Infrastructure.Documents.V3;
using Pinicola.TodoToday.Infrastructure.Documents.V4;
using Pinicola.TodoToday.Infrastructure.Documents.V5;

namespace Pinicola.TodoToday.Infrastructure.Upgraders;

public class ChartDocumentMigrationPipeline : IChartDocumentMigrationPipeline
{
    private readonly V1ToV2ChartDocumentUpgrader _v1ToV2Upgrader;
    private readonly V2ToV3ChartDocumentUpgrader _v2ToV3Upgrader;
    private readonly V3ToV4ChartDocumentUpgrader _v3ToV4Upgrader;
    private readonly V4ToV5ChartDocumentUpgrader _v4ToV5Upgrader;

    private static readonly JsonSerializerOptions _deserializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    public ChartDocumentMigrationPipeline(
        V1ToV2ChartDocumentUpgrader v1ToV2Upgrader,
        V2ToV3ChartDocumentUpgrader v2ToV3Upgrader,
        V3ToV4ChartDocumentUpgrader v3ToV4Upgrader,
        V4ToV5ChartDocumentUpgrader v4ToV5Upgrader)
    {
        ArgumentNullException.ThrowIfNull(v1ToV2Upgrader);
        ArgumentNullException.ThrowIfNull(v2ToV3Upgrader);
        ArgumentNullException.ThrowIfNull(v3ToV4Upgrader);
        ArgumentNullException.ThrowIfNull(v4ToV5Upgrader);
        _v1ToV2Upgrader = v1ToV2Upgrader;
        _v2ToV3Upgrader = v2ToV3Upgrader;
        _v3ToV4Upgrader = v3ToV4Upgrader;
        _v4ToV5Upgrader = v4ToV5Upgrader;
    }

    public int CurrentVersion => ChartDocumentV5.Version;

    public (ChartDocumentV5 Document, bool WasUpgraded) DeserializeAndUpgrade(string json)
    {
        using var jsonDoc = JsonDocument.Parse(json);
        var root = jsonDoc.RootElement;

        var version = DetectVersion(root);

        if (version < 1)
        {
            throw new InvalidOperationException($"Invalid document schema version: {version}.");
        }

        if (version > CurrentVersion)
        {
            throw new NotSupportedException($"Document schema version {version} is not supported. Current version is {CurrentVersion}.");
        }

        if (version == 1)
        {
            var v1Doc = JsonSerializer.Deserialize<ChartDocumentV1>(json, _deserializerOptions)
                        ?? throw new InvalidOperationException("Failed to deserialize legacy V1 chart document.");

            var v2Doc = _v1ToV2Upgrader.Upgrade(v1Doc);
            var v3Doc = _v2ToV3Upgrader.Upgrade(v2Doc);
            var v4Doc = _v3ToV4Upgrader.Upgrade(v3Doc);
            var v5Doc = _v4ToV5Upgrader.Upgrade(v4Doc);
            return (v5Doc, WasUpgraded: true);
        }

        if (version == 2)
        {
            var v2Doc = JsonSerializer.Deserialize<ChartDocumentV2>(json, _deserializerOptions)
                        ?? throw new InvalidOperationException("Failed to deserialize V2 chart document.");

            var v3Doc = _v2ToV3Upgrader.Upgrade(v2Doc);
            var v4Doc = _v3ToV4Upgrader.Upgrade(v3Doc);
            var v5Doc = _v4ToV5Upgrader.Upgrade(v4Doc);
            return (v5Doc, WasUpgraded: true);
        }

        if (version == 3)
        {
            var v3Doc = JsonSerializer.Deserialize<ChartDocumentV3>(json, _deserializerOptions)
                        ?? throw new InvalidOperationException("Failed to deserialize V3 chart document.");

            var v4Doc = _v3ToV4Upgrader.Upgrade(v3Doc);
            var v5Doc = _v4ToV5Upgrader.Upgrade(v4Doc);
            return (v5Doc, WasUpgraded: true);
        }

        if (version == 4)
        {
            var v4Doc = JsonSerializer.Deserialize<ChartDocumentV4>(json, _deserializerOptions)
                        ?? throw new InvalidOperationException("Failed to deserialize V4 chart document.");

            var v5Doc = _v4ToV5Upgrader.Upgrade(v4Doc);
            return (v5Doc, WasUpgraded: true);
        }

        if (version == 5)
        {
            var v5Doc = JsonSerializer.Deserialize<ChartDocumentV5>(json, _deserializerOptions)
                        ?? throw new InvalidOperationException("Failed to deserialize V5 chart document.");

            return (v5Doc, WasUpgraded: false);
        }

        throw new InvalidOperationException($"Unhandled document schema version: {version}.");
    }

    private static int DetectVersion(JsonElement root)
    {
        foreach (var property in root.EnumerateObject())
        {
            if (string.Equals(property.Name, "schemaVersion", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(property.Name, "version", StringComparison.OrdinalIgnoreCase))
            {
                if (property.Value.ValueKind == JsonValueKind.Number && property.Value.TryGetInt32(out var v))
                {
                    return v;
                }

                if (property.Value.ValueKind == JsonValueKind.String && int.TryParse(property.Value.GetString(), out var vParsed))
                {
                    return vParsed;
                }
            }
        }

        // Unversioned legacy documents are treated as Version 1
        return ChartDocumentV1.Version;
    }
}
