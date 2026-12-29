import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Quadrant } from './quadrant';
import { QuadrantConfig, QuadrantType, TodoItem, TodoItemStatus } from '../../models/chart.model';
import { CdkDragDrop } from '@angular/cdk/drag-drop';
import { vi, describe, beforeEach, it, expect } from 'vitest';

describe('QuadrantComponent', () => {
  let component: Quadrant;
  let fixture: ComponentFixture<Quadrant>;

  const mockConfig: QuadrantConfig = {
    key: QuadrantType.UrgentImportant,
    label: 'Do',
    subtitle: 'Urgent & Important',
    icon: '🔥',
    accentColor: '#ef4444',
    accentColorRgb: '239, 68, 68',
  };

  const mockItems: TodoItem[] = [
    {
      id: 'item-1',
      title: 'Task 1',
      description: '',
      dueDate: null,
      status: TodoItemStatus.Active,
      isStarted: false,
      sortOrder: 0,
      createdAt: '2026-01-01T00:00:00Z',
      updatedAt: '2026-01-01T00:00:00Z',
    },
  ];

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Quadrant],
    }).compileComponents();

    fixture = TestBed.createComponent(Quadrant);
    component = fixture.componentInstance;
    component.config = mockConfig;
    component.items = [...mockItems];
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
    expect(component.dropListId).toBe('quadrant-urgentImportant');
  });

  it('should calculate activeCount, completedCount, totalCount, and itemCountDisplay correctly', () => {
    expect(component.activeCount).toBe(1);
    expect(component.completedCount).toBe(0);
    expect(component.totalCount).toBe(1);
    expect(component.itemCountDisplay).not.toBe('1/10');
    expect(component.itemCountDisplay).toBe('0/1');

    component.items = [
      {
        id: '1',
        title: 'A',
        description: '',
        dueDate: null,
        status: TodoItemStatus.Active,
        isStarted: false,
        sortOrder: 0,
        createdAt: '',
        updatedAt: '',
      },
      {
        id: '2',
        title: 'B',
        description: '',
        dueDate: null,
        status: TodoItemStatus.Done,
        isStarted: false,
        sortOrder: 1,
        createdAt: '',
        updatedAt: '',
      },
      {
        id: '3',
        title: 'C',
        description: '',
        dueDate: null,
        status: TodoItemStatus.Postponed,
        isStarted: false,
        sortOrder: 2,
        createdAt: '',
        updatedAt: '',
      },
    ];
    expect(component.activeCount).toBe(1);
    expect(component.completedCount).toBe(2);
    expect(component.totalCount).toBe(3);
    expect(component.itemCountDisplay).toBe('2/3');
  });
  describe('filteredItems', () => {
    const testItems: TodoItem[] = [
      {
        id: '1',
        title: 'Task 1',
        description: '',
        dueDate: null,
        status: TodoItemStatus.Active,
        isStarted: false,
        sortOrder: 0,
        createdAt: '',
        updatedAt: '',
      },
      {
        id: '2',
        title: 'Task 2',
        description: '',
        dueDate: null,
        status: TodoItemStatus.Postponed,
        isStarted: false,
        sortOrder: 1,
        createdAt: '',
        updatedAt: '',
      },
      {
        id: '3',
        title: 'Another task',
        description: '',
        dueDate: null,
        status: TodoItemStatus.Active,
        isStarted: false,
        sortOrder: 2,
        createdAt: '',
        updatedAt: '',
      },
    ];

    beforeEach(() => {
      component.items = testItems;
    });

    it('should return all items when no search query and filterActiveOnly is false', () => {
      component.searchQuery = '';
      component.filterActiveOnly = false;
      expect(component.filteredItems.length).toBe(3);
    });

    it('should filter items by case-insensitive search query', () => {
      component.searchQuery = 'task';
      expect(component.filteredItems.length).toBe(3);

      component.searchQuery = 'another';
      expect(component.filteredItems.length).toBe(1);
      expect(component.filteredItems[0].title).toBe('Another task');
    });

    it('should return only active items when filterActiveOnly is true', () => {
      component.searchQuery = '';
      component.filterActiveOnly = true;
      expect(component.filteredItems.length).toBe(2);
      expect(component.filteredItems[0].id).toBe('1');
      expect(component.filteredItems[1].id).toBe('3');
    });

    it('should bypass filterActiveOnly and search all items if a search query is active', () => {
      component.filterActiveOnly = true;
      component.searchQuery = 'Task 2';
      expect(component.filteredItems.length).toBe(1);
      expect(component.filteredItems[0].title).toBe('Task 2');
    });
  });

  it('should handle start, confirm, and cancel adding items', () => {
    const addSpy = vi.spyOn(component.addItem, 'emit');

    component.startAdd();
    expect(component.isAdding).toBe(true);
    expect(component.newItemTitle).toBe('');

    component.newItemTitle = '  New Quadrant Item  ';
    component.confirmAdd();

    expect(addSpy).toHaveBeenCalledWith('New Quadrant Item');
    expect(component.isAdding).toBe(false);
  });

  it('should not add item or close input on blur', () => {
    const addSpy = vi.spyOn(component.addItem, 'emit');

    const addBtn: HTMLButtonElement = fixture.nativeElement.querySelector(
      '#btn-add-item-urgentImportant',
    );
    addBtn.click();
    fixture.detectChanges();

    const input: HTMLInputElement = fixture.nativeElement.querySelector(
      '#input-add-item-urgentImportant',
    );
    expect(input).toBeTruthy();

    input.value = 'Draft task';
    input.dispatchEvent(new Event('input'));
    fixture.detectChanges();

    input.dispatchEvent(new FocusEvent('blur'));
    fixture.detectChanges();

    expect(addSpy).not.toHaveBeenCalled();
    expect(component.isAdding).toBe(true);
    expect(component.newItemTitle).toBe('Draft task');
  });

  it('should confirm adding item when clicking confirm button and disable it when empty', () => {
    const addSpy = vi.spyOn(component.addItem, 'emit');

    const addBtn: HTMLButtonElement = fixture.nativeElement.querySelector(
      '#btn-add-item-urgentImportant',
    );
    addBtn.click();
    fixture.detectChanges();

    const confirmBtn: HTMLButtonElement = fixture.nativeElement.querySelector(
      '#btn-confirm-add-item-urgentImportant',
    );
    expect(confirmBtn).toBeTruthy();
    expect(confirmBtn.disabled).toBe(true);

    const input: HTMLInputElement = fixture.nativeElement.querySelector(
      '#input-add-item-urgentImportant',
    );
    input.value = 'Confirmed via button';
    input.dispatchEvent(new Event('input'));
    fixture.detectChanges();
    expect(confirmBtn.disabled).toBe(false);

    confirmBtn.click();
    fixture.detectChanges();

    expect(addSpy).toHaveBeenCalledWith('Confirmed via button');
    expect(component.isAdding).toBe(false);
    expect(component.newItemTitle).toBe('');
  });

  it('should cancel adding item when clicking cancel button', () => {
    const addSpy = vi.spyOn(component.addItem, 'emit');

    const addBtn: HTMLButtonElement = fixture.nativeElement.querySelector(
      '#btn-add-item-urgentImportant',
    );
    addBtn.click();
    fixture.detectChanges();

    const input: HTMLInputElement = fixture.nativeElement.querySelector(
      '#input-add-item-urgentImportant',
    );
    input.value = 'Cancelled task';
    input.dispatchEvent(new Event('input'));
    fixture.detectChanges();

    const cancelBtn: HTMLButtonElement = fixture.nativeElement.querySelector(
      '#btn-cancel-add-item-urgentImportant',
    );
    expect(cancelBtn).toBeTruthy();

    cancelBtn.click();
    fixture.detectChanges();

    expect(addSpy).not.toHaveBeenCalled();
    expect(component.isAdding).toBe(false);
    expect(component.newItemTitle).toBe('');
  });

  it('should ignore Alt+Tab and Ctrl+Tab while adding an item', () => {
    const addSpy = vi.spyOn(component.addItem, 'emit');
    const navSpy = vi.spyOn(component.navigateTab, 'emit');

    component.startAdd();
    component.newItemTitle = 'In progress';

    component.onKeydown(new KeyboardEvent('keydown', { key: 'Tab', altKey: true }));
    component.onKeydown(new KeyboardEvent('keydown', { key: 'Tab', ctrlKey: true }));

    expect(addSpy).not.toHaveBeenCalled();
    expect(navSpy).not.toHaveBeenCalled();
    expect(component.isAdding).toBe(true);
    expect(component.newItemTitle).toBe('In progress');
  });

  it('should keep adding mode open on Enter keydown with non-empty title', () => {
    const addSpy = vi.spyOn(component.addItem, 'emit');

    component.startAdd();
    component.newItemTitle = 'Rapid Task';
    const event = new KeyboardEvent('keydown', { key: 'Enter' });
    const preventDefaultSpy = vi.spyOn(event, 'preventDefault');

    component.onKeydown(event);

    expect(preventDefaultSpy).toHaveBeenCalled();
    expect(addSpy).toHaveBeenCalledWith('Rapid Task');
    expect(component.newItemTitle).toBe('');
    expect(component.isAdding).toBe(true);
  });

  it('should cancel adding mode on Escape keydown', () => {
    component.startAdd();
    component.newItemTitle = 'Draft';

    const event = new KeyboardEvent('keydown', { key: 'Escape' });
    component.onKeydown(event);

    expect(component.isAdding).toBe(false);
    expect(component.newItemTitle).toBe('');
  });

  it('should emit navigateTab event on Tab keydown', () => {
    const navSpy = vi.spyOn(component.navigateTab, 'emit');

    component.startAdd();
    const event = new KeyboardEvent('keydown', { key: 'Tab', shiftKey: false });
    const preventDefaultSpy = vi.spyOn(event, 'preventDefault');

    component.onKeydown(event);

    expect(preventDefaultSpy).toHaveBeenCalled();
    expect(navSpy).toHaveBeenCalledWith({ forward: true });
    expect(component.isAdding).toBe(false);
  });

  it('should pass forward drop, status, title, and delete events', () => {
    const dropSpy = vi.spyOn(component.dropped, 'emit');
    const statusSpy = vi.spyOn(component.updateItemStatus, 'emit');
    const titleSpy = vi.spyOn(component.updateItemTitle, 'emit');
    const deleteSpy = vi.spyOn(component.deleteItem, 'emit');

    const fakeDrop = {} as CdkDragDrop<TodoItem[]>;
    component.onDrop(fakeDrop);
    expect(dropSpy).toHaveBeenCalledWith(fakeDrop);

    component.onUpdateStatus('item-1', TodoItemStatus.Done);
    expect(statusSpy).toHaveBeenCalledWith({
      itemId: 'item-1',
      status: TodoItemStatus.Done,
    });

    component.onUpdateTitle('item-1', 'Renamed Task');
    expect(titleSpy).toHaveBeenCalledWith({
      itemId: 'item-1',
      title: 'Renamed Task',
    });

    component.onDeleteItem('item-1');
    expect(deleteSpy).toHaveBeenCalledWith('item-1');
  });

  it('should emit sortQuadrant when sort button is clicked', () => {
    const sortSpy = vi.spyOn(component.sortQuadrant, 'emit');
    component.onSortQuadrant(new Event('click'));
    expect(sortSpy).toHaveBeenCalled();
  });

  it('should hide sort button and show total count for Inbox quadrant', () => {
    component.config = {
      key: QuadrantType.Inbox,
      label: 'Inbox',
      subtitle: 'Triage Later',
      icon: '📥',
      accentColor: '#38bdf8',
      accentColorRgb: '56, 189, 248',
    };
    component.items = [
      { ...mockItems[0], id: '1' },
      { ...mockItems[0], id: '2' },
    ];
    fixture.detectChanges();

    expect(component.isInbox).toBe(true);
    expect(component.itemCountDisplay).toBe('2');
    expect(fixture.nativeElement.querySelector('#btn-sort-quadrant-inbox')).toBeNull();
  });
});
