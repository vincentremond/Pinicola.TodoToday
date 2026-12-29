import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TodoItemComponent } from './todo-item';
import { TodoItem, TodoItemStatus } from '../../models/chart.model';
import { vi, describe, beforeEach, it, expect } from 'vitest';

import { STATUS_ICONS } from '../../constants/icons.constants';

describe('TodoItemComponent', () => {
  let component: TodoItemComponent;
  let fixture: ComponentFixture<TodoItemComponent>;

  const mockItem: TodoItem = {
    id: 'item-1',
    title: 'Test Task',
    description: '',
    dueDate: null,
    status: TodoItemStatus.Active,
    isStarted: false,
    sortOrder: 0,
    createdAt: '2026-01-01T00:00:00Z',
    updatedAt: '2026-01-01T00:00:00Z',
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TodoItemComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(TodoItemComponent);
    component = fixture.componentInstance;
    component.item = { ...mockItem };
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should calculate status class and icon correctly', () => {
    expect(component.statusClass).toBe('status-active');
    expect(component.statusIcon).toBe('');

    component.item.status = TodoItemStatus.Done;
    expect(component.statusClass).toBe('status-done');
    expect(component.statusIcon).toBe(STATUS_ICONS.DONE);
  });

  it('should start and confirm editing title', () => {
    const emitSpy = vi.spyOn(component.updateTitle, 'emit');

    component.startEdit();
    expect(component.isEditing).toBe(true);
    expect(component.editTitle).toBe('Test Task');

    component.editTitle = 'Updated Task Title';
    component.confirmEdit();

    expect(emitSpy).toHaveBeenCalledWith('Updated Task Title');
    expect(component.isEditing).toBe(false);
  });

  it('should cancel edit without emitting', () => {
    const emitSpy = vi.spyOn(component.updateTitle, 'emit');

    component.startEdit();
    component.editTitle = 'Changed Title';
    component.cancelEdit();

    expect(emitSpy).not.toHaveBeenCalled();
    expect(component.isEditing).toBe(false);
  });

  it('should handle keyboard events on title edit input', () => {
    const confirmSpy = vi.spyOn(component, 'confirmEdit');
    const cancelSpy = vi.spyOn(component, 'cancelEdit');

    component.onKeydown(new KeyboardEvent('keydown', { key: 'Enter' }));
    expect(confirmSpy).toHaveBeenCalled();

    component.onKeydown(new KeyboardEvent('keydown', { key: 'Escape' }));
    expect(cancelSpy).toHaveBeenCalled();
  });

  it('should toggle status on click', () => {
    const emitSpy = vi.spyOn(component.updateStatus, 'emit');

    component.toggleStatus(TodoItemStatus.Done);
    expect(emitSpy).toHaveBeenCalledWith(TodoItemStatus.Done);

    // Toggling same status resets to Active
    component.item.status = TodoItemStatus.Done;
    component.toggleStatus(TodoItemStatus.Done);
    expect(emitSpy).toHaveBeenCalledWith(TodoItemStatus.Active);

    // Toggling postponed status on a postponed task resets to Active
    component.item.status = TodoItemStatus.Postponed;
    component.toggleStatus(TodoItemStatus.Postponed);
    expect(emitSpy).toHaveBeenCalledWith(TodoItemStatus.Active);
  });

  it('should handle inline delete confirmation workflow', () => {
    const deleteSpy = vi.spyOn(component.deleteItem, 'emit');

    component.startDelete();
    expect(component.isDeleting).toBe(true);
    expect(deleteSpy).not.toHaveBeenCalled();

    component.cancelDelete();
    expect(component.isDeleting).toBe(false);

    component.startDelete();
    component.confirmDelete();

    expect(deleteSpy).toHaveBeenCalled();
    expect(component.isDeleting).toBe(false);
  });

  it('should only show delete action when isInbox is true', () => {
    fixture.componentRef.setInput('isInbox', true);
    fixture.detectChanges();

    expect(fixture.nativeElement.querySelector('.check-btn')).toBeNull();
    expect(fixture.nativeElement.querySelector('.play-btn')).toBeNull();
    expect(fixture.nativeElement.querySelector('.postponed')).toBeNull();
    expect(fixture.nativeElement.querySelector('.cancelled')).toBeNull();
    expect(fixture.nativeElement.querySelector('.move-bottom')).toBeNull();
    expect(fixture.nativeElement.querySelector('.delete')).not.toBeNull();

    component.startEdit();
    expect(component.isEditing).toBe(false);
  });

  it('should render clickable links and markdown in task title without triggering edit on link dblclick', () => {
    fixture.componentRef.setInput('item', {
      ...mockItem,
      title: 'Review **PR** at [GitHub](https://github.com/example/repo)',
    });
    fixture.detectChanges();

    const strong = fixture.nativeElement.querySelector('.todo-title strong');
    const link = fixture.nativeElement.querySelector('.todo-title a') as HTMLAnchorElement;
    expect(strong?.textContent?.trim()).toBe('PR');
    expect(link).not.toBeNull();
    expect(link.getAttribute('href')).toBe('https://github.com/example/repo');
    expect(link.textContent?.trim()).toBe('GitHub');

    link.dispatchEvent(new MouseEvent('dblclick', { bubbles: true }));
    expect(component.isEditing).toBe(false);
  });

  it('should emit selectItem when clicking the card body but not when clicking action buttons', () => {
    const selectSpy = vi.spyOn(component.selectItem, 'emit');

    const titleEl = fixture.nativeElement.querySelector('.todo-title') as HTMLElement;
    titleEl.click();
    expect(selectSpy).toHaveBeenCalledTimes(1);

    const checkBtn = fixture.nativeElement.querySelector('.check-btn') as HTMLButtonElement;
    checkBtn.click();
    expect(selectSpy).toHaveBeenCalledTimes(1);
  });

  it('should show description and due date indicators when set', () => {
    fixture.componentRef.setInput('item', {
      ...mockItem,
      description: 'Detailed notes',
      dueDate: { date: '2026-12-31', recurrence: null },
    });
    fixture.detectChanges();

    expect(fixture.nativeElement.querySelector('.meta-description-icon')).not.toBeNull();
    expect(fixture.nativeElement.querySelector('.meta-due-badge')).not.toBeNull();
  });
});
