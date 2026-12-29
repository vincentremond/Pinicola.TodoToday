import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TaskDetailsComponent } from './task-details';
import { QUADRANT_CONFIGS, TodoItem, TodoItemStatus } from '../../models/chart.model';
import { vi, describe, beforeEach, it, expect } from 'vitest';

describe('TaskDetailsComponent', () => {
  let component: TaskDetailsComponent;
  let fixture: ComponentFixture<TaskDetailsComponent>;

  const mockItem: TodoItem = {
    id: 'item-1',
    title: 'Prepare release',
    description: 'Check changelog and notes',
    dueDate: '2026-12-31',
    status: TodoItemStatus.Active,
    isStarted: false,
    sortOrder: 0,
    createdAt: '2026-01-01T00:00:00Z',
    updatedAt: '2026-01-01T00:00:00Z',
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TaskDetailsComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(TaskDetailsComponent);
    component = fixture.componentInstance;
    fixture.componentRef.setInput('item', { ...mockItem });
    fixture.componentRef.setInput('quadrantConfig', QUADRANT_CONFIGS[0]);
    fixture.detectChanges();
  });

  it('should create and initialize fields from item', () => {
    expect(component).toBeTruthy();
    expect(component.editTitle).toBe('Prepare release');
    expect(component.editDescription).toBe('Check changelog and notes');
    expect(component.editDueDate).toBe('2026-12-31');
  });

  it('should emit updateDescription when description changes and is saved', () => {
    const spy = vi.spyOn(component.updateDescription, 'emit');

    component.editDescription = 'Updated release notes';
    component.saveDescription();

    expect(spy).toHaveBeenCalledWith('Updated release notes');
  });

  it('should emit updateDueDate when due date changes and emit null when cleared', () => {
    const spy = vi.spyOn(component.updateDueDate, 'emit');

    component.onDueDateChange('2027-01-15');
    expect(spy).toHaveBeenCalledWith('2027-01-15');

    component.clearDueDate();
    expect(component.editDueDate).toBe('');
    expect(spy).toHaveBeenLastCalledWith(null);
  });

  it('should emit closeDetails when close button is clicked', () => {
    const spy = vi.spyOn(component.closeDetails, 'emit');

    const closeBtn: HTMLButtonElement =
      fixture.nativeElement.querySelector('#btn-close-task-details');
    closeBtn.click();

    expect(spy).toHaveBeenCalledTimes(1);
  });

  it('should disable inputs and hide clear button when isReadOnly is true', async () => {
    fixture.componentRef.setInput('isReadOnly', true);
    fixture.detectChanges();
    await fixture.whenStable();
    fixture.detectChanges();

    const titleInput: HTMLInputElement = fixture.nativeElement.querySelector('#task-details-title');
    const dueDateInput: HTMLInputElement =
      fixture.nativeElement.querySelector('#task-details-due-date');
    const descTextarea: HTMLTextAreaElement = fixture.nativeElement.querySelector(
      '#task-details-description',
    );
    const clearBtn = fixture.nativeElement.querySelector('#btn-clear-due-date');

    expect(titleInput.disabled).toBe(true);
    expect(dueDateInput.disabled).toBe(true);
    expect(descTextarea.disabled).toBe(true);
    expect(clearBtn).toBeNull();
  });
});
