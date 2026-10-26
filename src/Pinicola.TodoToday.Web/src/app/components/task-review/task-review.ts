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
  QuadrantType,
  TodoItem,
  TodoItemStatus,
} from '../../models/chart.model';
import { ACTION_ICONS, STATUS_ICONS } from '../../constants/icons.constants';

export type ReviewMode = 'status' | 'quadrant';
export type ReviewDecision = 'postpone' | 'cancel' | 'complete' | 'skip';

export interface QuadrantReviewDecisionEvent {
  itemId: string;
  fromQuadrant: QuadrantKey;
  toQuadrant: QuadrantKey;
  changed: boolean;
}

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
  readonly QuadrantType = QuadrantType;

  @Input({ required: true }) items: ReviewQueueItem[] = [];
  @Input() chartName = '';
  @Input() mode: ReviewMode = 'status';
  @Output() modeChange = new EventEmitter<ReviewMode>();
  @Output() decisionMade = new EventEmitter<{
    itemId: string;
    decision: ReviewDecision;
    status?: TodoItemStatus;
  }>();
  @Output() quadrantDecisionMade = new EventEmitter<QuadrantReviewDecisionEvent>();
  @Output() closeReview = new EventEmitter<void>();

  currentIndex = 0;
  animatingDecision: ReviewDecision | null = null;
  animatingQuadrant: QuadrantKey | null = null;
  animationDurationMs = 320;

  stats = {
    completed: 0,
    postponed: 0,
    cancelled: 0,
    skipped: 0,
  };

  quadrantStats = {
    moved: 0,
    kept: 0,
    urgentImportant: 0,
    importantNotUrgent: 0,
    urgentNotImportant: 0,
    notUrgentNotImportant: 0,
  };

  private animationTimeoutId: ReturnType<typeof setTimeout> | null = null;

  constructor(private cdr: ChangeDetectorRef) {}

  get isAnimating(): boolean {
    return !!this.animatingDecision || !!this.animatingQuadrant;
  }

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

  getQuadrantConfig(key: QuadrantKey): QuadrantConfig {
    return QUADRANT_CONFIGS.find((c) => c.key === key) || QUADRANT_CONFIGS[0];
  }

  setMode(newMode: ReviewMode): void {
    if (this.mode === newMode && !this.isFinished) {
      return;
    }
    if (this.animationTimeoutId) {
      clearTimeout(this.animationTimeoutId);
      this.animationTimeoutId = null;
    }
    this.animatingDecision = null;
    this.animatingQuadrant = null;
    this.mode = newMode;
    this.currentIndex = 0;

    if (newMode === 'quadrant') {
      this.quadrantStats = {
        moved: 0,
        kept: 0,
        urgentImportant: 0,
        importantNotUrgent: 0,
        urgentNotImportant: 0,
        notUrgentNotImportant: 0,
      };
    } else {
      this.stats = {
        completed: 0,
        postponed: 0,
        cancelled: 0,
        skipped: 0,
      };
    }

    this.modeChange.emit(newMode);
    this.cdr.detectChanges();
  }

  @HostListener('window:keydown', ['$event'])
  onKeydown(event: KeyboardEvent): void {
    if (event.key === 'Escape') {
      event.preventDefault();
      event.stopPropagation();
      this.onClose();
      return;
    }

    if (this.isFinished || this.isAnimating) {
      return;
    }

    if (this.mode === 'quadrant') {
      switch (event.key) {
        case 'ArrowUp':
        case '1':
          event.preventDefault();
          this.makeQuadrantDecision(QuadrantType.UrgentImportant);
          break;
        case 'ArrowRight':
        case '2':
          event.preventDefault();
          this.makeQuadrantDecision(QuadrantType.ImportantNotUrgent);
          break;
        case 'ArrowLeft':
        case '3':
          event.preventDefault();
          this.makeQuadrantDecision(QuadrantType.UrgentNotImportant);
          break;
        case 'ArrowDown':
        case '4':
          event.preventDefault();
          this.makeQuadrantDecision(QuadrantType.NotUrgentNotImportant);
          break;
      }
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
    if (!entry || this.isAnimating) {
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

  makeQuadrantDecision(targetQuadrant: QuadrantKey): void {
    const entry = this.currentEntry;
    if (!entry || this.isAnimating) {
      return;
    }

    this.animatingQuadrant = targetQuadrant;
    const fromQuadrant = entry.quadrantKey;
    const changed = fromQuadrant !== targetQuadrant;

    if (changed) {
      this.quadrantStats.moved++;
    } else {
      this.quadrantStats.kept++;
    }
    this.quadrantStats[targetQuadrant]++;

    this.quadrantDecisionMade.emit({
      itemId: entry.item.id,
      fromQuadrant,
      toQuadrant: targetQuadrant,
      changed,
    });
    this.cdr.detectChanges();

    this.animationTimeoutId = setTimeout(() => {
      entry.quadrantKey = targetQuadrant;
      entry.quadrantConfig = this.getQuadrantConfig(targetQuadrant);
      this.animatingQuadrant = null;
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
