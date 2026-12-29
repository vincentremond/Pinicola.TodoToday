import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { TodoItem, TodoItemStatus } from '../../models/chart.model';
import { ACTION_ICONS, STATUS_ICONS } from '../../constants/icons.constants';
import { TaskMarkdownComponent } from '../task-markdown/task-markdown';
import { formatRecurrenceSummary } from '../../utils/recurrence.utils';

@Component({
  selector: 'app-todo-item',
  standalone: true,
  imports: [FormsModule, TaskMarkdownComponent],
  templateUrl: './todo-item.html',
  styleUrl: './todo-item.scss',
})
export class TodoItemComponent {
  readonly TodoItemStatus = TodoItemStatus;
  readonly ACTION_ICONS = ACTION_ICONS;
  readonly STATUS_ICONS = STATUS_ICONS;

  @Input({ required: true }) item!: TodoItem;
  @Input() accentColor = '#3b82f6';
  @Input() isReadOnly = false;
  @Input() isInbox = false;
  @Input() isSelected = false;
  @Output() selectItem = new EventEmitter<void>();
  @Output() updateStatus = new EventEmitter<TodoItemStatus>();
  @Output() updateTitle = new EventEmitter<string>();
  @Output() toggleStarted = new EventEmitter<void>();
  @Output() deleteItem = new EventEmitter<void>();
  @Output() moveToBottom = new EventEmitter<void>();

  isEditing = false;
  isDeleting = false;
  editTitle = '';
  showActions = false;

  get statusIcon(): string {
    const status = (this.item?.status || '').toString().toLowerCase();
    switch (status) {
      case 'done':
        return STATUS_ICONS.DONE;
      case 'cancelled':
        return STATUS_ICONS.CANCELLED;
      case 'postponed':
        return STATUS_ICONS.POSTPONED;
      case 'active':
      default:
        return '';
    }
  }

  get statusClass(): string {
    return `status-${(this.item?.status || '').toString().toLowerCase()}`;
  }

  get isDone(): boolean {
    return (this.item?.status || '').toString().toLowerCase() === 'done';
  }

  get isPostponed(): boolean {
    return (this.item?.status || '').toString().toLowerCase() === 'postponed';
  }

  get isCancelled(): boolean {
    return (this.item?.status || '').toString().toLowerCase() === 'cancelled';
  }

  get isActive(): boolean {
    return (this.item?.status || '').toString().toLowerCase() === 'active';
  }

  get hasDescription(): boolean {
    return !!(this.item?.description && this.item.description.trim().length > 0);
  }

  get dueDateLabel(): string {
    const dueDateStr = this.item?.dueDate?.date;
    if (!dueDateStr) return '';
    const parts = dueDateStr.split('-').map(Number);
    if (parts.length !== 3 || parts.some(isNaN)) return dueDateStr;
    const date = new Date(parts[0], parts[1] - 1, parts[2]);
    return date.toLocaleDateString(undefined, { month: 'short', day: 'numeric' });
  }

  get dueDateClass(): string {
    const dueDateStr = this.item?.dueDate?.date;
    if (!dueDateStr || !this.isActive) return '';
    const now = new Date();
    const today = `${now.getFullYear()}-${String(now.getMonth() + 1).padStart(2, '0')}-${String(now.getDate()).padStart(2, '0')}`;
    if (dueDateStr < today) return 'due-overdue';
    if (dueDateStr === today) return 'due-today';
    return '';
  }

  get recurrenceSummary(): string {
    const recurrence = this.item?.dueDate?.recurrence;
    if (!recurrence) return '';
    return formatRecurrenceSummary(recurrence);
  }

  onCardClick(event: MouseEvent): void {
    if (this.isEditing) return;
    const target = event.target as HTMLElement | null;
    if (target?.closest('button, input, a')) {
      return;
    }
    this.selectItem.emit();
  }

  startEdit(): void {
    if (this.isInbox) return;
    this.isEditing = true;
    this.editTitle = this.item.title;
  }

  confirmEdit(): void {
    const title = this.editTitle.trim();
    if (title && title !== this.item.title) {
      this.updateTitle.emit(title);
    }
    this.isEditing = false;
  }

  cancelEdit(): void {
    this.isEditing = false;
  }

  startDelete(): void {
    this.isDeleting = true;
  }

  confirmDelete(): void {
    this.deleteItem.emit();
    this.isDeleting = false;
  }

  cancelDelete(): void {
    this.isDeleting = false;
  }

  onKeydown(event: KeyboardEvent): void {
    if (event.key === 'Enter') this.confirmEdit();
    if (event.key === 'Escape') this.cancelEdit();
  }

  toggleStatus(targetStatus: TodoItemStatus): void {
    const currentStatus = (this.item?.status || '').toString().toLowerCase();
    const targetStatusLower = targetStatus.toLowerCase();

    if (currentStatus === targetStatusLower) {
      this.updateStatus.emit(TodoItemStatus.Active);
    } else {
      this.updateStatus.emit(targetStatus);
    }
  }
}
