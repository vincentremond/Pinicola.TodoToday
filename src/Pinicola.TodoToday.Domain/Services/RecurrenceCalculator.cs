using Pinicola.TodoToday.Domain.Models;

namespace Pinicola.TodoToday.Domain.Services;

public static class RecurrenceCalculator
{
    public static DateOnly GetNextDueDate(DateOnly currentDueDate, RecurrenceRule rule)
    {
        ArgumentNullException.ThrowIfNull(rule);

        var interval = Math.Max(1, rule.Interval);

        return rule.Pattern switch
        {
            RecurrencePattern.Daily => currentDueDate.AddDays(interval),
            RecurrencePattern.WorkingDays => AddWorkingDays(currentDueDate, interval),
            RecurrencePattern.Weekly => currentDueDate.AddDays(7 * interval),
            RecurrencePattern.Monthly => currentDueDate.AddMonths(interval),
            RecurrencePattern.MonthlyWorkingDayFromStart => GetNthWorkingDayFromStart(
                currentDueDate.AddMonths(interval),
                Math.Max(1, rule.Offset ?? 1)),
            RecurrencePattern.MonthlyWorkingDayBeforeEnd => GetNthWorkingDayBeforeEnd(
                currentDueDate.AddMonths(interval),
                Math.Max(1, rule.Offset ?? 1)),
            RecurrencePattern.Yearly => currentDueDate.AddYears(interval),
            _ => throw new ArgumentOutOfRangeException(nameof(rule), rule.Pattern, $"Unknown recurrence pattern '{rule.Pattern}'"),
        };
    }

    public static bool IsWorkingDay(DateOnly date) =>
        date.DayOfWeek is not DayOfWeek.Saturday and not DayOfWeek.Sunday;

    private static DateOnly AddWorkingDays(DateOnly start, int workingDaysToAdd)
    {
        var current = start;
        var remaining = workingDaysToAdd;

        while (remaining > 0)
        {
            current = current.AddDays(1);
            if (IsWorkingDay(current))
            {
                remaining--;
            }
        }

        return current;
    }

    private static List<DateOnly> GetWorkingDaysInMonth(int year, int month)
    {
        var daysInMonth = DateTime.DaysInMonth(year, month);
        var result = new List<DateOnly>(daysInMonth);

        for (var day = 1; day <= daysInMonth; day++)
        {
            var date = new DateOnly(year, month, day);
            if (IsWorkingDay(date))
            {
                result.Add(date);
            }
        }

        return result;
    }

    private static DateOnly GetNthWorkingDayFromStart(DateOnly targetMonthDate, int offset)
    {
        var workingDays = GetWorkingDaysInMonth(targetMonthDate.Year, targetMonthDate.Month);
        var index = Math.Min(offset - 1, workingDays.Count - 1);
        return workingDays[index];
    }

    private static DateOnly GetNthWorkingDayBeforeEnd(DateOnly targetMonthDate, int offset)
    {
        var workingDays = GetWorkingDaysInMonth(targetMonthDate.Year, targetMonthDate.Month);
        var index = Math.Max(0, workingDays.Count - offset);
        return workingDays[index];
    }
}
