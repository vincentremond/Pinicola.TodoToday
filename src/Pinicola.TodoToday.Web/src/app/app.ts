import {
  Component,
  OnInit,
  ChangeDetectorRef,
  HostListener,
  ViewChild,
  ElementRef,
} from '@angular/core';
import { Location } from '@angular/common';
import { ApiService } from './services/api.service';
import {
  Chart,
  ChartSummary,
  DueDate,
  QUADRANT_CONFIGS,
  QuadrantKey,
  QuadrantType,
  TodoItemStatus,
  ReorderRequest,
} from './models/chart.model';
import { FormsModule } from '@angular/forms';
import { ChartList } from './components/chart-list/chart-list';
import { EisenhowerBoard } from './components/eisenhower-board/eisenhower-board';
import { Tooltip } from './components/tooltip/tooltip';
import {
  QuadrantReviewDecisionEvent,
  QuadrantSortCompletedEvent,
  ReviewDecision,
  ReviewMode,
  ReviewQueueItem,
  TaskReview,
} from './components/task-review/task-review';
import confetti from 'canvas-confetti';

@Component({
  imports: [FormsModule, ChartList, EisenhowerBoard, TaskReview, Tooltip],
  selector: 'app-root',
  styleUrl: './app.scss',
  templateUrl: './app.html',
})
export class App implements OnInit {
  charts: ChartSummary[] = [];
  activeChart: Chart | null = null;
  loading = false;
  error: string | null = null;
  layoutMode: 'grid' | 'vertical' =
    (localStorage.getItem('todo_today_layout') as 'grid' | 'vertical') || 'grid';
  isSidebarFolded: boolean = localStorage.getItem('todo_today_sidebar_folded') === 'true';

  searchQuery: string = '';
  isSearchVisible: boolean = false;
  filterActiveOnly: boolean = false;
  selectedItemId: string | null = null;

  isReviewOpen: boolean = false;
  reviewMode: ReviewMode = 'status';
  initialSortQuadrant: QuadrantKey | null = null;
  reviewItems: ReviewQueueItem[] = [];

  get canReviewActiveChart(): boolean {
    if (!this.activeChart || this.activeChart.isReadOnly) return false;
    return this.collectActiveReviewItems(this.activeChart).length > 0;
  }

  get isChartCompleted(): boolean {
    if (!this.activeChart) return false;
    const items = [
      ...(this.activeChart.quadrants.urgentImportant || []),
      ...(this.activeChart.quadrants.importantNotUrgent || []),
      ...(this.activeChart.quadrants.urgentNotImportant || []),
      ...(this.activeChart.quadrants.notUrgentNotImportant || []),
      ...(this.activeChart.quadrants.inbox || []),
    ];
    return (
      items.length > 0 && items.every((i) => (i.status || '').toString().toLowerCase() !== 'active')
    );
  }

  @ViewChild('searchInput') searchInput?: ElementRef<HTMLInputElement>;

  @HostListener('window:keydown', ['$event'])
  handleKeyboardEvent(event: KeyboardEvent) {
    if (this.isReviewOpen) {
      return;
    }
    if (event.ctrlKey && event.key === 'f') {
      event.preventDefault();
      this.isSearchVisible = true;
      const input = this.searchInput?.nativeElement;
      if (input) {
        input.focus();
        input.select();
      } else {
        setTimeout(() => {
          const el = this.searchInput?.nativeElement;
          if (el) {
            el.focus();
            el.select();
          }
        }, 0);
      }
    } else if (event.key === 'Escape' && this.isSearchVisible) {
      this.closeSearch();
    } else if (event.key === 'Escape' && this.selectedItemId) {
      this.selectedItemId = null;
    }
  }

  startReview(mode: ReviewMode = 'status', quadrant: QuadrantKey | null = null): void {
    if (!this.activeChart || this.activeChart.isReadOnly) {
      return;
    }
    this.reviewItems = this.collectActiveReviewItems(this.activeChart);
    if (this.reviewItems.length > 0) {
      const hasNonInboxActiveItems = this.reviewItems.some(
        (i) => i.quadrantKey !== QuadrantType.Inbox,
      );
      this.reviewMode = mode === 'status' && !hasNonInboxActiveItems ? 'quadrant' : mode;
      this.initialSortQuadrant = quadrant;
      this.isReviewOpen = true;
    }
  }

