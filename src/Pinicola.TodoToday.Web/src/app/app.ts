import { Component, OnInit, ChangeDetectorRef, HostListener, ViewChild, ElementRef } from '@angular/core';
import { Location } from '@angular/common';
import { ApiService } from './services/api.service';
import {
  Chart,
  ChartSummary,
  QuadrantKey,
  TodoItemStatus,
  ReorderRequest,
} from './models/chart.model';
import { FormsModule } from '@angular/forms';
import { ChartList } from './components/chart-list/chart-list';
import { EisenhowerBoard } from './components/eisenhower-board/eisenhower-board';
import { NetworkStatusIndicator } from './components/network-status-indicator/network-status-indicator';

@Component({
  imports: [FormsModule, ChartList, EisenhowerBoard, NetworkStatusIndicator],
  selector: 'app-root',
  styleUrl: './app.scss',
  templateUrl: './app.html',
})
export class App implements OnInit {
  charts: ChartSummary[] = [];
  activeChart: Chart | null = null;
  loading = false;
  error: string | null = null;
  layoutMode: 'grid' | 'vertical' = (localStorage.getItem('todo_today_layout') as 'grid' | 'vertical') || 'grid';
  
  searchQuery: string = '';
  isSearchVisible: boolean = false;
  filterActiveOnly: boolean = false;

  @ViewChild('searchInput') searchInput?: ElementRef<HTMLInputElement>;

  @HostListener('window:keydown', ['$event'])
  handleKeyboardEvent(event: KeyboardEvent) {
    if (event.ctrlKey && event.key === 'f') {
      event.preventDefault();
      this.isSearchVisible = true;
      setTimeout(() => this.searchInput?.nativeElement?.focus(), 0);
    } else if (event.key === 'Escape' && this.isSearchVisible) {
      this.closeSearch();
    }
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

  constructor(
    private api: ApiService,
    private location: Location,
    private cdr: ChangeDetectorRef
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
    const match = path.match(/\/chart\/([^\/]+)/);
    return match ? match[1] : null;
  }

  loadChartsAndInitialRoute(): void {
    const initialChartId = this.getChartIdFromUrl();

    this.api.listCharts().subscribe({
      next: (charts) => {
        this.charts = charts || [];
        const initialExists =
          initialChartId && this.charts.some((c) => c.id === initialChartId);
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
    this.fetchChart(id, true);
  }

  private fetchChart(id: string, updateUrl: boolean, showLoadingSpinner = true): void {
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
      },
      error: (err) => {
        this.error = 'Failed to load chart';
        this.loading = false;
        console.error('Failed to load chart:', err);
        this.cdr.detectChanges();
      },
    });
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
    this.api
      .updateTodoItem(this.activeChart.id, event.itemId, {
        status: event.status,
      })
      .subscribe({
        next: () => this.refreshActiveChart(),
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

  deleteItem(itemId: string): void {
    if (!this.activeChart) return;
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

  private refreshActiveChart(): void {
    if (this.activeChart) {
      this.fetchChart(this.activeChart.id, false, false);
    }
  }
}
