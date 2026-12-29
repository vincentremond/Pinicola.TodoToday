import { Component, EventEmitter, Input, OnChanges, Output, SimpleChanges } from '@angular/core';
import { FormsModule } from '@angular/forms';
import {
  DueDate,
  QuadrantConfig,
  RecurrencePattern,
  RecurrenceRule,
  TodoItem,
} from '../../models/chart.model';
import { ACTION_ICONS } from '../../constants/icons.constants';
import { computeNextDueDate } from '../../utils/recurrence.utils';

@Component({
  selector: 'app-task-details',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './task-details.html',
  styleUrl: './task-details.scss',
  host: {
    '[class.layout-vertical]': 'layoutMode === "vertical"',
    '[class.layout-grid]': 'layoutMode === "grid"',
  },
})
export class TaskDetailsComponent implements OnChanges {
  readonly ACTION_ICONS = ACTION_ICONS;
  readonly RecurrencePattern = RecurrencePattern;

  @Input({ required: true }) item!: TodoItem;
  @Input({ required: true }) quadrantConfig!: QuadrantConfig;
  @Input() isReadOnly = false;
  @Input() layoutMode: 'grid' | 'vertical' = 'grid';

  @Output() closeDetails = new EventEmitter<void>();
  @Output() updateTitle = new EventEmitter<string>();
  @Output() updateDescription = new EventEmitter<string>();
  @Output() updateDueDate = new EventEmitter<DueDate | null>();

  editTitle = '';
  editDescription = '';
  editDueDate = '';
  editPattern: RecurrencePattern | '' = '';
  editInterval = 1;
  editOffset = 1;

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['item'] && this.item) {
      this.editTitle = this.item.title ?? '';
      this.editDescription = this.item.description ?? '';
      this.editDueDate = this.item.dueDate?.date ?? '';
      this.editPattern = this.item.dueDate?.recurrence?.pattern ?? '';
      this.editInterval = this.item.dueDate?.recurrence?.interval ?? 1;
      this.editOffset = this.item.dueDate?.recurrence?.offset ?? 1;
    }
  }

  get dueDateState(): 'overdue' | 'today' | 'upcoming' | null {
    if (!this.editDueDate) return null;
    const today = this.getTodayIsoDate();
    if (this.editDueDate < today) return 'overdue';
    if (this.editDueDate === today) return 'today';
    return 'upcoming';
  }

  get dueDateStateLabel(): string {
    switch (this.dueDateState) {
      case 'overdue':
        return 'Overdue';
      case 'today':
        return 'Due today';
      case 'upcoming':
        return 'Scheduled';
      default:
        return '';
    }
  }

  saveTitle(): void {
    if (this.isReadOnly) return;
    const trimmed = this.editTitle.trim();
    if (!trimmed) {
      this.editTitle = this.item.title;
      return;
    }
    if (trimmed !== this.item.title) {
      this.updateTitle.emit(trimmed);
    }
  }

  onTitleKeydown(event: KeyboardEvent): void {
    if (event.key === 'Enter') {
      event.preventDefault();
      this.saveTitle();
      (event.target as HTMLInputElement)?.blur();
    } else if (event.key === 'Escape') {
      this.editTitle = this.item.title;
      (event.target as HTMLInputElement)?.blur();
    }
  }

  saveDescription(): void {
    if (this.isReadOnly) return;
    const current = this.item.description ?? '';
    if (this.editDescription !== current) {
      this.updateDescription.emit(this.editDescription);
    }
  }

  onDescriptionKeydown(event: KeyboardEvent): void {
    if (event.key === 'Enter' && (event.ctrlKey || event.metaKey)) {
      event.preventDefault();
      this.saveDescription();
      (event.target as HTMLTextAreaElement)?.blur();
    }
  }

  onDueDateChange(value: string): void {
    if (this.isReadOnly) return;
    this.editDueDate = value;
    if (!value) {
      this.editPattern = '';
      if (this.item.dueDate !== null) {
        this.updateDueDate.emit(null);
      }
      return;
    }
    this.emitCurrentDueDate();
  }

  get usesOffset(): boolean {
    return (
      this.editPattern === RecurrencePattern.MonthlyWorkingDayFromStart ||
      this.editPattern === RecurrencePattern.MonthlyWorkingDayBeforeEnd
    );
  }

  get intervalUnitLabel(): string {
    const singular = this.editInterval === 1;
    switch (this.editPattern) {
      case RecurrencePattern.Daily:
        return singular ? 'day' : 'days';
      case RecurrencePattern.WorkingDays:
        return singular ? 'working day' : 'working days';
      case RecurrencePattern.Weekly:
        return singular ? 'week' : 'weeks';
      case RecurrencePattern.Monthly:
      case RecurrencePattern.MonthlyWorkingDayFromStart:
      case RecurrencePattern.MonthlyWorkingDayBeforeEnd:
        return singular ? 'month' : 'months';
      case RecurrencePattern.Yearly:
        return singular ? 'year' : 'years';
      default:
        return '';
    }
  }

  get nextOccurrencePreview(): string | null {
    if (!this.editDueDate || !this.editPattern) return null;
    return computeNextDueDate(this.editDueDate, {
      pattern: this.editPattern,
      interval: Math.max(1, this.editInterval || 1),
      offset: this.usesOffset ? Math.max(1, this.editOffset || 1) : null,
    });
  }

  onRecurrencePatternChange(pattern: RecurrencePattern | ''): void {
    if (this.isReadOnly || !this.editDueDate) return;
    this.editPattern = pattern;
    if (!pattern) {
      this.emitCurrentDueDate();
      return;
    }
    this.editInterval = Math.max(1, this.editInterval || 1);
    if (this.usesOffset) {
      this.editOffset = Math.max(1, this.editOffset || 1);
    }
    this.emitCurrentDueDate();
  }

  onRecurrenceDetailChange(): void {
    if (this.isReadOnly || !this.editDueDate || !this.editPattern) return;
    this.editInterval = Math.max(1, Math.floor(this.editInterval || 1));
    if (this.usesOffset) {
      this.editOffset = Math.max(1, Math.floor(this.editOffset || 1));
    }
    this.emitCurrentDueDate();
  }

  private buildCurrentRecurrence(): RecurrenceRule | null {
    if (!this.editPattern) return null;
    return {
      pattern: this.editPattern,
      interval: Math.max(1, Math.floor(this.editInterval || 1)),
      offset: this.usesOffset ? Math.max(1, Math.floor(this.editOffset || 1)) : null,
    };
  }

  private emitCurrentDueDate(): void {
    if (!this.editDueDate) {
      this.updateDueDate.emit(null);
      return;
    }
    this.updateDueDate.emit({
      date: this.editDueDate,
      recurrence: this.buildCurrentRecurrence(),
    });
  }

  clearDueDate(): void {
    if (this.isReadOnly) return;
    this.editDueDate = '';
    this.editPattern = '';
    if (this.item.dueDate !== null) {
      this.updateDueDate.emit(null);
    }
  }

  onClose(): void {
    this.saveTitle();
    this.saveDescription();
    this.closeDetails.emit();
  }

  private getTodayIsoDate(): string {
    const now = new Date();
    const year = now.getFullYear();
    const month = String(now.getMonth() + 1).padStart(2, '0');
    const day = String(now.getDate()).padStart(2, '0');
    return `${year}-${month}-${day}`;
  }
}
