import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { format } from 'date-fns';
import { ChartSummary } from '../../models/chart.model';
import { ACTION_ICONS } from '../../constants/icons.constants';
import { NetworkStatusIndicator } from '../network-status-indicator/network-status-indicator';

@Component({
  selector: 'app-chart-list',
  standalone: true,
  imports: [FormsModule, NetworkStatusIndicator],
  templateUrl: './chart-list.html',
  styleUrl: './chart-list.scss',
  host: {
    '[class.is-folded]': 'isFolded',
  },
})
export class ChartList {
  readonly ACTION_ICONS = ACTION_ICONS;
  @Input() charts: ChartSummary[] = [];
  @Input() activeChartId: string | null = null;
  @Input() deletingChartIdProgress: string | null = null;
  @Input() layoutMode: 'grid' | 'vertical' = 'grid';
  @Input() filterActiveOnly = false;
  @Input() isFolded = false;
  @Input() canReview = false;

  @Output() filterActiveOnlyChange = new EventEmitter<boolean>();
  @Output() selectChart = new EventEmitter<string>();
  @Output() createChart = new EventEmitter<string>();
  @Output() renameChart = new EventEmitter<{ id: string; name: string }>();
  @Output() deleteChart = new EventEmitter<string>();
  @Output() refreshCharts = new EventEmitter<void>();
  @Output() toggleLayoutMode = new EventEmitter<void>();
  @Output() toggleFold = new EventEmitter<void>();
  @Output() startReview = new EventEmitter<void>();
  @Output() startQuadrantReview = new EventEmitter<void>();
  @Output() startSortReview = new EventEmitter<void>();

  onToggleFold(event?: Event): void {
    event?.stopPropagation();
    this.toggleFold.emit();
  }

  newChartName = '';
  isCreating = false;
  deletingChartId: string | null = null;
  editingChartId: string | null = null;
  editingName = '';

  startCreate(): void {
    this.isCreating = true;
    this.newChartName = this.getTodayDateString();
  }

  confirmCreate(): void {
    const name = this.newChartName.trim() || this.getTodayDateString();
    this.createChart.emit(name);
    this.isCreating = false;
    this.newChartName = '';
  }

  cancelCreate(): void {
    this.isCreating = false;
    this.newChartName = '';
  }

  private getTodayDateString(): string {
    return format(new Date(), 'yyyy-MM-dd');
  }

  startRename(chart: ChartSummary, event: Event): void {
    event.stopPropagation();
    this.editingChartId = chart.id;
    this.editingName = chart.name;
  }

  confirmRename(): void {
    if (this.editingChartId && this.editingName.trim()) {
      this.renameChart.emit({
        id: this.editingChartId,
        name: this.editingName.trim(),
      });
    }
    this.editingChartId = null;
  }

  cancelRename(): void {
    this.editingChartId = null;
  }

  startDelete(chart: ChartSummary, event: Event): void {
    event.stopPropagation();
    this.deletingChartId = chart.id;
  }

  confirmDelete(chartId: string, event: Event): void {
    event.stopPropagation();
    this.deleteChart.emit(chartId);
    this.deletingChartId = null;
  }

  cancelDelete(event?: Event): void {
    if (event) event.stopPropagation();
    this.deletingChartId = null;
  }

  onKeydownCreate(event: KeyboardEvent): void {
    if (event.key === 'Enter') this.confirmCreate();
    if (event.key === 'Escape') this.cancelCreate();
  }

  onKeydownRename(event: KeyboardEvent): void {
    if (event.key === 'Enter') this.confirmRename();
    if (event.key === 'Escape') this.cancelRename();
  }
}
