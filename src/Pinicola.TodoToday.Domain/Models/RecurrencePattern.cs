namespace Pinicola.TodoToday.Domain.Models;

public enum RecurrencePattern
{
    Daily,
    WorkingDays,
    Weekly,
    Monthly,
    MonthlyWorkingDayFromStart,
    MonthlyWorkingDayBeforeEnd,
    Yearly,
}
