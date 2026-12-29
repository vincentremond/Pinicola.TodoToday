using System.Text.Json.Serialization;

namespace Pinicola.TodoToday.Api.Models;

[JsonConverter(typeof(JsonStringEnumConverter<RecurrencePattern>))]
public enum RecurrencePattern
{
    [JsonStringEnumMemberName("daily")]
    Daily,
    [JsonStringEnumMemberName("workingDays")]
    WorkingDays,
    [JsonStringEnumMemberName("weekly")]
    Weekly,
    [JsonStringEnumMemberName("monthly")]
    Monthly,
    [JsonStringEnumMemberName("monthlyWorkingDayFromStart")]
    MonthlyWorkingDayFromStart,
    [JsonStringEnumMemberName("monthlyWorkingDayBeforeEnd")]
    MonthlyWorkingDayBeforeEnd,
    [JsonStringEnumMemberName("yearly")]
    Yearly,
}
