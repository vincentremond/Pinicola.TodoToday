import { ComponentFixture, TestBed } from '@angular/core/testing';
import { EisenhowerBoard } from './eisenhower-board';
import { Chart, QuadrantType, TodoItem, TodoItemStatus } from '../../models/chart.model';
import { CdkDragDrop } from '@angular/cdk/drag-drop';
import { vi, describe, beforeEach, it, expect } from 'vitest';

describe('EisenhowerBoard', () => {
  let component: EisenhowerBoard;
  let fixture: ComponentFixture<EisenhowerBoard>;

  const mockItem1: TodoItem = {
    id: 'item-1',
    title: 'Urgent Task',
    description: '',
    dueDate: null,
    status: TodoItemStatus.Active,
    isStarted: false,
    sortOrder: 0,
    createdAt: '2026-01-01T00:00:00Z',
    updatedAt: '2026-01-01T00:00:00Z',
  };

  const mockItem2: TodoItem = {
    id: 'item-2',
    title: 'Task 2',
    description: '',
    dueDate: null,
    status: TodoItemStatus.Active,
    isStarted: false,
    sortOrder: 1,
    createdAt: '2026-01-01T00:00:00Z',
    updatedAt: '2026-01-01T00:00:00Z',
  };

  const mockChart: Chart = {
    id: 'chart-1',
    name: 'My Board',
    createdAt: '2026-01-01T00:00:00Z',
    updatedAt: '2026-01-01T00:00:00Z',
    isReadOnly: false,
    quadrants: {
      urgentImportant: [mockItem1],
      importantNotUrgent: [mockItem2],
      urgentNotImportant: [],
      notUrgentNotImportant: [],
      inbox: [],
    },
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EisenhowerBoard],
    }).compileComponents();

    fixture = TestBed.createComponent(EisenhowerBoard);
    component = fixture.componentInstance;
    component.chart = mockChart;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should retrieve items for a quadrant', () => {
    expect(component.getItems(QuadrantType.UrgentImportant)).toEqual([mockItem1]);
    expect(component.getItems(QuadrantType.UrgentNotImportant)).toEqual([]);
  });

  it('should generate connected lists excluding current quadrant', () => {
    const connected = component.getConnectedLists(QuadrantType.UrgentImportant);
    expect(connected).not.toContain('quadrant-urgentImportant');
    expect(connected).toContain('quadrant-importantNotUrgent');
    expect(connected).toContain('quadrant-urgentNotImportant');
    expect(connected).toContain('quadrant-notUrgentNotImportant');
    expect(connected).toContain('quadrant-inbox');
  });

  it('should render Inbox quadrant column on the right in grid layout', () => {
    const inboxColumn = fixture.nativeElement.querySelector('.inbox-column');
    expect(inboxColumn).toBeTruthy();
    const inboxHeader = inboxColumn.querySelector('#quadrant-header-inbox');
    expect(inboxHeader).toBeTruthy();
    expect(inboxHeader.textContent).toContain('Inbox');
  });

  it('should render task details panel in place of Inbox when an item is selected', () => {
    fixture.componentRef.setInput('selectedItemId', 'item-1');
    fixture.detectChanges();

    const inboxColumn = fixture.nativeElement.querySelector('.inbox-column');
    expect(inboxColumn.querySelector('#quadrant-header-inbox')).toBeNull();
    expect(inboxColumn.querySelector('app-task-details')).not.toBeNull();

    const closeSpy = vi.spyOn(component.selectItem, 'emit');
    const closeBtn: HTMLButtonElement = inboxColumn.querySelector('#btn-close-task-details');
    closeBtn.click();
    expect(closeSpy).toHaveBeenCalledWith(null);
  });

  it('should emit addItem event', () => {
    const addSpy = vi.spyOn(component.addItem, 'emit');
    component.onAddItem(QuadrantType.UrgentImportant, 'New Urgent Task');
    expect(addSpy).toHaveBeenCalledWith({
      quadrant: QuadrantType.UrgentImportant,
      title: 'New Urgent Task',
    });
  });

  it('should emit updateItemStatus event', () => {
    const statusSpy = vi.spyOn(component.updateItemStatus, 'emit');
    component.onUpdateItemStatus('item-1', TodoItemStatus.Done);
    expect(statusSpy).toHaveBeenCalledWith({
      itemId: 'item-1',
      status: TodoItemStatus.Done,
    });
  });

  it('should emit updateItemTitle event', () => {
    const titleSpy = vi.spyOn(component.updateItemTitle, 'emit');
    component.onUpdateItemTitle('item-1', 'New Title');
    expect(titleSpy).toHaveBeenCalledWith({
      itemId: 'item-1',
      title: 'New Title',
    });
  });

  it('should emit deleteItem event', () => {
    const deleteSpy = vi.spyOn(component.deleteItem, 'emit');
    component.onDeleteItem('item-1');
    expect(deleteSpy).toHaveBeenCalledWith('item-1');
  });

  it('should emit reorder event on drop within same list', () => {
    const reorderSpy = vi.spyOn(component.reorder, 'emit');

    const containerData = [...component.chart.quadrants.urgentImportant];
    const event = {
      previousContainer: { data: containerData },
      container: { data: containerData },
      previousIndex: 0,
      currentIndex: 0,
    } as unknown as CdkDragDrop<TodoItem[]>;

    component.onDrop(event);

    expect(reorderSpy).toHaveBeenCalledWith({
      urgentImportant: ['item-1'],
      importantNotUrgent: ['item-2'],
      urgentNotImportant: [],
      notUrgentNotImportant: [],
      inbox: [],
    });
  });

  it('should navigate forward and backward between quadrants on tab navigation', () => {
    component.onNavigateTab(QuadrantType.UrgentImportant, { forward: true });
    expect(component.activeAddingQuadrant).toBe(QuadrantType.ImportantNotUrgent);

    component.onNavigateTab(QuadrantType.ImportantNotUrgent, { forward: true });
    expect(component.activeAddingQuadrant).toBe(QuadrantType.UrgentNotImportant);

    component.onNavigateTab(QuadrantType.UrgentNotImportant, { forward: false });
    expect(component.activeAddingQuadrant).toBe(QuadrantType.ImportantNotUrgent);
  });
});
