import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { TodoItem, TodoItemStatus } from '../../models/chart.model';

@Component({
  selector: 'app-todo-item',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './todo-item.html',
  styleUrl: './todo-item.scss',
})
export class TodoItemComponent {
  readonly TodoItemStatus = TodoItemStatus;

  @Input({ required: true }) item!: TodoItem;
  @Input() accentColor = '#a78bfa';
  @Output() updateStatus = new EventEmitter<TodoItemStatus>();
  @Output() updateTitle = new EventEmitter<string>();
  @Output() deleteItem = new EventEmitter<void>();

  isEditing = false;
  isDeleting = false;
  editTitle = '';
  showActions = false;

  get statusIcon(): string {
    switch (this.item.status) {
      case TodoItemStatus.Done: return '✓';
      case TodoItemStatus.Cancelled: return '✕';
      case TodoItemStatus.Postponed: return '⏭';
      default: return '';
    }
  }

  get statusClass(): string {
    return `status-${this.item.status.toLowerCase()}`;
  }

  startEdit(): void {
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

  toggleStatus(status: TodoItemStatus): void {
    // If already that status, revert to Active
    if (this.item.status === status) {
      this.updateStatus.emit(TodoItemStatus.Active);
    } else {
      this.updateStatus.emit(status);
    }
  }
}
