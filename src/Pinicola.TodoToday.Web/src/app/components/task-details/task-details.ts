import { Component, EventEmitter, Input, OnChanges, Output, SimpleChanges } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { QuadrantConfig, TodoItem } from '../../models/chart.model';
import { ACTION_ICONS } from '../../constants/icons.constants';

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

  @Input({ required: true }) item!: TodoItem;
  @Input({ required: true }) quadrantConfig!: QuadrantConfig;
  @Input() isReadOnly = false;
  @Input() layoutMode: 'grid' | 'vertical' = 'grid';

  @Output() closeDetails = new EventEmitter<void>();
  @Output() updateTitle = new EventEmitter<string>();
  @Output() updateDescription = new EventEmitter<string>();
  @Output() updateDueDate = new EventEmitter<string | null>();

  editTitle = '';
  editDescription = '';
  editDueDate = '';

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['item'] && this.item) {
      this.editTitle = this.item.title ?? '';
      this.editDescription = this.item.description ?? '';
      this.editDueDate = this.item.dueDate ?? '';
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
    const normalized = value ? value : null;
    const current = this.item.dueDate ?? null;
    this.editDueDate = value;
    if (normalized !== current) {
      this.updateDueDate.emit(normalized);
    }
  }

  clearDueDate(): void {
    if (this.isReadOnly) return;
    this.editDueDate = '';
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
