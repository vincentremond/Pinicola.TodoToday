import { Component, Input, Output, EventEmitter } from '@angular/core';
import { NgTemplateOutlet } from '@angular/common';
import {
  CdkDragDrop,
  DragDropModule,
  moveItemInArray,
  transferArrayItem,
} from '@angular/cdk/drag-drop';
import {
  Chart,
  DueDate,
  TodoItem,
  TodoItemStatus,
  QuadrantConfig,
  QuadrantKey,
  QuadrantType,
  QUADRANT_CONFIGS,
  ReorderRequest,
} from '../../models/chart.model';
import { Quadrant } from '../quadrant/quadrant';
import { TaskDetailsComponent } from '../task-details/task-details';

@Component({
  selector: 'app-eisenhower-board',
  standalone: true,
  imports: [DragDropModule, Quadrant, TaskDetailsComponent, NgTemplateOutlet],
  templateUrl: './eisenhower-board.html',
  styleUrl: './eisenhower-board.scss',
})
export class EisenhowerBoard {
  @Input({ required: true }) chart!: Chart;
  @Input() layoutMode: 'grid' | 'vertical' = 'grid';
  @Input() searchQuery = '';
  @Input() filterActiveOnly = false;
  @Input() isReadOnly = false;
  @Input() selectedItemId: string | null = null;
  @Output() selectItem = new EventEmitter<string | null>();
  @Output() addItem = new EventEmitter<{ quadrant: QuadrantKey; title: string }>();
  @Output() updateItemStatus = new EventEmitter<{ itemId: string; status: TodoItemStatus }>();
  @Output() updateItemStarted = new EventEmitter<{ itemId: string; isStarted: boolean }>();
  @Output() updateItemTitle = new EventEmitter<{ itemId: string; title: string }>();
  @Output() updateItemDescription = new EventEmitter<{ itemId: string; description: string }>();
  @Output() updateItemDueDate = new EventEmitter<{ itemId: string; dueDate: DueDate | null }>();
  @Output() deleteItem = new EventEmitter<string>();
  @Output() reorder = new EventEmitter<ReorderRequest>();
  @Output() sortQuadrant = new EventEmitter<QuadrantKey>();

  readonly quadrantConfigs = QUADRANT_CONFIGS;
  activeAddingQuadrant: QuadrantKey | null = null;

  foldedQuadrants: Record<QuadrantKey, boolean> = {
    [QuadrantType.UrgentImportant]: false,
    [QuadrantType.ImportantNotUrgent]: false,
    [QuadrantType.UrgentNotImportant]: false,
    [QuadrantType.NotUrgentNotImportant]: false,
    [QuadrantType.Inbox]: false,
  };

  isFolded(key: QuadrantKey): boolean {
    if (this.searchQuery) return false;
    return !!this.foldedQuadrants[key];
  }

  onToggleFold(key: QuadrantKey): void {
    this.foldedQuadrants[key] = !this.foldedQuadrants[key];
  }

  getItems(key: QuadrantKey): TodoItem[] {
    return this.chart?.quadrants?.[key] ?? [];
  }

  getConnectedLists(key: QuadrantKey): string[] {
    return this.quadrantConfigs.filter((c) => c.key !== key).map((c) => `quadrant-${c.key}`);
  }

  onIsAddingChange(key: QuadrantKey, isAdding: boolean): void {
    if (isAdding) {
      this.activeAddingQuadrant = key;
    } else if (this.activeAddingQuadrant === key) {
      this.activeAddingQuadrant = null;
    }
  }

  onNavigateTab(currentKey: QuadrantKey, event: { forward: boolean }): void {
    const currentIndex = this.quadrantConfigs.findIndex((c) => c.key === currentKey);
    if (currentIndex === -1) return;

    const delta = event.forward ? 1 : -1;
    const nextIndex =
      (currentIndex + delta + this.quadrantConfigs.length) % this.quadrantConfigs.length;
    const nextKey = this.quadrantConfigs[nextIndex].key;
    if (this.isFolded(nextKey)) {
      this.foldedQuadrants[nextKey] = false;
    }
    this.activeAddingQuadrant = nextKey;
  }

