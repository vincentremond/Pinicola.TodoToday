import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ChartList } from './chart-list';
import { ChartSummary } from '../../models/chart.model';
import { vi, describe, beforeEach, it, expect } from 'vitest';

describe('ChartList', () => {
  let component: ChartList;
  let fixture: ComponentFixture<ChartList>;

  const mockCharts: ChartSummary[] = [
    {
      id: '1',
      name: 'Work Board',
      createdAt: '2026-01-01T00:00:00Z',
      updatedAt: '2026-01-01T00:00:00Z',
      isReadOnly: false,
      itemCount: 10,
      activeItemCount: 5,
    },
    {
      id: '2',
      name: 'Personal Board',
      createdAt: '2026-01-01T00:00:00Z',
      updatedAt: '2026-01-01T00:00:00Z',
      isReadOnly: false,
      itemCount: 2,
      activeItemCount: 1,
    },
  ];

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ChartList],
    }).compileComponents();

    fixture = TestBed.createComponent(ChartList);
    component = fixture.componentInstance;
    component.charts = [...mockCharts];
    component.activeChartId = '1';
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should handle creation workflow', () => {
    const createSpy = vi.spyOn(component.createChart, 'emit');

    component.startCreate();
    expect(component.isCreating).toBe(true);

    component.newChartName = 'Custom Name';
    component.confirmCreate();

    expect(createSpy).toHaveBeenCalledWith('Custom Name');
    expect(component.isCreating).toBe(false);
    expect(component.newChartName).toBe('');
  });

  it('should cancel creation mode', () => {
    component.startCreate();
    component.cancelCreate();
    expect(component.isCreating).toBe(false);
  });

  it('should handle rename workflow', () => {
    const renameSpy = vi.spyOn(component.renameChart, 'emit');

    const fakeEvent = new Event('click');
    const stopSpy = vi.spyOn(fakeEvent, 'stopPropagation');

    component.startRename(mockCharts[0], fakeEvent);
    expect(stopSpy).toHaveBeenCalled();
    expect(component.editingChartId).toBe('1');
    expect(component.editingName).toBe('Work Board');

    component.editingName = 'Renamed Work Board';
    component.confirmRename();

    expect(renameSpy).toHaveBeenCalledWith({
      id: '1',
      name: 'Renamed Work Board',
    });
    expect(component.editingChartId).toBeNull();
  });

  it('should handle delete trigger and inline confirmation', () => {
    const deleteSpy = vi.spyOn(component.deleteChart, 'emit');

    const fakeEvent = new Event('click');
    const stopSpy = vi.spyOn(fakeEvent, 'stopPropagation');

    // Start delete mode
    component.startDelete(mockCharts[0], fakeEvent);
    expect(stopSpy).toHaveBeenCalled();
    expect(component.deletingChartId).toBe('1');
    expect(deleteSpy).not.toHaveBeenCalled();

    // Cancel delete
    component.cancelDelete(fakeEvent);
    expect(component.deletingChartId).toBeNull();

    // Start delete mode again and confirm
    component.startDelete(mockCharts[0], fakeEvent);
    component.confirmDelete('1', fakeEvent);

    expect(deleteSpy).toHaveBeenCalledWith('1');
    expect(component.deletingChartId).toBeNull();
  });

  it('should handle keyboard events for creation and renaming', () => {
    const confirmCreateSpy = vi.spyOn(component, 'confirmCreate');
    const cancelCreateSpy = vi.spyOn(component, 'cancelCreate');
    const confirmRenameSpy = vi.spyOn(component, 'confirmRename');
    const cancelRenameSpy = vi.spyOn(component, 'cancelRename');

    component.onKeydownCreate(new KeyboardEvent('keydown', { key: 'Enter' }));
    expect(confirmCreateSpy).toHaveBeenCalled();

    component.onKeydownCreate(new KeyboardEvent('keydown', { key: 'Escape' }));
    expect(cancelCreateSpy).toHaveBeenCalled();

    component.onKeydownRename(new KeyboardEvent('keydown', { key: 'Enter' }));
    expect(confirmRenameSpy).toHaveBeenCalled();

    component.onKeydownRename(new KeyboardEvent('keydown', { key: 'Escape' }));
    expect(cancelRenameSpy).toHaveBeenCalled();
  });

  it('should not create a chart instantly when + button is clicked or input is blurred', () => {
    const createSpy = vi.spyOn(component.createChart, 'emit');

    const addButton: HTMLButtonElement = fixture.nativeElement.querySelector('#btn-new-chart');
    addButton.click();
    fixture.detectChanges();

    expect(component.isCreating).toBe(true);

    const input: HTMLInputElement | null = fixture.nativeElement.querySelector('#input-new-chart');
    expect(input).not.toBeNull();

    if (input) {
      input.dispatchEvent(new Event('blur'));
      fixture.detectChanges();
    }

    expect(createSpy).not.toHaveBeenCalled();
  });

  it('should render deletion indicator when deletingChartIdProgress matches chart ID', () => {
    fixture.componentRef.setInput('deletingChartIdProgress', '1');
    fixture.detectChanges();

    const indicator = fixture.nativeElement.querySelector('#deleting-indicator-1');
    expect(indicator).not.toBeNull();
    expect(indicator.textContent).toContain('Deleting...');
  });

  it('should emit toggleLayoutMode when toggle layout button is clicked', () => {
    const toggleSpy = vi.spyOn(component.toggleLayoutMode, 'emit');
    const toggleBtn: HTMLButtonElement = fixture.nativeElement.querySelector('#btn-toggle-layout');
    expect(toggleBtn).not.toBeNull();
    toggleBtn.click();
    expect(toggleSpy).toHaveBeenCalled();
  });

  it('should emit startReview when review button is clicked and enabled', () => {
    const reviewSpy = vi.spyOn(component.startReview, 'emit');
    fixture.componentRef.setInput('canReview', true);
    fixture.detectChanges();

    const reviewBtn: HTMLButtonElement = fixture.nativeElement.querySelector('#btn-review-tasks');
    expect(reviewBtn).not.toBeNull();
    expect(reviewBtn.disabled).toBe(false);
    reviewBtn.click();
    expect(reviewSpy).toHaveBeenCalled();
  });

  it('should emit startQuadrantReview when quadrant review button is clicked and enabled', () => {
    const quadrantReviewSpy = vi.spyOn(component.startQuadrantReview, 'emit');
    fixture.componentRef.setInput('canReview', true);
    fixture.detectChanges();

    const quadrantReviewBtn: HTMLButtonElement =
      fixture.nativeElement.querySelector('#btn-review-quadrants');
    expect(quadrantReviewBtn).not.toBeNull();
    expect(quadrantReviewBtn.disabled).toBe(false);
    quadrantReviewBtn.click();
    expect(quadrantReviewSpy).toHaveBeenCalled();
  });

  it('should emit startSortReview when sort review button is clicked and enabled', () => {
    const sortReviewSpy = vi.spyOn(component.startSortReview, 'emit');
    fixture.componentRef.setInput('canReview', true);
    fixture.detectChanges();

    const sortReviewBtn: HTMLButtonElement =
      fixture.nativeElement.querySelector('#btn-review-sort');
    expect(sortReviewBtn).not.toBeNull();
    expect(sortReviewBtn.disabled).toBe(false);
    sortReviewBtn.click();
    expect(sortReviewSpy).toHaveBeenCalled();
  });

  it('should render the network status indicator in the sidebar footer', () => {
    const footer: HTMLElement | null = fixture.nativeElement.querySelector('.sidebar-footer');
    expect(footer).not.toBeNull();
    expect(footer?.querySelector('app-network-status-indicator')).not.toBeNull();
  });
});
