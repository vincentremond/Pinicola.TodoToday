import { Component, ElementRef, EventEmitter, Input, Output, ViewChild } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CdkDragDrop, DragDropModule } from '@angular/cdk/drag-drop';
import { TodoItem, TodoItemStatus, QuadrantConfig } from '../../models/chart.model';
import { TodoItemComponent } from '../todo-item/todo-item';

@Component({
  selector: 'app-quadrant',
  standalone: true,
  imports: [FormsModule, DragDropModule, TodoItemComponent],
  templateUrl: './quadrant.html',
  styleUrl: './quadrant.scss',
})
export class Quadrant {
  @Input({ required: true }) config!: QuadrantConfig;
  @Input() items: TodoItem[] = [];
  @Input() connectedDropLists: string[] = [];
  @Input() isAdding = false;
  @Output() isAddingChange = new EventEmitter<boolean>();
  @Output() navigateTab = new EventEmitter<{ forward: boolean }>();
  @Output() dropped = new EventEmitter<CdkDragDrop<TodoItem[]>>();
  @Output() addItem = new EventEmitter<string>();
  @Output() updateItemStatus = new EventEmitter<{ itemId: string; status: TodoItemStatus }>();
  @Output() updateItemTitle = new EventEmitter<{ itemId: string; title: string }>();
  @Output() deleteItem = new EventEmitter<string>();

  @ViewChild('addInput') set addInput(element: ElementRef<HTMLInputElement> | undefined) {
    if (element) {
      setTimeout(() => element.nativeElement.focus(), 0);
    }
  }

  newItemTitle = '';

  get dropListId(): string {
    return `quadrant-${this.config.key}`;
  }

  startAdd(): void {
    this.isAdding = true;
    this.isAddingChange.emit(true);
    this.newItemTitle = '';
  }

  confirmAdd(): void {
    const title = this.newItemTitle.trim();
    if (title) {
      this.addItem.emit(title);
    }
    this.isAdding = false;
    this.isAddingChange.emit(false);
    this.newItemTitle = '';
  }

  cancelAdd(): void {
    this.isAdding = false;
    this.isAddingChange.emit(false);
    this.newItemTitle = '';
  }

  onKeydown(event: KeyboardEvent): void {
    if (event.key === 'Tab') {
      event.preventDefault();
      const title = this.newItemTitle.trim();
      if (title) {
        this.addItem.emit(title);
      }
      this.isAdding = false;
      this.isAddingChange.emit(false);
      this.newItemTitle = '';
      this.navigateTab.emit({ forward: !event.shiftKey });
    } else if (event.key === 'Enter') {
      event.preventDefault();
      const title = this.newItemTitle.trim();
      if (title) {
        this.addItem.emit(title);
        this.newItemTitle = '';
        // Keep adding mode open for rapid entry
      }
    } else if (event.key === 'Escape') {
      this.cancelAdd();
    }
  }

  onDrop(event: CdkDragDrop<TodoItem[]>): void {
    this.dropped.emit(event);
  }

  onUpdateStatus(itemId: string, status: TodoItemStatus): void {
    this.updateItemStatus.emit({ itemId, status });
  }

  onUpdateTitle(itemId: string, title: string): void {
    this.updateItemTitle.emit({ itemId, title });
  }

  onDeleteItem(itemId: string): void {
    this.deleteItem.emit(itemId);
  }
}
