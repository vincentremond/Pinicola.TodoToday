import { RecurrencePattern, RecurrenceRule } from '../models/chart.model';

function parseIsoDate(iso: string): Date | null {
  const parts = iso.split('-').map(Number);
  if (parts.length !== 3 || parts.some(isNaN)) return null;
  return new Date(parts[0], parts[1] - 1, parts[2]);
}

function toIsoDate(date: Date): string {
  const year = date.getFullYear();
  const month = String(date.getMonth() + 1).padStart(2, '0');
  const day = String(date.getDate()).padStart(2, '0');
  return `${year}-${month}-${day}`;
}

function isWorkingDay(date: Date): boolean {
  const day = date.getDay();
  return day !== 0 && day !== 6;
}

function getWorkingDaysInMonth(year: number, monthIndex: number): Date[] {
  const daysInMonth = new Date(year, monthIndex + 1, 0).getDate();
  const result: Date[] = [];
  for (let day = 1; day <= daysInMonth; day++) {
    const d = new Date(year, monthIndex, day);
    if (isWorkingDay(d)) {
      result.push(d);
    }
  }
  return result;
}

function addMonthsClamped(date: Date, months: number): Date {
  const targetYear = date.getFullYear();
  const targetMonth = date.getMonth() + months;
  const normalized = new Date(targetYear, targetMonth, 1);
  const maxDay = new Date(normalized.getFullYear(), normalized.getMonth() + 1, 0).getDate();
  return new Date(
    normalized.getFullYear(),
    normalized.getMonth(),
    Math.min(date.getDate(), maxDay),
  );
}

export function computeNextDueDate(currentDueDate: string, rule: RecurrenceRule): string | null {
  const start = parseIsoDate(currentDueDate);
  if (!start) return null;

  const interval = Math.max(1, Math.floor(rule.interval || 1));
  const offset = Math.max(1, Math.floor(rule.offset ?? 1));

  switch (rule.pattern) {
    case RecurrencePattern.Daily: {
      const next = new Date(start);
      next.setDate(next.getDate() + interval);
      return toIsoDate(next);
    }
    case RecurrencePattern.WorkingDays: {
      const next = new Date(start);
      let remaining = interval;
      while (remaining > 0) {
        next.setDate(next.getDate() + 1);
        if (isWorkingDay(next)) {
          remaining--;
        }
      }
      return toIsoDate(next);
    }
    case RecurrencePattern.Weekly: {
      const next = new Date(start);
      next.setDate(next.getDate() + 7 * interval);
      return toIsoDate(next);
    }
    case RecurrencePattern.Monthly:
      return toIsoDate(addMonthsClamped(start, interval));
    case RecurrencePattern.MonthlyWorkingDayFromStart: {
      const target = new Date(start.getFullYear(), start.getMonth() + interval, 1);
      const workingDays = getWorkingDaysInMonth(target.getFullYear(), target.getMonth());
      const idx = Math.min(offset - 1, workingDays.length - 1);
      return toIsoDate(workingDays[idx]);
    }
    case RecurrencePattern.MonthlyWorkingDayBeforeEnd: {
      const target = new Date(start.getFullYear(), start.getMonth() + interval, 1);
      const workingDays = getWorkingDaysInMonth(target.getFullYear(), target.getMonth());
      const idx = Math.max(0, workingDays.length - offset);
      return toIsoDate(workingDays[idx]);
    }
    case RecurrencePattern.Yearly:
      return toIsoDate(addMonthsClamped(start, 12 * interval));
    default:
      return null;
  }
}

function formatOrdinal(n: number): string {
  const mod100 = n % 100;
  if (mod100 >= 11 && mod100 <= 13) return `${n}th`;
  switch (n % 10) {
    case 1:
      return `${n}st`;
    case 2:
      return `${n}nd`;
    case 3:
      return `${n}rd`;
    default:
      return `${n}th`;
  }
}

export function formatRecurrenceSummary(rule: RecurrenceRule): string {
  const interval = Math.max(1, rule.interval || 1);
  const offset = Math.max(1, rule.offset ?? 1);

  switch (rule.pattern) {
    case RecurrencePattern.Daily:
      return interval === 1 ? 'Every day' : `Every ${interval} days`;
    case RecurrencePattern.WorkingDays:
      return interval === 1 ? 'Every working day' : `Every ${interval} working days`;
    case RecurrencePattern.Weekly:
      return interval === 1 ? 'Every week' : `Every ${interval} weeks`;
    case RecurrencePattern.Monthly:
      return interval === 1 ? 'Every month' : `Every ${interval} months`;
    case RecurrencePattern.MonthlyWorkingDayFromStart: {
      const base = `${formatOrdinal(offset)} working day of the month`;
      return interval === 1 ? base : `${base} (every ${interval} months)`;
    }
    case RecurrencePattern.MonthlyWorkingDayBeforeEnd: {
      const base =
        offset === 1
          ? 'Last working day of the month'
          : `${offset} working days before end of month`;
      return interval === 1 ? base : `${base} (every ${interval} months)`;
    }
    case RecurrencePattern.Yearly:
      return interval === 1 ? 'Every year' : `Every ${interval} years`;
    default:
      return '';
  }
}
