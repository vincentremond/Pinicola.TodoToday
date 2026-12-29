import { ComponentFixture, TestBed } from '@angular/core/testing';
import { App } from './app';
import { ApiService } from './services/api.service';
import { Location } from '@angular/common';
import { of, throwError } from 'rxjs';
import {
  Chart,
  ChartSummary,
  TodoItem,
  TodoItemStatus,
  QuadrantType,
  RecurrencePattern,
} from './models/chart.model';
import { vi, describe, beforeEach, it, expect } from 'vitest';

describe('App Component', () => {
  let component: App;
  let fixture: ComponentFixture<App>;
  let apiServiceMock: Partial<Record<keyof ApiService, ReturnType<typeof vi.fn>>>;
  let locationMock: Partial<Record<keyof Location, ReturnType<typeof vi.fn>>>;

  const mockSummaries: ChartSummary[] = [
    {
      id: '1',
      name: 'Work',
      createdAt: '2026-01-01T00:00:00Z',
      updatedAt: '2026-01-01T00:00:00Z',
      isReadOnly: false,
      itemCount: 2,
      activeItemCount: 1,
    },
  ];

  const mockChart: Chart = {
    id: '1',
    name: 'Work',
    createdAt: '2026-01-01T00:00:00Z',
    updatedAt: '2026-01-01T00:00:00Z',
    isReadOnly: false,
    quadrants: {
      urgentImportant: [],
      importantNotUrgent: [],
      urgentNotImportant: [],
      notUrgentNotImportant: [],
      inbox: [],
    },
  };

  beforeEach(async () => {
    apiServiceMock = {
      listCharts: vi.fn().mockReturnValue(of(mockSummaries)),
      getChart: vi.fn().mockReturnValue(of(mockChart)),
      createChart: vi.fn(),
      updateChart: vi.fn(),
      deleteChart: vi.fn(),
      createTodoItem: vi.fn(),
      updateTodoItem: vi.fn(),
      deleteTodoItem: vi.fn(),
      moveTodoItem: vi.fn(),
      reorderItems: vi.fn(),
    };

    locationMock = {
      path: vi.fn().mockReturnValue(''),
      go: vi.fn(),
      subscribe: vi.fn(),
    };

    await TestBed.configureTestingModule({
      imports: [App],
      providers: [
        { provide: ApiService, useValue: apiServiceMock },
        { provide: Location, useValue: locationMock },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(App);
    component = fixture.componentInstance;
  });

  it('should create the app', () => {
    expect(component).toBeTruthy();
  });

  it('should load charts on init and select first chart if no URL id', () => {
    fixture.detectChanges(); // triggers ngOnInit

    expect(apiServiceMock.listCharts).toHaveBeenCalled();
    expect(apiServiceMock.getChart).toHaveBeenCalledWith('1');
    expect(component.charts).toEqual(mockSummaries);
    expect(component.activeChart).toEqual(mockChart);
  });

  it('should fallback to selecting first chart if URL contains invalid or non-existent chart ID', () => {
    locationMock.path?.mockReturnValue('/chart/stale-deleted-id');
    fixture.detectChanges(); // triggers ngOnInit

    expect(apiServiceMock.listCharts).toHaveBeenCalled();
    expect(apiServiceMock.getChart).toHaveBeenCalledWith('1');
    expect(component.charts).toEqual(mockSummaries);
    expect(component.activeChart).toEqual(mockChart);
  });

  it('should handle error when loading charts fails', () => {
    apiServiceMock.listCharts?.mockReturnValue(throwError(() => new Error('API down')));
    fixture.detectChanges();

    expect(component.error).toBe('Failed to load charts. Is the API running?');
  });

  it('should create a new chart and select it', () => {
    const newChart: Chart = { ...mockChart, id: '2', name: 'New Board' };
    apiServiceMock.createChart?.mockReturnValue(of(newChart));
    apiServiceMock.getChart?.mockReturnValue(of(newChart));

    fixture.detectChanges();
    component.createChart('New Board');

    expect(apiServiceMock.createChart).toHaveBeenCalledWith({ name: 'New Board' });
    expect(component.activeChart?.id).toBe('2');
  });

  it('should rename active chart', () => {
    apiServiceMock.updateChart?.mockReturnValue(of({ ...mockChart, name: 'Renamed' }));
    fixture.detectChanges();

    component.renameChart({ id: '1', name: 'Renamed' });

    expect(apiServiceMock.updateChart).toHaveBeenCalledWith('1', 'Renamed');
    expect(component.activeChart?.name).toBe('Renamed');
  });

  it('should delete active chart and navigate', () => {
    fixture.detectChanges(); // loads initial chart ('1')
    expect(component.activeChart?.id).toBe('1');

    apiServiceMock.deleteChart?.mockReturnValue(of(undefined));
    apiServiceMock.listCharts?.mockReturnValue(of([]));

    component.deleteChart('1');

    expect(apiServiceMock.deleteChart).toHaveBeenCalledWith('1');
    expect(locationMock.go).toHaveBeenCalledWith('/');
    expect(component.activeChart).toBeNull();
  });

  it('should add item and refresh active chart', () => {
    const mockItem: TodoItem = {
      id: 'i1',
      title: 'Item 1',
      description: '',
      dueDate: null,
      status: TodoItemStatus.Active,
      isStarted: false,
      sortOrder: 0,
      createdAt: '2026-01-01T00:00:00Z',
      updatedAt: '2026-01-01T00:00:00Z',
    };
    apiServiceMock.createTodoItem?.mockReturnValue(of(mockItem));
    fixture.detectChanges();

    component.addItem({ quadrant: QuadrantType.UrgentImportant, title: 'Item 1' });

    expect(apiServiceMock.createTodoItem).toHaveBeenCalledWith('1', {
      title: 'Item 1',
      quadrant: QuadrantType.UrgentImportant,
    });
  });

  it('should update item status and title', () => {
    const mockItem: TodoItem = {
      id: 'i1',
      title: 'Item 1',
      description: '',
      dueDate: null,
      status: TodoItemStatus.Done,
      isStarted: false,
      sortOrder: 0,
      createdAt: '2026-01-01T00:00:00Z',
      updatedAt: '2026-01-01T00:00:00Z',
    };
    apiServiceMock.updateTodoItem?.mockReturnValue(of(mockItem));
    fixture.detectChanges();

    component.updateItemStatus({ itemId: 'i1', status: TodoItemStatus.Done });
    expect(apiServiceMock.updateTodoItem).toHaveBeenCalledWith('1', 'i1', {
      status: TodoItemStatus.Done,
    });

    component.updateItemTitle({ itemId: 'i1', title: 'Updated' });
    expect(apiServiceMock.updateTodoItem).toHaveBeenCalledWith('1', 'i1', {
      title: 'Updated',
    });

    component.updateItemDescription({ itemId: 'i1', description: 'Some notes' });
    expect(apiServiceMock.updateTodoItem).toHaveBeenCalledWith('1', 'i1', {
      description: 'Some notes',
    });

    component.updateItemDueDate({
      itemId: 'i1',
      dueDate: {
        date: '2026-12-31',
        recurrence: { pattern: RecurrencePattern.Weekly, interval: 2, offset: null },
      },
    });
    expect(apiServiceMock.updateTodoItem).toHaveBeenCalledWith('1', 'i1', {
      dueDate: {
        date: '2026-12-31',
        recurrence: { pattern: RecurrencePattern.Weekly, interval: 2, offset: null },
      },
    });

    component.updateItemDueDate({ itemId: 'i1', dueDate: null });
    expect(apiServiceMock.updateTodoItem).toHaveBeenCalledWith('1', 'i1', {
      clearDueDate: true,
    });
  });

  it('should delete item', () => {
    apiServiceMock.deleteTodoItem?.mockReturnValue(of(undefined));
    fixture.detectChanges();

    component.deleteItem('i1');
    expect(apiServiceMock.deleteTodoItem).toHaveBeenCalledWith('1', 'i1');
  });

  it('should reorder items', () => {
    const reorderReq = {
      urgentImportant: ['i1'],
      importantNotUrgent: [],
      urgentNotImportant: [],
      notUrgentNotImportant: [],
      inbox: [],
    };
    apiServiceMock.reorderItems?.mockReturnValue(of(mockChart));
    fixture.detectChanges();

    component.reorderItems(reorderReq);
    expect(apiServiceMock.reorderItems).toHaveBeenCalledWith('1', reorderReq);
  });

  it('should toggle search visibility on Ctrl+F and focus input', async () => {
    fixture.detectChanges();

    expect(component.isSearchVisible).toBe(false);

    const event = new KeyboardEvent('keydown', { key: 'f', ctrlKey: true });
    vi.spyOn(event, 'preventDefault');

    component.handleKeyboardEvent(event);
    expect(event.preventDefault).toHaveBeenCalled();
    expect(component.isSearchVisible).toBe(true);

    // Give setTimeout time to run for focus
    await new Promise((r) => setTimeout(r, 10));
  });

  it('should close search and clear query on Escape', () => {
    component.isSearchVisible = true;
    component.searchQuery = 'test';

    const event = new KeyboardEvent('keydown', { key: 'Escape' });
    component.handleKeyboardEvent(event);

    expect(component.isSearchVisible).toBe(false);
    expect(component.searchQuery).toBe('');
  });

  it('should start review with active items and handle review decisions', () => {
    const activeItem: TodoItem = {
      id: 'active-1',
      title: 'Review Me',
      description: '',
      dueDate: null,
      status: TodoItemStatus.Active,
      isStarted: false,
      sortOrder: 0,
      createdAt: '2026-01-01T00:00:00Z',
      updatedAt: '2026-01-01T00:00:00Z',
    };
    const doneItem: TodoItem = {
      id: 'done-1',
      title: 'Already Done',
      description: '',
      dueDate: null,
      status: TodoItemStatus.Done,
      isStarted: false,
      sortOrder: 1,
      createdAt: '2026-01-01T00:00:00Z',
      updatedAt: '2026-01-01T00:00:00Z',
    };
    const chartWithItems: Chart = {
      ...mockChart,
      quadrants: {
        urgentImportant: [activeItem, doneItem],
        importantNotUrgent: [],
        urgentNotImportant: [],
        notUrgentNotImportant: [],
        inbox: [],
      },
    };
    apiServiceMock.getChart?.mockReturnValue(of(chartWithItems));
    apiServiceMock.updateTodoItem?.mockReturnValue(
      of({ ...activeItem, status: TodoItemStatus.Postponed }),
    );
    fixture.detectChanges();

    expect(component.canReviewActiveChart).toBe(true);
    component.startReview();
    expect(component.isReviewOpen).toBe(true);
    expect(component.reviewItems.length).toBe(1);
    expect(component.reviewItems[0].item.id).toBe('active-1');

    // Decision with status update (postpone)
    component.onReviewDecision({
      itemId: 'active-1',
      decision: 'postpone',
      status: TodoItemStatus.Postponed,
    });
    expect(apiServiceMock.updateTodoItem).toHaveBeenCalledWith('1', 'active-1', {
      status: TodoItemStatus.Postponed,
    });

    // Decision without status update (skip)
    apiServiceMock.updateTodoItem?.mockClear();
    component.onReviewDecision({
      itemId: 'active-1',
      decision: 'skip',
    });
    expect(apiServiceMock.updateTodoItem).not.toHaveBeenCalled();

    component.closeReview();
    expect(component.isReviewOpen).toBe(false);
  });

  it('should start quadrant review and move item only when quadrant changes', () => {
    const activeItem: TodoItem = {
      id: 'active-1',
      title: 'Review Quadrant',
      description: '',
      dueDate: null,
      status: TodoItemStatus.Active,
      isStarted: false,
      sortOrder: 0,
      createdAt: '2026-01-01T00:00:00Z',
      updatedAt: '2026-01-01T00:00:00Z',
    };
    const chartWithItems: Chart = {
      ...mockChart,
      quadrants: {
        urgentImportant: [activeItem],
        importantNotUrgent: [],
        urgentNotImportant: [],
        notUrgentNotImportant: [],
        inbox: [],
      },
    };
    const updatedChart: Chart = {
      ...mockChart,
      quadrants: {
        urgentImportant: [],
        importantNotUrgent: [activeItem],
        urgentNotImportant: [],
        notUrgentNotImportant: [],
        inbox: [],
      },
    };
    apiServiceMock.getChart?.mockReturnValue(of(chartWithItems));
    apiServiceMock.moveTodoItem?.mockReturnValue(of(updatedChart));
    fixture.detectChanges();

    component.startReview('quadrant');
    expect(component.isReviewOpen).toBe(true);
    expect(component.reviewMode).toBe('quadrant');

    // Kept in same quadrant -> does not call moveTodoItem
    component.onQuadrantReviewDecision({
      itemId: 'active-1',
      fromQuadrant: QuadrantType.UrgentImportant,
      toQuadrant: QuadrantType.UrgentImportant,
      changed: false,
    });
    expect(apiServiceMock.moveTodoItem).not.toHaveBeenCalled();

    // Moved to different quadrant -> calls moveTodoItem
    component.onQuadrantReviewDecision({
      itemId: 'active-1',
      fromQuadrant: QuadrantType.UrgentImportant,
      toQuadrant: QuadrantType.ImportantNotUrgent,
      changed: true,
    });
    expect(apiServiceMock.moveTodoItem).toHaveBeenCalledWith('1', 'active-1', {
      targetQuadrant: QuadrantType.ImportantNotUrgent,
      targetIndex: 9999,
    });
    expect(component.activeChart).toEqual(updatedChart);
  });

  it('should start sort review and persist sorted quadrant items while preserving non-active items', () => {
    const active1: TodoItem = {
      id: 'a-1',
      title: 'Task 1',
      description: '',
      dueDate: null,
      status: TodoItemStatus.Active,
      isStarted: false,
      sortOrder: 0,
      createdAt: '2026-01-01T00:00:00Z',
      updatedAt: '2026-01-01T00:00:00Z',
    };
    const active2: TodoItem = {
      id: 'a-2',
      title: 'Task 2',
      description: '',
      dueDate: null,
      status: TodoItemStatus.Active,
      isStarted: false,
      sortOrder: 1,
      createdAt: '2026-01-01T00:00:00Z',
      updatedAt: '2026-01-01T00:00:00Z',
    };
    const done1: TodoItem = {
      id: 'd-1',
      title: 'Done Task',
      description: '',
      dueDate: null,
      status: TodoItemStatus.Done,
      isStarted: false,
      sortOrder: 2,
      createdAt: '2026-01-01T00:00:00Z',
      updatedAt: '2026-01-01T00:00:00Z',
    };
    const chartWithItems: Chart = {
      ...mockChart,
      quadrants: {
        urgentImportant: [active1, active2, done1],
        importantNotUrgent: [],
        urgentNotImportant: [],
        notUrgentNotImportant: [],
        inbox: [],
      },
    };
    apiServiceMock.getChart?.mockReturnValue(of(chartWithItems));
    apiServiceMock.reorderItems?.mockReturnValue(of(chartWithItems));
    fixture.detectChanges();

    component.startReview('sort', QuadrantType.UrgentImportant);
    expect(component.isReviewOpen).toBe(true);
    expect(component.reviewMode).toBe('sort');
    expect(component.initialSortQuadrant).toBe(QuadrantType.UrgentImportant);

    component.onQuadrantSorted({
      quadrant: QuadrantType.UrgentImportant,
      sortedItemIds: ['a-2', 'a-1'],
    });

    expect(apiServiceMock.reorderItems).toHaveBeenCalledWith('1', {
      urgentImportant: ['a-2', 'a-1', 'd-1'],
      importantNotUrgent: [],
      urgentNotImportant: [],
      notUrgentNotImportant: [],
      inbox: [],
    });
  });
});
