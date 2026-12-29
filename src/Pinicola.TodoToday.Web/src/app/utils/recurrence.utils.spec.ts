import { describe, it, expect } from 'vitest';
import { RecurrencePattern } from '../models/chart.model';
import { computeNextDueDate, formatRecurrenceSummary } from './recurrence.utils';

describe('recurrence.utils', () => {
  it('computes every day', () => {
    expect(
      computeNextDueDate('2026-12-29', {
        pattern: RecurrencePattern.Daily,
        interval: 1,
        offset: null,
      }),
    ).toBe('2026-12-30');
  });

  it('computes every working day skipping weekends', () => {
    expect(
      computeNextDueDate('2026-12-25', {
        pattern: RecurrencePattern.WorkingDays,
        interval: 1,
        offset: null,
      }),
    ).toBe('2026-12-28');
  });

  it('computes every 2 weeks', () => {
    expect(
      computeNextDueDate('2026-12-29', {
        pattern: RecurrencePattern.Weekly,
        interval: 2,
        offset: null,
      }),
    ).toBe('2027-01-12');
  });

  it('computes every month with clamping', () => {
    expect(
      computeNextDueDate('2026-01-31', {
        pattern: RecurrencePattern.Monthly,
        interval: 1,
        offset: null,
      }),
    ).toBe('2026-02-28');
  });

  it('computes first working day of the month', () => {
    expect(
      computeNextDueDate('2027-04-01', {
        pattern: RecurrencePattern.MonthlyWorkingDayFromStart,
        interval: 1,
        offset: 1,
      }),
    ).toBe('2027-05-03');
  });

  it('computes 7 working days before end of the month', () => {
    expect(
      computeNextDueDate('2026-12-23', {
        pattern: RecurrencePattern.MonthlyWorkingDayBeforeEnd,
        interval: 1,
        offset: 7,
      }),
    ).toBe('2027-01-21');
  });

  it('computes every year', () => {
    expect(
      computeNextDueDate('2026-12-29', {
        pattern: RecurrencePattern.Yearly,
        interval: 1,
        offset: null,
      }),
    ).toBe('2027-12-29');
  });

  it('formats human-readable summaries', () => {
    expect(
      formatRecurrenceSummary({ pattern: RecurrencePattern.Daily, interval: 1, offset: null }),
    ).toBe('Every day');
    expect(
      formatRecurrenceSummary({
        pattern: RecurrencePattern.WorkingDays,
        interval: 1,
        offset: null,
      }),
    ).toBe('Every working day');
    expect(
      formatRecurrenceSummary({ pattern: RecurrencePattern.Weekly, interval: 2, offset: null }),
    ).toBe('Every 2 weeks');
    expect(
      formatRecurrenceSummary({
        pattern: RecurrencePattern.MonthlyWorkingDayFromStart,
        interval: 1,
        offset: 1,
      }),
    ).toBe('1st working day of the month');
    expect(
      formatRecurrenceSummary({
        pattern: RecurrencePattern.MonthlyWorkingDayBeforeEnd,
        interval: 1,
        offset: 7,
      }),
    ).toBe('7 working days before end of month');
  });
});
