using System.Text.Json;
using System.Text.Json.Serialization;
using Pinicola.TodoToday.Infrastructure.Documents.V4;

namespace Pinicola.TodoToday.Infrastructure.Converters;

public class SingleLineTodoItemConverter : JsonConverter<TodoItemDocumentV4>
{
    private static readonly JsonSerializerOptions _compactOptions = new()
    {
        WriteIndented = false,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
    };

    public override TodoItemDocumentV4? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return JsonSerializer.Deserialize<TodoItemDocumentV4>(ref reader, _compactOptions);
    }

    public override void Write(Utf8JsonWriter writer, TodoItemDocumentV4 value, JsonSerializerOptions options)
    {
        var json = JsonSerializer.Serialize(value, _compactOptions);
        if (options.WriteIndented)
        {
            var indent = new string(' ', writer.CurrentDepth * 2);
            writer.WriteRawValue($"\n{indent}{json}", skipInputValidation: true);
        }
        else
        {
            writer.WriteRawValue(json, skipInputValidation: true);
        }
    }
}