  closeReview(): void {
    this.isReviewOpen = false;
    this.initialSortQuadrant = null;
  }

  onReviewDecision(event: {
    itemId: string;
    decision: ReviewDecision;
    status?: TodoItemStatus;
  }): void {
    if (event.status) {
      this.updateItemStatus({ itemId: event.itemId, status: event.status });
    }
  }

  onQuadrantReviewDecision(event: QuadrantReviewDecisionEvent): void {
    if (event.changed) {
      this.moveItemToQuadrant({
        itemId: event.itemId,
        targetQuadrant: event.toQuadrant,
      });
    }
  }

  onQuadrantSorted(event: QuadrantSortCompletedEvent): void {
    if (!this.activeChart?.quadrants) return;

    const currentQuadrantItems = this.activeChart.quadrants[event.quadrant] ?? [];
    const sortedSet = new Set(event.sortedItemIds);
    const remainingIds = currentQuadrantItems.filter((i) => !sortedSet.has(i.id)).map((i) => i.id);
    const newQuadrantOrder = [...event.sortedItemIds, ...remainingIds];

    this.reorderItems({
      urgentImportant:
        event.quadrant === 'urgentImportant'
          ? newQuadrantOrder
          : (this.activeChart.quadrants.urgentImportant ?? []).map((i) => i.id),
      importantNotUrgent:
        event.quadrant === 'importantNotUrgent'
          ? newQuadrantOrder
          : (this.activeChart.quadrants.importantNotUrgent ?? []).map((i) => i.id),
      urgentNotImportant:
        event.quadrant === 'urgentNotImportant'
          ? newQuadrantOrder
          : (this.activeChart.quadrants.urgentNotImportant ?? []).map((i) => i.id),
      notUrgentNotImportant:
        event.quadrant === 'notUrgentNotImportant'
          ? newQuadrantOrder
          : (this.activeChart.quadrants.notUrgentNotImportant ?? []).map((i) => i.id),
      inbox:
        event.quadrant === 'inbox'
          ? newQuadrantOrder
          : (this.activeChart.quadrants.inbox ?? []).map((i) => i.id),
    });
  }

  private collectActiveReviewItems(chart: Chart): ReviewQueueItem[] {
    const queue: ReviewQueueItem[] = [];
    const orderedConfigs = [
      ...QUADRANT_CONFIGS.filter((c) => c.key === QuadrantType.Inbox),
      ...QUADRANT_CONFIGS.filter((c) => c.key !== QuadrantType.Inbox),
    ];
    for (const config of orderedConfigs) {
      const items = chart.quadrants?.[config.key] || [];
      for (const item of items) {
        if ((item.status || '').toString().toLowerCase() === 'active') {
          queue.push({
            item,
            quadrantKey: config.key,
            quadrantConfig: config,
          });
        }
      }
    }
    return queue;
  }

  closeSearch(): void {
    this.isSearchVisible = false;
    this.searchQuery = '';
  }

  toggleLayoutMode(): void {
    this.layoutMode = this.layoutMode === 'grid' ? 'vertical' : 'grid';
    try {
      localStorage.setItem('todo_today_layout', this.layoutMode);
    } catch {
      // Ignore
    }
  }

  toggleSidebarFold(): void {
    this.isSidebarFolded = !this.isSidebarFolded;
    try {
      localStorage.setItem('todo_today_sidebar_folded', String(this.isSidebarFolded));
    } catch {
      // Ignore
    }
  }

  constructor(
    private api: ApiService,
    private location: Location,
    private cdr: ChangeDetectorRef,
  ) {}

  ngOnInit(): void {
    this.listenToLocationChanges();
    this.loadChartsAndInitialRoute();
  }

  private listenToLocationChanges(): void {
    this.location.subscribe(() => {
      const chartId = this.getChartIdFromUrl();
      if (chartId) {
        if (this.activeChart?.id !== chartId) {
          this.fetchChart(chartId, false);
        }
      } else {
        this.activeChart = null;
      }
    });
  }

