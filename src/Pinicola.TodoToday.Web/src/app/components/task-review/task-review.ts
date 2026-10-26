import {
  ChangeDetectorRef,
  Component,
  EventEmitter,
  HostListener,
  Input,
  Output,
} from '@angular/core';
import {
  QuadrantConfig,
  QUADRANT_CONFIGS,
  QuadrantKey,
  TodoItem,
  TodoItemStatus,
} from '../../models/chart.model';
import { ACTION_ICONS, STATUS_ICONS } from '../../constants/icons.constants';

export type ReviewDecision = 'postpone' | 'cancel' | 'complete' | 'skip';

export interface ReviewQueueItem {
  item: TodoItem;
  quadrantKey: QuadrantKey;
  quadrantConfig: QuadrantConfig;
}

@Component({
  selector: 'app-task-review',
  standalone: true,
  imports: [],
  templateUrl: './task-review.html',
  styleUrl: './task-review.scss',
})
export class TaskReview {
  readonly ACTION_ICONS = ACTION_ICONS;
  readonly STATUS_ICONS = STATUS_ICONS;
  readonly QUADRANT_CONFIGS = QUADRANT_CONFIGS;

  @Input({ required: true }) items: ReviewQueueItem[] = [];
  @Input() chartName = '';
  @Output() decisionMade = new EventEmitter<{
    itemId: string;
    decision: ReviewDecision;
    status?: TodoItemStatus;
  }>();
  @Output() closeReview = new EventEmitter<void>();

  currentIndex = 0;
  animatingDecision: ReviewDecision | null = null;
  animationDurationMs = 320;

  stats = {
    completed: 0,
    postponed: 0,
    cancelled: 0,
    skipped: 0,
  };

  private animationTimeoutId: ReturnType<typeof setTimeout> | null = null;

  constructor(private cdr: ChangeDetectorRef) {}

  get currentEntry(): ReviewQueueItem | null {
    if (this.currentIndex >= 0 && this.currentIndex < this.items.length) {
      return this.items[this.currentIndex];
    }
    return null;
  }

  get nextEntry(): ReviewQueueItem | null {
    if (this.currentIndex + 1 < this.items.length) {
      return this.items[this.currentIndex + 1];
    }
    return null;
  }

  get isFinished(): boolean {
    return this.items.length === 0 || this.currentIndex >= this.items.length;
  }

  get progressPercent(): number {
    if (this.items.length === 0) return 100;
    return Math.round((this.currentIndex / this.items.length) * 100);
  }

  @HostListener('window:keydown', ['$event'])
  onKeydown(event: KeyboardEvent): void {
    if (event.key === 'Escape') {
      event.preventDefault();
      event.stopPropagation();
      this.onClose();
      return;
    }

    if (this.isFinished || this.animatingDecision) {
      return;
    }

    switch (event.key) {
      case 'ArrowRight':
        event.preventDefault();
        this.makeDecision('postpone');
        break;
      case 'ArrowLeft':
        event.preventDefault();
        this.makeDecision('cancel');
        break;
      case 'ArrowUp':
        event.preventDefault();
        this.makeDecision('complete');
        break;
      case 'ArrowDown':
        event.preventDefault();
        this.makeDecision('skip');
        break;
    }
  }

  makeDecision(decision: ReviewDecision): void {
    const entry = this.currentEntry;
    if (!entry || this.animatingDecision) {
      return;
    }

    this.animatingDecision = decision;

    let status: TodoItemStatus | undefined;
    switch (decision) {
      case 'complete':
        status = TodoItemStatus.Done;
        this.stats.completed++;
        break;
      case 'postpone':
        status = TodoItemStatus.Postponed;
        this.stats.postponed++;
        break;
      case 'cancel':
        status = TodoItemStatus.Cancelled;
        this.stats.cancelled++;
        break;
      case 'skip':
        this.stats.skipped++;
        break;
    }

    this.decisionMade.emit({
      itemId: entry.item.id,
      decision,
      status,
    });
    this.cdr.detectChanges();

    this.animationTimeoutId = setTimeout(() => {
      this.animatingDecision = null;
      this.currentIndex++;
      this.animationTimeoutId = null;
      this.cdr.detectChanges();
    }, this.animationDurationMs);
  }

  onClose(): void {
    if (this.animationTimeoutId) {
      clearTimeout(this.animationTimeoutId);
      this.animationTimeoutId = null;
    }
    this.closeReview.emit();
  }
}
