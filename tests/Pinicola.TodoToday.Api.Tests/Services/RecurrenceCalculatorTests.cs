using Pinicola.TodoToday.Domain.Models;
using Pinicola.TodoToday.Domain.Services;

namespace Pinicola.TodoToday.Api.Tests.Services;

[TestFixture]
public class RecurrenceCalculatorTests
{
    [Test]
    public void GetNextDueDate_EveryDay_AddsOneDay()
    {
        // Arrange
        var current = new DateOnly(2026, 12, 29);
        var rule = new RecurrenceRule { Pattern = RecurrencePattern.Daily, Interval = 1, Offset = null };

        // Act
        var next = RecurrenceCalculator.GetNextDueDate(current, rule);

        // Assert
        next.Should().Be(new DateOnly(2026, 12, 30));
    }

    [Test]
    public void GetNextDueDate_EveryWorkingDay_SkipsWeekend()
    {
        // Arrange - 2026-12-25 is Friday
        var friday = new DateOnly(2026, 12, 25);
        var rule = new RecurrenceRule { Pattern = RecurrencePattern.WorkingDays, Interval = 1, Offset = null };

        // Act
        var next = RecurrenceCalculator.GetNextDueDate(friday, rule);

        // Assert - Next working day is Monday 2026-12-28
        next.Should().Be(new DateOnly(2026, 12, 28));
    }

    [Test]
    public void GetNextDueDate_Every2Weeks_Adds14Days()
    {
        // Arrange
        var current = new DateOnly(2026, 12, 29);
        var rule = new RecurrenceRule { Pattern = RecurrencePattern.Weekly, Interval = 2, Offset = null };

        // Act
        var next = RecurrenceCalculator.GetNextDueDate(current, rule);

        // Assert
        next.Should().Be(new DateOnly(2027, 1, 12));
    }

    [Test]
    public void GetNextDueDate_EveryMonth_ClampsToEndOfMonth()
    {
        // Arrange
        var current = new DateOnly(2026, 1, 31);
        var rule = new RecurrenceRule { Pattern = RecurrencePattern.Monthly, Interval = 1, Offset = null };

        // Act
        var next = RecurrenceCalculator.GetNextDueDate(current, rule);

        // Assert
        next.Should().Be(new DateOnly(2026, 2, 28));
    }

    [Test]
    public void GetNextDueDate_FirstWorkingDayOfMonth_SkipsWeekendStart()
    {
        // Arrange - Jan 2027 starts on Fri Jan 1; May 2027 starts on Sat May 1 -> first working day is Mon May 3
        var april = new DateOnly(2027, 4, 1);
        var rule = new RecurrenceRule
        {
            Pattern = RecurrencePattern.MonthlyWorkingDayFromStart,
            Interval = 1,
            Offset = 1,
        };

        // Act
        var next = RecurrenceCalculator.GetNextDueDate(april, rule);

        // Assert
        next.Should().Be(new DateOnly(2027, 5, 3));
    }

    [Test]
    public void GetNextDueDate_SevenWorkingDaysBeforeEndOfMonth_ComputesExpectedDate()
    {
        // Arrange - In Jan 2027, working days at end of month:
        // Jan 29 (1), Jan 28 (2), Jan 27 (3), Jan 26 (4), Jan 25 (5), Jan 22 (6), Jan 21 (7)
        var dec2026 = new DateOnly(2026, 12, 23);
        var rule = new RecurrenceRule
        {
            Pattern = RecurrencePattern.MonthlyWorkingDayBeforeEnd,
            Interval = 1,
            Offset = 7,
        };

        // Act
        var next = RecurrenceCalculator.GetNextDueDate(dec2026, rule);

        // Assert
        next.Should().Be(new DateOnly(2027, 1, 21));
    }

    [Test]
    public void GetNextDueDate_EveryYear_AddsOneYear()
    {
        // Arrange
        var current = new DateOnly(2026, 12, 29);
        var rule = new RecurrenceRule { Pattern = RecurrencePattern.Yearly, Interval = 1, Offset = null };

        // Act
        var next = RecurrenceCalculator.GetNextDueDate(current, rule);

        // Assert
        next.Should().Be(new DateOnly(2027, 12, 29));
    }
}
