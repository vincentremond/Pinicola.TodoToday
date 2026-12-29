import {
  Component,
  ElementRef,
  EventEmitter,
  Input,
  OnChanges,
  Output,
  SimpleChanges,
  ViewChild,
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CdkDragDrop, DragDropModule } from '@angular/cdk/drag-drop';
import { TodoItem, TodoItemStatus, QuadrantConfig, QuadrantType } from '../../models/chart.model';
import { TodoItemComponent } from '../todo-item/todo-item';
import { ACTION_ICONS } from '../../constants/icons.constants';

@Component({
  selector: 'app-quadrant',
  standalone: true,
  imports: [FormsModule, DragDropModule, TodoItemComponent],
  templateUrl: './quadrant.html',
  styleUrl: './quadrant.scss',
  host: {
    '[class.is-folded]': 'isFolded',
    '[class.is-inbox]': 'isInbox',
    '[class.layout-vertical]': 'layoutMode === "vertical"',
    '[class.layout-grid]': 'layoutMode === "grid"',
  },
})
export class Quadrant implements OnChanges {
  readonly ACTION_ICONS = ACTION_ICONS;
  @Input({ required: true }) config!: QuadrantConfig;
  @Input() items: TodoItem[] = [];
  @Input() connectedDropLists: string[] = [];
  @Input() isAdding = false;
  @Input() searchQuery = '';
  @Input() filterActiveOnly = false;
  @Input() isReadOnly = false;
  @Input() isFolded = false;
  @Input() layoutMode: 'grid' | 'vertical' = 'grid';
  @Input() selectedItemId: string | null = null;
  @Output() isAddingChange = new EventEmitter<boolean>();
  @Output() navigateTab = new EventEmitter<{ forward: boolean }>();
  @Output() dropped = new EventEmitter<CdkDragDrop<TodoItem[]>>();
  @Output() addItem = new EventEmitter<string>();
  @Output() selectItem = new EventEmitter<TodoItem>();
  @Output() updateItemStatus = new EventEmitter<{ itemId: string; status: TodoItemStatus }>();
  @Output() updateItemStarted = new EventEmitter<{ itemId: string; isStarted: boolean }>();
  @Output() updateItemTitle = new EventEmitter<{ itemId: string; title: string }>();
  @Output() deleteItem = new EventEmitter<string>();
  @Output() moveItemToBottom = new EventEmitter<TodoItem>();
  @Output() toggleFold = new EventEmitter<void>();
  @Output() sortQuadrant = new EventEmitter<void>();

  @ViewChild('quadrantBody') quadrantBodyContainer?: ElementRef<HTMLDivElement>;

  @ViewChild('addInput') set addInput(element: ElementRef<HTMLInputElement> | undefined) {
    if (element) {
      setTimeout(() => {
        element.nativeElement.focus();
        this.scrollToBottom();
      }, 0);
    }
  }

  newItemTitle = '';
  private previousItemCount = 0;
  private justAdded = false;

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['isAdding'] && !this.isAdding) {
      this.newItemTitle = '';
    }
    if (changes['items']) {
      const currentCount = this.items?.length ?? 0;
      if (currentCount > this.previousItemCount && (this.isAdding || this.justAdded)) {
        this.scrollToBottom();
        this.justAdded = false;
      }
      this.previousItemCount = currentCount;
    }
  }

  scrollToBottom(): void {
    setTimeout(() => {
      if (this.quadrantBodyContainer?.nativeElement) {
        const el = this.quadrantBodyContainer.nativeElement;
        el.scrollTop = el.scrollHeight;
      }
    }, 0);
  }

  get dropListId(): string {
    return `quadrant-${this.config.key}`;
  }

  get isInbox(): boolean {
    return this.config?.key === QuadrantType.Inbox;
  }

  get filteredItems(): TodoItem[] {
    const results = this.items || [];
    if (this.searchQuery) {
      const lowerQuery = this.searchQuery.toLowerCase();
      return results.filter(
        (item) =>
          item.title.toLowerCase().includes(lowerQuery) ||
          (item.description || '').toLowerCase().includes(lowerQuery),
      );
    }
    if (this.filterActiveOnly) {
      return results.filter((item) => (item.status || '').toString().toLowerCase() === 'active');
    }
    return results;
  }

  get activeCount(): number {
    return (this.items || []).filter(
      (item) => (item.status || '').toString().toLowerCase() === 'active',
    ).length;
  }

  get completedCount(): number {
    return (this.items || []).filter(
      (item) => (item.status || '').toString().toLowerCase() !== 'active',
    ).length;
  }

  get totalCount(): number {
    return this.items?.length ?? 0;
  }

  get itemCountDisplay(): string {
    if (this.isInbox) {
      return `${this.totalCount}`;
    }
    return `${this.completedCount}/${this.totalCount}`;
  }

  onToggleFold(): void {
    this.toggleFold.emit();
  }

  onSortQuadrant(event?: Event): void {
    event?.stopPropagation();
    this.sortQuadrant.emit();
  }

  startAdd(event?: Event): void {
    event?.stopPropagation();
    this.isAdding = true;
    this.isAddingChange.emit(true);
    this.newItemTitle = '';
    this.scrollToBottom();
  }

  confirmAdd(): void {
    const title = this.newItemTitle.trim();
    if (title) {
      this.addItem.emit(title);
      this.justAdded = true;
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
    if (event.key === 'Tab' && !event.altKey && !event.ctrlKey && !event.metaKey) {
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
        this.justAdded = true;
        this.newItemTitle = '';
        this.scrollToBottom();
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

  onToggleStarted(item: TodoItem): void {
    this.updateItemStarted.emit({ itemId: item.id, isStarted: !item.isStarted });
  }

  onUpdateTitle(itemId: string, title: string): void {
    this.updateItemTitle.emit({ itemId, title });
  }

  onDeleteItem(itemId: string): void {
    this.deleteItem.emit(itemId);
  }

  onMoveItemToBottom(item: TodoItem): void {
    this.moveItemToBottom.emit(item);
  }

  onSelectItem(item: TodoItem): void {
    this.selectItem.emit(item);
  }
}