  onDrop(event: CdkDragDrop<TodoItem[]>): void {
    if (event.previousContainer === event.container) {
      if (event.container.id === `quadrant-${QuadrantType.Inbox}`) {
        return;
      }
      moveItemInArray(event.container.data, event.previousIndex, event.currentIndex);
    } else {
      transferArrayItem(
        event.previousContainer.data,
        event.container.data,
        event.previousIndex,
        event.currentIndex,
      );
    }

    // Emit the full reorder state to persist
    if (!this.chart?.quadrants) return;
    this.reorder.emit({
      urgentImportant: (this.chart.quadrants.urgentImportant ?? []).map((i) => i.id),
      importantNotUrgent: (this.chart.quadrants.importantNotUrgent ?? []).map((i) => i.id),
      urgentNotImportant: (this.chart.quadrants.urgentNotImportant ?? []).map((i) => i.id),
      notUrgentNotImportant: (this.chart.quadrants.notUrgentNotImportant ?? []).map((i) => i.id),
      inbox: (this.chart.quadrants.inbox ?? []).map((i) => i.id),
    });
  }

  onAddItem(quadrant: QuadrantKey, title: string): void {
    this.addItem.emit({ quadrant, title });
  }

  onUpdateItemStatus(itemId: string, status: TodoItemStatus): void {
    this.updateItemStatus.emit({ itemId, status });
  }

  onUpdateItemStarted(itemId: string, isStarted: boolean): void {
    this.updateItemStarted.emit({ itemId, isStarted });
  }

  get selectedItemContext(): { item: TodoItem; config: QuadrantConfig } | null {
    if (!this.selectedItemId || !this.chart?.quadrants) return null;
    for (const config of this.quadrantConfigs) {
      const items = this.chart.quadrants[config.key] ?? [];
      const found = items.find((i) => i.id === this.selectedItemId);
      if (found) {
        return { item: found, config };
      }
    }
    return null;
  }

  onSelectItem(item: TodoItem): void {
    this.selectItem.emit(item.id);
  }

  onCloseDetails(): void {
    this.selectItem.emit(null);
  }

  onUpdateItemTitle(itemId: string, title: string): void {
    this.updateItemTitle.emit({ itemId, title });
  }

  onUpdateItemDescription(itemId: string, description: string): void {
    this.updateItemDescription.emit({ itemId, description });
  }

  onUpdateItemDueDate(itemId: string, dueDate: DueDate | null): void {
    this.updateItemDueDate.emit({ itemId, dueDate });
  }

  onDeleteItem(itemId: string): void {
    this.deleteItem.emit(itemId);
  }

  onSortQuadrant(quadrantKey: QuadrantKey): void {
    this.sortQuadrant.emit(quadrantKey);
  }

  onMoveItemToBottom(quadrantKey: QuadrantKey, item: TodoItem): void {
    if (quadrantKey === QuadrantType.Inbox) return;
    const list = this.chart?.quadrants?.[quadrantKey];
    if (!list) return;

    const currentIndex = list.findIndex((i) => i.id === item.id);
    if (currentIndex > -1 && currentIndex < list.length - 1) {
      moveItemInArray(list, currentIndex, list.length - 1);

      this.reorder.emit({
        urgentImportant: (this.chart.quadrants.urgentImportant ?? []).map((i) => i.id),
        importantNotUrgent: (this.chart.quadrants.importantNotUrgent ?? []).map((i) => i.id),
        urgentNotImportant: (this.chart.quadrants.urgentNotImportant ?? []).map((i) => i.id),
        notUrgentNotImportant: (this.chart.quadrants.notUrgentNotImportant ?? []).map((i) => i.id),
        inbox: (this.chart.quadrants.inbox ?? []).map((i) => i.id),
      });
    }
  }
}