  private getChartIdFromUrl(): string | null {
    const path = this.location.path();
    const match = path.match(/\/chart\/([^/]+)/);
    return match ? match[1] : null;
  }

  loadChartsAndInitialRoute(): void {
    const initialChartId = this.getChartIdFromUrl();

    this.api.listCharts().subscribe({
      next: (charts) => {
        this.charts = charts || [];
        const initialExists = initialChartId && this.charts.some((c) => c.id === initialChartId);
        if (initialExists) {
          this.fetchChart(initialChartId!, false);
        } else if (this.charts.length > 0) {
          this.selectChart(this.charts[0].id);
        } else {
          this.activeChart = null;
        }
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.error = 'Failed to load charts. Is the API running?';
        console.error('Failed to load charts:', err);
        this.cdr.detectChanges();
      },
    });
  }

  loadCharts(): void {
    this.api.listCharts().subscribe({
      next: (charts) => {
        this.charts = charts;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Failed to load charts:', err);
      },
    });
  }

  selectChart(id: string): void {
    this.isReviewOpen = false;
    this.selectedItemId = null;
    this.fetchChart(id, true);
  }

  createChart(name: string): void {
    this.api.createChart({ name }).subscribe({
      next: (chart) => {
        this.loadCharts();
        this.selectChart(chart.id);
      },
      error: (err) => console.error('Failed to create chart:', err),
    });
  }

  renameChart(event: { id: string; name: string }): void {
    this.api.updateChart(event.id, event.name).subscribe({
      next: () => {
        this.loadCharts();
        if (this.activeChart?.id === event.id) {
          this.activeChart = { ...this.activeChart!, name: event.name };
        }
      },
      error: (err) => console.error('Failed to rename chart:', err),
    });
  }

  deletingChartIdProgress: string | null = null;

  deleteChart(id: string): void {
    this.deletingChartIdProgress = id;
    this.cdr.detectChanges();
    this.api.deleteChart(id).subscribe({
      next: () => {
        const deletedWasActive = this.activeChart?.id === id;
        if (deletedWasActive) {
          this.activeChart = null;
        }
        this.api.listCharts().subscribe({
          next: (charts) => {
            this.charts = charts;
            if (deletedWasActive) {
              if (charts.length > 0) {
                this.selectChart(charts[0].id);
              } else {
                this.location.go('/');
              }
            }
            this.deletingChartIdProgress = null;
            this.cdr.detectChanges();
          },
          error: (err) => {
            console.error('Failed to reload charts after deletion:', err);
            this.deletingChartIdProgress = null;
            this.cdr.detectChanges();
          },
        });
      },
      error: (err) => {
        console.error('Failed to delete chart:', err);
        this.deletingChartIdProgress = null;
        this.cdr.detectChanges();
      },
    });
  }

  addItem(event: { quadrant: QuadrantKey; title: string }): void {
    if (!this.activeChart) return;
    this.api
      .createTodoItem(this.activeChart.id, {
        title: event.title,
        quadrant: event.quadrant,
      })
      .subscribe({
        next: () => this.refreshActiveChart(),
        error: (err) => console.error('Failed to add item:', err),
      });
  }

  updateItemStatus(event: { itemId: string; status: TodoItemStatus }): void {
    if (!this.activeChart) return;
    const wasCompleted = this.isChartCompleted;
    this.api
      .updateTodoItem(this.activeChart.id, event.itemId, {
        status: event.status,
      })
      .subscribe({
        next: () => {
          this.refreshActiveChart(() => {
            if (!wasCompleted && this.isChartCompleted) {
              this.triggerFireworks();
            }
          });
        },
        error: (err) => console.error('Failed to update item:', err),
      });
  }

  updateItemStarted(event: { itemId: string; isStarted: boolean }): void {
    if (!this.activeChart) return;
    this.api
      .updateTodoItem(this.activeChart.id, event.itemId, {
        isStarted: event.isStarted,
      })
      .subscribe({
        next: () => this.refreshActiveChart(),
        error: (err) => console.error('Failed to update item started state:', err),
      });
  }

  onSelectItem(itemId: string | null): void {
    this.selectedItemId = itemId;
  }

