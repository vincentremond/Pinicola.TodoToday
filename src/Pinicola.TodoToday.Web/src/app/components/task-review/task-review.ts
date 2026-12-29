import {
  ChangeDetectorRef,
  Component,
  EventEmitter,
  HostListener,
  Input,
  OnChanges,
  OnInit,
  Output,
  SimpleChanges,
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
import { TaskMarkdownComponent } from '../task-markdown/task-markdown';

export type ReviewMode = 'status' | 'quadrant' | 'sort';
export type ReviewDecision = 'postpone' | 'cancel' | 'complete' | 'skip';
export type SortChoice = 'left' | 'right';

export interface QuadrantReviewDecisionEvent {
  itemId: string;
  fromQuadrant: QuadrantKey;
  toQuadrant: QuadrantKey;
  changed: boolean;
}

export interface QuadrantSortCompletedEvent {
  quadrant: QuadrantKey;
  sortedItemIds: string[];
}

export interface ReviewQueueItem {
  item: TodoItem;
  quadrantKey: QuadrantKey;
  quadrantConfig: QuadrantConfig;
}

@Component({
  selector: 'app-task-review',
  standalone: true,
  imports: [TaskMarkdownComponent],
  templateUrl: './task-review.html',
  styleUrl: './task-review.scss',
})
export class TaskReview implements OnInit, OnChanges {
  readonly ACTION_ICONS = ACTION_ICONS;
  readonly STATUS_ICONS = STATUS_ICONS;
  readonly QUADRANT_CONFIGS = QUADRANT_CONFIGS;
  readonly sortableQuadrantConfigs = QUADRANT_CONFIGS.filter((c) => c.key !== QuadrantType.Inbox);
  readonly quadrantReviewOrder = [
    ...QUADRANT_CONFIGS.filter((c) => c.key === QuadrantType.Inbox),
    ...QUADRANT_CONFIGS.filter((c) => c.key !== QuadrantType.Inbox),
  ];
  readonly QuadrantType = QuadrantType;

  @Input({ required: true }) items: ReviewQueueItem[] = [];
  @Input() chartName = '';
  @Input() mode: ReviewMode = 'status';
  @Input() initialSortQuadrant: QuadrantKey | null = null;
  @Output() modeChange = new EventEmitter<ReviewMode>();
  @Output() decisionMade = new EventEmitter<{
    itemId: string;
    decision: ReviewDecision;
    status?: TodoItemStatus;
  }>();
  @Output() quadrantDecisionMade = new EventEmitter<QuadrantReviewDecisionEvent>();
  @Output() quadrantSorted = new EventEmitter<QuadrantSortCompletedEvent>();
  @Output() closeReview = new EventEmitter<void>();

  currentIndex = 0;
  animatingDecision: ReviewDecision | null = null;
  animatingQuadrant: QuadrantKey | null = null;
  animatingSortChoice: SortChoice | null = null;
  animatingSortAction: { side: SortChoice; decision: 'complete' | 'cancel' } | null = null;
  animationDurationMs = 320;

  private resolvedItemIds = new Set<string>();

  stats = {
    completed: 0,
    postponed: 0,
    cancelled: 0,
    skipped: 0,
  };

  quadrantStats = {
    moved: 0,
    kept: 0,
    completed: 0,
    cancelled: 0,
    urgentImportant: 0,
    importantNotUrgent: 0,
    urgentNotImportant: 0,
    notUrgentNotImportant: 0,
    inbox: 0,
  };

  // Interactive Merge Sort state for Quadrant Sort mode
  selectedSortQuadrant: QuadrantKey = QuadrantType.UrgentImportant;
  sortedQuadrants = new Set<QuadrantKey>();
  sortComparisonsMade = 0;
  sortCompletedCount = 0;
  sortCancelledCount = 0;
  isSortFinished = false;
  sortedQuadrantItems: TodoItem[] = [];

  private sortPendingRuns: TodoItem[][] = [];
  private sortNextPassRuns: TodoItem[][] = [];
  private sortLeftRun: TodoItem[] = [];
  private sortRightRun: TodoItem[] = [];
  private sortLeftIndex = 0;
  private sortRightIndex = 0;
  private sortCurrentMerged: TodoItem[] = [];

  private animationTimeoutId: ReturnType<typeof setTimeout> | null = null;

  constructor(private cdr: ChangeDetectorRef) {}

  ngOnInit(): void {
    this.sortItemsInboxFirst();
    if (this.mode === 'sort') {
      this.initSortForQuadrant(this.pickInitialSortQuadrant());
    }
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['items']) {
      this.sortItemsInboxFirst();
    }
    if (changes['mode'] || changes['initialSortQuadrant']) {
      if (this.mode === 'sort') {
        this.initSortForQuadrant(this.pickInitialSortQuadrant());
      }
    }
  }

  private sortItemsInboxFirst(): void {
    if (!this.items || this.items.length === 0) return;
    const ordered: ReviewQueueItem[] = [];
    for (const qConfig of this.quadrantReviewOrder) {
      ordered.push(...this.items.filter((e) => e.quadrantKey === qConfig.key));
    }
    this.items = ordered;
  }

  get isAnimating(): boolean {
    return (
      !!this.animatingDecision ||
      !!this.animatingQuadrant ||
      !!this.animatingSortChoice ||
      !!this.animatingSortAction
    );
  }

  get activeModeItems(): ReviewQueueItem[] {
    if (this.mode === 'status') {
      return this.items.filter((e) => e.quadrantKey !== QuadrantType.Inbox);
    }
    return this.items;
  }

  get currentEntry(): ReviewQueueItem | null {
    const list = this.activeModeItems;
    if (this.currentIndex >= 0 && this.currentIndex < list.length) {
      return list[this.currentIndex];
    }
    return null;
  }

  get nextEntry(): ReviewQueueItem | null {
    const list = this.activeModeItems;
    if (this.currentIndex + 1 < list.length) {
      return list[this.currentIndex + 1];
    }
    return null;
  }

  get isFinished(): boolean {
    if (this.mode === 'sort') {
      return this.isSortFinished;
    }
    const list = this.activeModeItems;
    return list.length === 0 || this.currentIndex >= list.length;
  }

  get sortLeftTask(): TodoItem | null {
    if (this.isSortFinished || this.sortLeftIndex >= this.sortLeftRun.length) {
      return null;
    }
    return this.sortLeftRun[this.sortLeftIndex];
  }

  get sortRightTask(): TodoItem | null {
    if (this.isSortFinished || this.sortRightIndex >= this.sortRightRun.length) {
      return null;
    }
    return this.sortRightRun[this.sortRightIndex];
  }

  get selectedSortQuadrantConfig(): QuadrantConfig {
    return this.getQuadrantConfig(this.selectedSortQuadrant);
  }

  get sortRemainingMaxComparisons(): number {
    if (this.isSortFinished) return 0;

    let total = 0;
    const currentLeftRem = this.sortLeftRun.length - this.sortLeftIndex;
    const currentRightRem = this.sortRightRun.length - this.sortRightIndex;
    if (currentLeftRem > 0 && currentRightRem > 0) {
      total += currentLeftRem + currentRightRem - 1;
    }

    let passLengths: number[] = this.sortNextPassRuns.map((r) => r.length);
    if (this.sortLeftRun.length > 0 || this.sortRightRun.length > 0) {
      passLengths.push(this.sortLeftRun.length + this.sortRightRun.length);
    }
    const pendingLengths = this.sortPendingRuns.map((r) => r.length);
    for (let i = 0; i < pendingLengths.length; i += 2) {
      if (i + 1 < pendingLengths.length) {
        total += pendingLengths[i] + pendingLengths[i + 1] - 1;
        passLengths.push(pendingLengths[i] + pendingLengths[i + 1]);
      } else {
        passLengths.push(pendingLengths[i]);
      }
    }

    while (passLengths.length > 1) {
      const nextLengths: number[] = [];
      for (let i = 0; i < passLengths.length; i += 2) {
        if (i + 1 < passLengths.length) {
          total += passLengths[i] + passLengths[i + 1] - 1;
          nextLengths.push(passLengths[i] + passLengths[i + 1]);
        } else {
          nextLengths.push(passLengths[i]);
        }
      }
      passLengths = nextLengths;
    }

    return total;
  }

  get progressPercent(): number {
    if (this.mode === 'sort') {
      if (this.isSortFinished) return 100;
      const total = this.sortComparisonsMade + this.sortRemainingMaxComparisons;
      if (total === 0) return 100;
      return Math.round((this.sortComparisonsMade / total) * 100);
    }
    const list = this.activeModeItems;
    if (list.length === 0) return 100;
    return Math.round((this.currentIndex / list.length) * 100);
  }

  get nextSortableQuadrant(): QuadrantConfig | null {
    for (const config of this.sortableQuadrantConfigs) {
      if (
        config.key !== this.selectedSortQuadrant &&
        !this.sortedQuadrants.has(config.key) &&
        this.getQuadrantItems(config.key).length >= 2
      ) {
        return config;
      }
    }
    return null;
  }

  getQuadrantConfig(key: QuadrantKey): QuadrantConfig {
    return QUADRANT_CONFIGS.find((c) => c.key === key) || QUADRANT_CONFIGS[0];
  }

  getQuadrantItems(quadrant: QuadrantKey): TodoItem[] {
    return this.items.filter((e) => e.quadrantKey === quadrant).map((e) => e.item);
  }

  private clearAnimationTimeout(): void {
    if (this.animationTimeoutId) {
      clearTimeout(this.animationTimeoutId);
      this.animationTimeoutId = null;
    }
    this.animatingDecision = null;
    this.animatingQuadrant = null;
    this.animatingSortChoice = null;
    this.animatingSortAction = null;
  }

  private pickInitialSortQuadrant(): QuadrantKey {
    if (this.initialSortQuadrant && this.initialSortQuadrant !== QuadrantType.Inbox) {
      return this.initialSortQuadrant;
    }
    for (const config of this.sortableQuadrantConfigs) {
      if (this.getQuadrantItems(config.key).length >= 2) {
        return config.key;
      }
    }
    for (const config of this.sortableQuadrantConfigs) {
      if (this.getQuadrantItems(config.key).length > 0) {
        return config.key;
      }
    }
    return QuadrantType.UrgentImportant;
  }

  selectSortQuadrant(quadrant: QuadrantKey): void {
    if (this.isAnimating) {
      return;
    }
    this.initSortForQuadrant(quadrant);
    this.cdr.detectChanges();
  }

  initSortForQuadrant(quadrant: QuadrantKey): void {
    this.clearAnimationTimeout();
    this.selectedSortQuadrant = quadrant;
    this.sortComparisonsMade = 0;
    this.sortCompletedCount = 0;
    this.sortCancelledCount = 0;

    const quadrantTasks = this.getQuadrantItems(quadrant);
    if (quadrantTasks.length < 2) {
      this.isSortFinished = true;
      this.sortedQuadrantItems = [...quadrantTasks];
      this.sortPendingRuns = [];
      this.sortNextPassRuns = [];
      this.sortLeftRun = [];
      this.sortRightRun = [];
      this.sortLeftIndex = 0;
      this.sortRightIndex = 0;
      this.sortCurrentMerged = [];
      return;
    }

    this.isSortFinished = false;
    this.sortedQuadrantItems = [];
    this.sortPendingRuns = quadrantTasks.map((item) => [item]);
    this.sortNextPassRuns = [];
    this.advanceToNextMergePair();
  }

  private advanceToNextMergePair(): void {
    while (true) {
      if (this.sortPendingRuns.length >= 2) {
        this.sortLeftRun = this.sortPendingRuns.shift()!;
        this.sortRightRun = this.sortPendingRuns.shift()!;
        this.sortLeftIndex = 0;
        this.sortRightIndex = 0;
        this.sortCurrentMerged = [];
        return;
      }

      if (this.sortPendingRuns.length === 1) {
        this.sortNextPassRuns.push(this.sortPendingRuns.shift()!);
      }

      if (this.sortNextPassRuns.length <= 1) {
        this.sortedQuadrantItems = this.sortNextPassRuns[0] ?? [];
        this.sortNextPassRuns = [];
        this.sortLeftRun = [];
        this.sortRightRun = [];
        this.isSortFinished = true;
        this.onQuadrantSortComplete();
        return;
      }

      this.sortPendingRuns = this.sortNextPassRuns;
      this.sortNextPassRuns = [];
    }
  }

  private onQuadrantSortComplete(): void {
    this.sortedQuadrants.add(this.selectedSortQuadrant);
    const config = this.getQuadrantConfig(this.selectedSortQuadrant);
    const sortedEntries: ReviewQueueItem[] = this.sortedQuadrantItems.map((item) => ({
      item,
      quadrantKey: this.selectedSortQuadrant,
      quadrantConfig: config,
    }));

    const rebuilt: ReviewQueueItem[] = [];
    for (const qConfig of this.quadrantReviewOrder) {
      if (qConfig.key === this.selectedSortQuadrant) {
        rebuilt.push(...sortedEntries);
      } else {
        rebuilt.push(...this.items.filter((e) => e.quadrantKey === qConfig.key));
      }
    }
    this.items = rebuilt;

    this.quadrantSorted.emit({
      quadrant: this.selectedSortQuadrant,
      sortedItemIds: this.sortedQuadrantItems.map((i) => i.id),
    });
  }

  setMode(newMode: ReviewMode): void {
    if (this.mode === newMode && !this.isFinished) {
      return;
    }
    this.clearAnimationTimeout();
    if (this.resolvedItemIds.size > 0) {
      this.items = this.items.filter((e) => !this.resolvedItemIds.has(e.item.id));
    }
    this.mode = newMode;

    if (newMode === 'sort') {
      this.sortedQuadrants.clear();
      this.initSortForQuadrant(this.pickInitialSortQuadrant());
    } else if (newMode === 'quadrant') {
      this.sortItemsInboxFirst();
      this.currentIndex = 0;
      this.quadrantStats = {
        moved: 0,
        kept: 0,
        completed: 0,
        cancelled: 0,
        urgentImportant: 0,
        importantNotUrgent: 0,
        urgentNotImportant: 0,
        notUrgentNotImportant: 0,
        inbox: 0,
      };
    } else {
      this.currentIndex = 0;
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

    if (this.mode === 'sort') {
      switch (event.key) {
        case 'ArrowLeft':
          event.preventDefault();
          if (event.shiftKey) {
            this.completeSortTask('left');
          } else {
            this.makeSortDecision('left');
          }
          break;
        case 'ArrowRight':
          event.preventDefault();
          if (event.shiftKey) {
            this.completeSortTask('right');
          } else {
            this.makeSortDecision('right');
          }
          break;
      }
      return;
    }

    if (this.mode === 'quadrant') {
      if (event.ctrlKey || event.metaKey || event.altKey) {
        return;
      }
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
        case 'd':
        case 'D':
          event.preventDefault();
          this.resolveCurrentQuadrantItem('complete');
          break;
        case 'c':
        case 'C':
          event.preventDefault();
          this.resolveCurrentQuadrantItem('cancel');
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
        this.resolvedItemIds.add(entry.item.id);
        break;
      case 'postpone':
        status = TodoItemStatus.Postponed;
        this.stats.postponed++;
        break;
      case 'cancel':
        status = TodoItemStatus.Cancelled;
        this.stats.cancelled++;
        this.resolvedItemIds.add(entry.item.id);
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
      const targetItemIndex = this.items.findIndex((e) => e.item.id === entry.item.id);
      if (targetItemIndex !== -1) {
        this.items[targetItemIndex] = {
          ...entry,
          quadrantKey: targetQuadrant,
          quadrantConfig: this.getQuadrantConfig(targetQuadrant),
        };
      }
      this.animatingQuadrant = null;
      this.currentIndex++;
      this.animationTimeoutId = null;
      this.cdr.detectChanges();
    }, this.animationDurationMs);
  }

  completeCurrentQuadrantItem(): void {
    this.resolveCurrentQuadrantItem('complete');
  }

  cancelCurrentQuadrantItem(): void {
    this.resolveCurrentQuadrantItem('cancel');
  }

  resolveCurrentQuadrantItem(decision: 'complete' | 'cancel'): void {
    const entry = this.currentEntry;
    if (this.mode !== 'quadrant' || !entry || this.isAnimating) {
      return;
    }

    this.animatingDecision = decision;
    if (decision === 'complete') {
      this.quadrantStats.completed++;
    } else {
      this.quadrantStats.cancelled++;
    }
    this.resolvedItemIds.add(entry.item.id);

    this.decisionMade.emit({
      itemId: entry.item.id,
      decision,
      status: decision === 'complete' ? TodoItemStatus.Done : TodoItemStatus.Cancelled,
    });
    this.cdr.detectChanges();

    this.animationTimeoutId = setTimeout(() => {
      this.animatingDecision = null;
      this.currentIndex++;
      this.animationTimeoutId = null;
      this.cdr.detectChanges();
    }, this.animationDurationMs);
  }

  completeSortTask(side: SortChoice): void {
    this.resolveSortTask(side, 'complete');
  }

  cancelSortTask(side: SortChoice): void {
    this.resolveSortTask(side, 'cancel');
  }

  resolveSortTask(side: SortChoice, decision: 'complete' | 'cancel'): void {
    if (
      this.mode !== 'sort' ||
      this.isSortFinished ||
      this.isAnimating ||
      !this.sortLeftTask ||
      !this.sortRightTask
    ) {
      return;
    }

    const task = side === 'left' ? this.sortLeftTask : this.sortRightTask;
    this.animatingSortAction = { side, decision };
    if (decision === 'complete') {
      this.sortCompletedCount++;
    } else {
      this.sortCancelledCount++;
    }
    this.resolvedItemIds.add(task.id);

    this.decisionMade.emit({
      itemId: task.id,
      decision,
      status: decision === 'complete' ? TodoItemStatus.Done : TodoItemStatus.Cancelled,
    });
    this.cdr.detectChanges();

    this.animationTimeoutId = setTimeout(() => {
      this.animatingSortAction = null;
      this.animationTimeoutId = null;

      this.items = this.items.filter((e) => e.item.id !== task.id);

      if (side === 'left') {
        this.sortLeftIndex++;
      } else {
        this.sortRightIndex++;
      }

      if (this.sortLeftIndex >= this.sortLeftRun.length) {
        this.sortCurrentMerged.push(...this.sortRightRun.slice(this.sortRightIndex));
        if (this.sortCurrentMerged.length > 0) {
          this.sortNextPassRuns.push(this.sortCurrentMerged);
        }
        this.advanceToNextMergePair();
      } else if (this.sortRightIndex >= this.sortRightRun.length) {
        this.sortCurrentMerged.push(...this.sortLeftRun.slice(this.sortLeftIndex));
        if (this.sortCurrentMerged.length > 0) {
          this.sortNextPassRuns.push(this.sortCurrentMerged);
        }
        this.advanceToNextMergePair();
      }

      this.cdr.detectChanges();
    }, this.animationDurationMs);
  }

  makeSortDecision(choice: SortChoice): void {
    if (
      this.mode !== 'sort' ||
      this.isSortFinished ||
      this.isAnimating ||
      !this.sortLeftTask ||
      !this.sortRightTask
    ) {
      return;
    }

    this.animatingSortChoice = choice;
    this.sortComparisonsMade++;
    this.cdr.detectChanges();

    this.animationTimeoutId = setTimeout(() => {
      this.animatingSortChoice = null;
      this.animationTimeoutId = null;

      if (choice === 'left') {
        this.sortCurrentMerged.push(this.sortLeftRun[this.sortLeftIndex]);
        this.sortLeftIndex++;
      } else {
        this.sortCurrentMerged.push(this.sortRightRun[this.sortRightIndex]);
        this.sortRightIndex++;
      }

      if (this.sortLeftIndex >= this.sortLeftRun.length) {
        this.sortCurrentMerged.push(...this.sortRightRun.slice(this.sortRightIndex));
        this.sortNextPassRuns.push(this.sortCurrentMerged);
        this.advanceToNextMergePair();
      } else if (this.sortRightIndex >= this.sortRightRun.length) {
        this.sortCurrentMerged.push(...this.sortLeftRun.slice(this.sortLeftIndex));
        this.sortNextPassRuns.push(this.sortCurrentMerged);
        this.advanceToNextMergePair();
      }

      this.cdr.detectChanges();
    }, this.animationDurationMs);
  }

  onClose(): void {
    this.clearAnimationTimeout();
    this.closeReview.emit();
  }
}