  updateItemTitle(event: { itemId: string; title: string }): void {
    if (!this.activeChart) return;
    this.api
      .updateTodoItem(this.activeChart.id, event.itemId, {
        title: event.title,
      })
      .subscribe({
        next: () => this.refreshActiveChart(),
        error: (err) => console.error('Failed to update item:', err),
      });
  }

  updateItemDescription(event: { itemId: string; description: string }): void {
    if (!this.activeChart) return;
    this.api
      .updateTodoItem(this.activeChart.id, event.itemId, {
        description: event.description,
      })
      .subscribe({
        next: () => this.refreshActiveChart(),
        error: (err) => console.error('Failed to update item description:', err),
      });
  }

  updateItemDueDate(event: { itemId: string; dueDate: DueDate | null }): void {
    if (!this.activeChart) return;
    const payload = event.dueDate === null ? { clearDueDate: true } : { dueDate: event.dueDate };
    this.api.updateTodoItem(this.activeChart.id, event.itemId, payload).subscribe({
      next: () => this.refreshActiveChart(),
      error: (err) => console.error('Failed to update item due date:', err),
    });
  }

  deleteItem(itemId: string): void {
    if (!this.activeChart) return;
    if (this.selectedItemId === itemId) {
      this.selectedItemId = null;
    }
    this.api.deleteTodoItem(this.activeChart.id, itemId).subscribe({
      next: () => this.refreshActiveChart(),
      error: (err) => console.error('Failed to delete item:', err),
    });
  }

  reorderItems(request: ReorderRequest): void {
    if (!this.activeChart) return;
    this.api.reorderItems(this.activeChart.id, request).subscribe({
      next: (chart) => {
        this.activeChart = chart;
      },
      error: (err) => console.error('Failed to reorder:', err),
    });
  }

  moveItemToQuadrant(event: { itemId: string; targetQuadrant: QuadrantKey }): void {
    if (!this.activeChart) return;
    this.api
      .moveTodoItem(this.activeChart.id, event.itemId, {
        targetQuadrant: event.targetQuadrant,
        targetIndex: 9999,
      })
      .subscribe({
        next: (chart) => {
          this.activeChart = chart;
          this.cdr.detectChanges();
        },
        error: (err) => console.error('Failed to move item:', err),
      });
  }

  private refreshActiveChart(onRefreshed?: () => void): void {
    if (this.activeChart) {
      this.fetchChart(this.activeChart.id, false, false, onRefreshed);
    }
  }

  private fetchChart(
    id: string,
    updateUrl: boolean,
    showLoadingSpinner = true,
    onFetched?: () => void,
  ): void {
    if (showLoadingSpinner) {
      this.loading = true;
    }
    this.error = null;
    this.api.getChart(id).subscribe({
      next: (chart) => {
        this.activeChart = chart;
        this.loading = false;
        if (updateUrl) {
          this.location.go(`/chart/${id}`);
        }
        this.cdr.detectChanges();
        if (onFetched) onFetched();
      },
      error: (err) => {
        this.error = 'Failed to load chart';
        this.loading = false;
        console.error('Failed to load chart:', err);
        this.cdr.detectChanges();
      },
    });
  }

  rolloverChart(chartId: string): void {
    this.api.rolloverChart(chartId).subscribe({
      next: (newChart) => {
        this.loadCharts();
        this.selectChart(newChart.id);
      },
      error: (err) => console.error('Failed to rollover chart:', err),
    });
  }

  triggerFireworks(): void {
    const duration = 3 * 1000;
    const animationEnd = Date.now() + duration;
    const defaults = { startVelocity: 30, spread: 360, ticks: 60, zIndex: 0 };

    const randomInRange = (min: number, max: number) => Math.random() * (max - min) + min;

    const interval: any = setInterval(function () {
      const timeLeft = animationEnd - Date.now();

      if (timeLeft <= 0) {
        return clearInterval(interval);
      }

      const particleCount = 50 * (timeLeft / duration);
      confetti({
        ...defaults,
        particleCount,
        origin: { x: randomInRange(0.1, 0.3), y: Math.random() - 0.2 },
      });
      confetti({
        ...defaults,
        particleCount,
        origin: { x: randomInRange(0.7, 0.9), y: Math.random() - 0.2 },
      });
    }, 250);
  }
}
