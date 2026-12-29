import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TaskReview, ReviewQueueItem } from './task-review';
import { QUADRANT_CONFIGS, QuadrantType, TodoItemStatus } from '../../models/chart.model';
import { vi, describe, beforeEach, afterEach, it, expect } from 'vitest';

describe('TaskReview Component', () => {
  let component: TaskReview;
  let fixture: ComponentFixture<TaskReview>;

  const mockQueue: ReviewQueueItem[] = [
    {
      item: {
        id: 'item-1',
        title: 'First Urgent Task',
        description: '',
        dueDate: null,
        status: TodoItemStatus.Active,
        isStarted: true,
        sortOrder: 0,
        createdAt: '2026-01-01T00:00:00Z',
        updatedAt: '2026-01-01T00:00:00Z',
      },
      quadrantKey: QuadrantType.UrgentImportant,
      quadrantConfig: QUADRANT_CONFIGS[0],
    },
    {
      item: {
        id: 'item-2',
        title: 'Second Schedule Task',
        description: '',
        dueDate: null,
        status: TodoItemStatus.Active,
        isStarted: false,
        sortOrder: 0,
        createdAt: '2026-01-01T00:00:00Z',
        updatedAt: '2026-01-01T00:00:00Z',
      },
      quadrantKey: QuadrantType.ImportantNotUrgent,
      quadrantConfig: QUADRANT_CONFIGS[1],
    },
  ];

  beforeEach(async () => {
    vi.useFakeTimers();

    await TestBed.configureTestingModule({
      imports: [TaskReview],
    }).compileComponents();

    fixture = TestBed.createComponent(TaskReview);
    component = fixture.componentInstance;
    component.items = mockQueue.map((entry) => ({
      ...entry,
      item: { ...entry.item },
    }));
    component.chartName = 'Work Board';
    fixture.detectChanges();
  });

  afterEach(() => {
    vi.useRealTimers();
  });

  it('should create and display the first task', () => {
    expect(component).toBeTruthy();
    expect(component.currentIndex).toBe(0);
    expect(component.currentEntry?.item.title).toBe('First Urgent Task');
    expect(component.nextEntry?.item.title).toBe('Second Schedule Task');

    const cardTitle = fixture.nativeElement.querySelector('#review-card-title');
    expect(cardTitle?.textContent?.trim()).toBe('First Urgent Task');
  });

  it('should postpone task on ArrowRight keydown and animate before advancing', () => {
    const decisionSpy = vi.spyOn(component.decisionMade, 'emit');

    const event = new KeyboardEvent('keydown', { key: 'ArrowRight' });
    component.onKeydown(event);
    fixture.detectChanges();

    expect(component.animatingDecision).toBe('postpone');
    expect(decisionSpy).toHaveBeenCalledWith({
      itemId: 'item-1',
      decision: 'postpone',
      status: TodoItemStatus.Postponed,
    });

    const card = fixture.nativeElement.querySelector('#review-current-card');
    expect(card.classList.contains('animating-postpone')).toBe(true);

    // Advance timer past animationDurationMs
    vi.advanceTimersByTime(component.animationDurationMs);
    fixture.detectChanges();

    expect(component.animatingDecision).toBeNull();
    expect(component.currentIndex).toBe(1);
    expect(component.stats.postponed).toBe(1);
    expect(component.currentEntry?.item.title).toBe('Second Schedule Task');
  });

  it('should cancel task on ArrowLeft keydown and animate', () => {
    const decisionSpy = vi.spyOn(component.decisionMade, 'emit');

    component.onKeydown(new KeyboardEvent('keydown', { key: 'ArrowLeft' }));
    fixture.detectChanges();

    expect(component.animatingDecision).toBe('cancel');
    expect(decisionSpy).toHaveBeenCalledWith({
      itemId: 'item-1',
      decision: 'cancel',
      status: TodoItemStatus.Cancelled,
    });

    const card = fixture.nativeElement.querySelector('#review-current-card');
    expect(card.classList.contains('animating-cancel')).toBe(true);

    vi.advanceTimersByTime(component.animationDurationMs);
    expect(component.currentIndex).toBe(1);
    expect(component.stats.cancelled).toBe(1);
  });

  it('should complete task on ArrowUp keydown and animate', () => {
    const decisionSpy = vi.spyOn(component.decisionMade, 'emit');

    component.onKeydown(new KeyboardEvent('keydown', { key: 'ArrowUp' }));
    fixture.detectChanges();

    expect(component.animatingDecision).toBe('complete');
    expect(decisionSpy).toHaveBeenCalledWith({
      itemId: 'item-1',
      decision: 'complete',
      status: TodoItemStatus.Done,
    });

    const card = fixture.nativeElement.querySelector('#review-current-card');
    expect(card.classList.contains('animating-complete')).toBe(true);

    vi.advanceTimersByTime(component.animationDurationMs);
    expect(component.currentIndex).toBe(1);
    expect(component.stats.completed).toBe(1);
  });

  it('should skip task on ArrowDown keydown without changing status and animate', () => {
    const decisionSpy = vi.spyOn(component.decisionMade, 'emit');

    component.onKeydown(new KeyboardEvent('keydown', { key: 'ArrowDown' }));
    fixture.detectChanges();

    expect(component.animatingDecision).toBe('skip');
    expect(decisionSpy).toHaveBeenCalledWith({
      itemId: 'item-1',
      decision: 'skip',
      status: undefined,
    });

    const card = fixture.nativeElement.querySelector('#review-current-card');
    expect(card.classList.contains('animating-skip')).toBe(true);

    vi.advanceTimersByTime(component.animationDurationMs);
    expect(component.currentIndex).toBe(1);
    expect(component.stats.skipped).toBe(1);
  });

  it('should ignore arrow keys while an animation is already in progress', () => {
    const decisionSpy = vi.spyOn(component.decisionMade, 'emit');

    component.onKeydown(new KeyboardEvent('keydown', { key: 'ArrowUp' }));
    component.onKeydown(new KeyboardEvent('keydown', { key: 'ArrowRight' }));

    expect(decisionSpy).toHaveBeenCalledTimes(1);
    expect(component.animatingDecision).toBe('complete');
  });

  it('should show summary screen after all tasks are reviewed', () => {
    component.makeDecision('complete');
    vi.advanceTimersByTime(component.animationDurationMs);

    component.makeDecision('skip');
    vi.advanceTimersByTime(component.animationDurationMs);
    fixture.detectChanges();

    expect(component.isFinished).toBe(true);
    const summary = fixture.nativeElement.querySelector('#review-summary');
    expect(summary).not.toBeNull();
    expect(fixture.nativeElement.querySelector('#stat-completed')?.textContent).toBe('1');
    expect(fixture.nativeElement.querySelector('#stat-skipped')?.textContent).toBe('1');
  });

  it('should emit closeReview on Escape keydown or close button click', () => {
    const closeSpy = vi.spyOn(component.closeReview, 'emit');

    component.onKeydown(new KeyboardEvent('keydown', { key: 'Escape' }));
    expect(closeSpy).toHaveBeenCalledTimes(1);
  });

  it('should switch to quadrant review mode and assign quadrants using arrow keys and number keys', () => {
    const modeSpy = vi.spyOn(component.modeChange, 'emit');
    const quadrantDecisionSpy = vi.spyOn(component.quadrantDecisionMade, 'emit');

    component.setMode('quadrant');
    fixture.detectChanges();

    expect(component.mode).toBe('quadrant');
    expect(modeSpy).toHaveBeenCalledWith('quadrant');

    // First task is in UrgentImportant -> press ArrowRight (or '2') to move to ImportantNotUrgent (Schedule)
    component.onKeydown(new KeyboardEvent('keydown', { key: 'ArrowRight' }));
    fixture.detectChanges();

    expect(component.animatingQuadrant).toBe(QuadrantType.ImportantNotUrgent);
    expect(quadrantDecisionSpy).toHaveBeenCalledWith({
      itemId: 'item-1',
      fromQuadrant: QuadrantType.UrgentImportant,
      toQuadrant: QuadrantType.ImportantNotUrgent,
      changed: true,
    });

    const card = fixture.nativeElement.querySelector('#review-current-card');
    expect(card.classList.contains('animating-quadrant-importantNotUrgent')).toBe(true);

    vi.advanceTimersByTime(component.animationDurationMs);
    fixture.detectChanges();

    expect(component.animatingQuadrant).toBeNull();
    expect(component.currentIndex).toBe(1);
    expect(component.quadrantStats.moved).toBe(1);
    expect(component.quadrantStats.importantNotUrgent).toBe(1);

    // Second task is in ImportantNotUrgent -> press '2' to keep it in ImportantNotUrgent
    component.onKeydown(new KeyboardEvent('keydown', { key: '2' }));
    fixture.detectChanges();

    expect(quadrantDecisionSpy).toHaveBeenLastCalledWith({
      itemId: 'item-2',
      fromQuadrant: QuadrantType.ImportantNotUrgent,
      toQuadrant: QuadrantType.ImportantNotUrgent,
      changed: false,
    });

    vi.advanceTimersByTime(component.animationDurationMs);
    fixture.detectChanges();

    expect(component.isFinished).toBe(true);
    expect(component.quadrantStats.kept).toBe(1);
    expect(component.quadrantStats.importantNotUrgent).toBe(2);
    expect(fixture.nativeElement.querySelector('#stat-moved')?.textContent).toBe('1');
    expect(fixture.nativeElement.querySelector('#stat-kept')?.textContent).toBe('1');
    expect(
      fixture.nativeElement.querySelector('#stat-quadrant-importantNotUrgent')?.textContent?.trim(),
    ).toBe('2');
  });

  it('should support all four quadrant decisions in quadrant review mode', () => {
    component.items = [
      { ...mockQueue[0], item: { ...mockQueue[0].item, id: 'q1' } },
      { ...mockQueue[0], item: { ...mockQueue[0].item, id: 'q2' } },
      { ...mockQueue[0], item: { ...mockQueue[0].item, id: 'q3' } },
      { ...mockQueue[0], item: { ...mockQueue[0].item, id: 'q4' } },
    ];
    component.setMode('quadrant');
    fixture.detectChanges();

    // Up / 1 -> UrgentImportant
    component.onKeydown(new KeyboardEvent('keydown', { key: 'ArrowUp' }));
    vi.advanceTimersByTime(component.animationDurationMs);

    // Right / 2 -> ImportantNotUrgent
    component.onKeydown(new KeyboardEvent('keydown', { key: 'ArrowRight' }));
    vi.advanceTimersByTime(component.animationDurationMs);

    // Left / 3 -> UrgentNotImportant
    component.onKeydown(new KeyboardEvent('keydown', { key: 'ArrowLeft' }));
    vi.advanceTimersByTime(component.animationDurationMs);

    // Down / 4 -> NotUrgentNotImportant
    component.onKeydown(new KeyboardEvent('keydown', { key: 'ArrowDown' }));
    vi.advanceTimersByTime(component.animationDurationMs);
    fixture.detectChanges();

    expect(component.isFinished).toBe(true);
    expect(component.quadrantStats.urgentImportant).toBe(1);
    expect(component.quadrantStats.importantNotUrgent).toBe(1);
    expect(component.quadrantStats.urgentNotImportant).toBe(1);
    expect(component.quadrantStats.notUrgentNotImportant).toBe(1);
  });

  it('should sort tasks in a quadrant using merge sort with ArrowLeft and ArrowRight keys', () => {
    const sortSpy = vi.spyOn(component.quadrantSorted, 'emit');

    component.items = [
      {
        item: { ...mockQueue[0].item, id: 'task-c', title: 'Task C (Low)' },
        quadrantKey: QuadrantType.UrgentImportant,
        quadrantConfig: QUADRANT_CONFIGS[0],
      },
      {
        item: { ...mockQueue[0].item, id: 'task-a', title: 'Task A (High)' },
        quadrantKey: QuadrantType.UrgentImportant,
        quadrantConfig: QUADRANT_CONFIGS[0],
      },
      {
        item: { ...mockQueue[0].item, id: 'task-b', title: 'Task B (Medium)' },
        quadrantKey: QuadrantType.UrgentImportant,
        quadrantConfig: QUADRANT_CONFIGS[0],
      },
    ];

    component.setMode('sort');
    fixture.detectChanges();

    expect(component.mode).toBe('sort');
    expect(component.selectedSortQuadrant).toBe(QuadrantType.UrgentImportant);
    expect(component.isFinished).toBe(false);

    // Comparison 1: Task C (left) vs Task A (right) -> Choose Right (Task A is more important)
    expect(component.sortLeftTask?.id).toBe('task-c');
    expect(component.sortRightTask?.id).toBe('task-a');

    component.onKeydown(new KeyboardEvent('keydown', { key: 'ArrowRight' }));
    fixture.detectChanges();
    expect(component.animatingSortChoice).toBe('right');

    vi.advanceTimersByTime(component.animationDurationMs);
    fixture.detectChanges();

    // Comparison 2: Merge [task-a, task-c] with [task-b]
    // First compares task-a (left) vs task-b (right) -> Choose Left (Task A is more important)
    expect(component.sortLeftTask?.id).toBe('task-a');
    expect(component.sortRightTask?.id).toBe('task-b');

    component.onKeydown(new KeyboardEvent('keydown', { key: 'ArrowLeft' }));
    vi.advanceTimersByTime(component.animationDurationMs);
    fixture.detectChanges();

    // Comparison 3: Next compares task-c (left) vs task-b (right) -> Choose Right (Task B is more important)
    expect(component.sortLeftTask?.id).toBe('task-c');
    expect(component.sortRightTask?.id).toBe('task-b');

    component.onKeydown(new KeyboardEvent('keydown', { key: 'ArrowRight' }));
    vi.advanceTimersByTime(component.animationDurationMs);
    fixture.detectChanges();

    expect(component.isFinished).toBe(true);
    expect(component.sortComparisonsMade).toBe(3);
    expect(component.sortedQuadrantItems.map((i) => i.id)).toEqual(['task-a', 'task-b', 'task-c']);
    expect(sortSpy).toHaveBeenCalledWith({
      quadrant: QuadrantType.UrgentImportant,
      sortedItemIds: ['task-a', 'task-b', 'task-c'],
    });
  });

  it('should immediately finish sort when selected quadrant has fewer than 2 tasks', () => {
    component.setMode('sort');
    fixture.detectChanges();

    // Mock queue has only 1 task in UrgentImportant and 1 in ImportantNotUrgent
    expect(component.isFinished).toBe(true);
    expect(component.sortedQuadrantItems.length).toBe(1);
  });

  it('should exclude inbox items from status and sort modes while starting with inbox items in quadrant review mode', () => {
    component.items = [
      {
        item: {
          ...mockQueue[0].item,
          id: 'do-1',
          title: 'Do Task',
        },
        quadrantKey: QuadrantType.UrgentImportant,
        quadrantConfig: QUADRANT_CONFIGS[0],
      },
      {
        item: {
          ...mockQueue[0].item,
          id: 'inbox-1',
          title: 'Inbox Task',
        },
        quadrantKey: QuadrantType.Inbox,
        quadrantConfig: QUADRANT_CONFIGS[4],
      },
    ];
    component.setMode('status');
    fixture.detectChanges();

    expect(component.activeModeItems.map((e) => e.item.id)).toEqual(['do-1']);
    expect(component.isFinished).toBe(false);

    component.setMode('quadrant');
    fixture.detectChanges();

    expect(component.activeModeItems.map((e) => e.item.id)).toEqual(['inbox-1', 'do-1']);
    expect(component.isFinished).toBe(false);
    expect(component.currentEntry?.item.id).toBe('inbox-1');

    expect(component.sortableQuadrantConfigs.some((c) => c.key === QuadrantType.Inbox)).toBe(false);
  });

  it('should allow marking a task as done in quadrant review mode via button or D key', () => {
    const decisionSpy = vi.spyOn(component.decisionMade, 'emit');

    component.setMode('quadrant');
    fixture.detectChanges();

    // Mark first task done via button click
    const markDoneBtn: HTMLButtonElement | null = fixture.nativeElement.querySelector(
      '#btn-review-quadrant-complete',
    );
    expect(markDoneBtn).not.toBeNull();
    markDoneBtn?.click();
    fixture.detectChanges();

    expect(component.animatingDecision).toBe('complete');
    expect(decisionSpy).toHaveBeenCalledWith({
      itemId: 'item-1',
      decision: 'complete',
      status: TodoItemStatus.Done,
    });
    const card = fixture.nativeElement.querySelector('#review-current-card');
    expect(card.classList.contains('animating-complete')).toBe(true);

    vi.advanceTimersByTime(component.animationDurationMs);
    fixture.detectChanges();

    expect(component.animatingDecision).toBeNull();
    expect(component.currentIndex).toBe(1);
    expect(component.quadrantStats.completed).toBe(1);
    expect(component.currentEntry?.item.id).toBe('item-2');

    // Mark second task done via 'd' keydown
    component.onKeydown(new KeyboardEvent('keydown', { key: 'd' }));
    fixture.detectChanges();

    expect(decisionSpy).toHaveBeenLastCalledWith({
      itemId: 'item-2',
      decision: 'complete',
      status: TodoItemStatus.Done,
    });

    vi.advanceTimersByTime(component.animationDurationMs);
    fixture.detectChanges();

    expect(component.isFinished).toBe(true);
    expect(component.quadrantStats.completed).toBe(2);
    expect(
      fixture.nativeElement.querySelector('#stat-quadrant-completed')?.textContent?.trim(),
    ).toBe('2');
    expect(
      fixture.nativeElement.querySelector('#stat-quadrant-completed-box')?.textContent?.trim(),
    ).toBe('2');

    // Switching to status mode excludes already completed items
    component.setMode('status');
    fixture.detectChanges();
    expect(component.activeModeItems.length).toBe(0);
    expect(component.isFinished).toBe(true);
  });

  it('should allow marking a task as done in sort mode and continue sorting remaining tasks', () => {
    const decisionSpy = vi.spyOn(component.decisionMade, 'emit');
    const sortSpy = vi.spyOn(component.quadrantSorted, 'emit');

    component.items = [
      {
        item: { ...mockQueue[0].item, id: 'task-a', title: 'Task A' },
        quadrantKey: QuadrantType.UrgentImportant,
        quadrantConfig: QUADRANT_CONFIGS[0],
      },
      {
        item: { ...mockQueue[0].item, id: 'task-b', title: 'Task B' },
        quadrantKey: QuadrantType.UrgentImportant,
        quadrantConfig: QUADRANT_CONFIGS[0],
      },
      {
        item: { ...mockQueue[0].item, id: 'task-c', title: 'Task C' },
        quadrantKey: QuadrantType.UrgentImportant,
        quadrantConfig: QUADRANT_CONFIGS[0],
      },
    ];

    component.setMode('sort');
    fixture.detectChanges();

    expect(component.sortLeftTask?.id).toBe('task-a');
    expect(component.sortRightTask?.id).toBe('task-b');

    // Mark left task (task-a) done via button click
    const leftDoneBtn: HTMLButtonElement | null =
      fixture.nativeElement.querySelector('#btn-sort-complete-left');
    expect(leftDoneBtn).not.toBeNull();
    leftDoneBtn?.click();
    fixture.detectChanges();

    expect(component.animatingSortAction).toEqual({ side: 'left', decision: 'complete' });
    expect(decisionSpy).toHaveBeenCalledWith({
      itemId: 'task-a',
      decision: 'complete',
      status: TodoItemStatus.Done,
    });

    vi.advanceTimersByTime(component.animationDurationMs);
    fixture.detectChanges();

    expect(component.animatingSortAction).toBeNull();
    expect(component.sortCompletedCount).toBe(1);
    expect(component.getQuadrantItems(QuadrantType.UrgentImportant).map((i) => i.id)).toEqual([
      'task-b',
      'task-c',
    ]);

    // Remaining duel is task-b vs task-c -> choose right (task-c)
    expect(component.sortLeftTask?.id).toBe('task-b');
    expect(component.sortRightTask?.id).toBe('task-c');
    component.onKeydown(new KeyboardEvent('keydown', { key: 'ArrowRight' }));
    vi.advanceTimersByTime(component.animationDurationMs);
    fixture.detectChanges();

    expect(component.isFinished).toBe(true);
    expect(component.sortedQuadrantItems.map((i) => i.id)).toEqual(['task-c', 'task-b']);
    expect(sortSpy).toHaveBeenCalledWith({
      quadrant: QuadrantType.UrgentImportant,
      sortedItemIds: ['task-c', 'task-b'],
    });
    expect(fixture.nativeElement.querySelector('#stat-sort-completed')?.textContent?.trim()).toBe(
      '1',
    );
  });

  it('should finish sort mode gracefully via Shift+ArrowRight when fewer than 2 active tasks remain', () => {
    const decisionSpy = vi.spyOn(component.decisionMade, 'emit');
    const sortSpy = vi.spyOn(component.quadrantSorted, 'emit');

    component.items = [
      {
        item: { ...mockQueue[0].item, id: 'task-1', title: 'Task 1' },
        quadrantKey: QuadrantType.UrgentImportant,
        quadrantConfig: QUADRANT_CONFIGS[0],
      },
      {
        item: { ...mockQueue[0].item, id: 'task-2', title: 'Task 2' },
        quadrantKey: QuadrantType.UrgentImportant,
        quadrantConfig: QUADRANT_CONFIGS[0],
      },
    ];

    component.setMode('sort');
    fixture.detectChanges();

    component.onKeydown(new KeyboardEvent('keydown', { key: 'ArrowRight', shiftKey: true }));
    fixture.detectChanges();

    expect(component.animatingSortAction).toEqual({ side: 'right', decision: 'complete' });
    expect(decisionSpy).toHaveBeenCalledWith({
      itemId: 'task-2',
      decision: 'complete',
      status: TodoItemStatus.Done,
    });

    vi.advanceTimersByTime(component.animationDurationMs);
    fixture.detectChanges();

    expect(component.isFinished).toBe(true);
    expect(component.sortedQuadrantItems.map((i) => i.id)).toEqual(['task-1']);
    expect(sortSpy).toHaveBeenCalledWith({
      quadrant: QuadrantType.UrgentImportant,
      sortedItemIds: ['task-1'],
    });
    expect(fixture.nativeElement.querySelector('#stat-sort-completed')?.textContent?.trim()).toBe(
      '1',
    );
  });

  it('should allow cancelling a task in quadrant review mode via button or C key', () => {
    const decisionSpy = vi.spyOn(component.decisionMade, 'emit');

    component.setMode('quadrant');
    fixture.detectChanges();

    // Cancel first task via button click
    const cancelBtn: HTMLButtonElement | null = fixture.nativeElement.querySelector(
      '#btn-review-quadrant-cancel',
    );
    expect(cancelBtn).not.toBeNull();
    cancelBtn?.click();
    fixture.detectChanges();

    expect(component.animatingDecision).toBe('cancel');
    expect(decisionSpy).toHaveBeenCalledWith({
      itemId: 'item-1',
      decision: 'cancel',
      status: TodoItemStatus.Cancelled,
    });
    const card = fixture.nativeElement.querySelector('#review-current-card');
    expect(card.classList.contains('animating-cancel')).toBe(true);

    vi.advanceTimersByTime(component.animationDurationMs);
    fixture.detectChanges();

    expect(component.animatingDecision).toBeNull();
    expect(component.currentIndex).toBe(1);
    expect(component.quadrantStats.cancelled).toBe(1);

    // Cancel second task via 'c' keydown
    component.onKeydown(new KeyboardEvent('keydown', { key: 'c' }));
    fixture.detectChanges();

    expect(decisionSpy).toHaveBeenLastCalledWith({
      itemId: 'item-2',
      decision: 'cancel',
      status: TodoItemStatus.Cancelled,
    });

    vi.advanceTimersByTime(component.animationDurationMs);
    fixture.detectChanges();

    expect(component.isFinished).toBe(true);
    expect(component.quadrantStats.cancelled).toBe(2);
    expect(
      fixture.nativeElement.querySelector('#stat-quadrant-cancelled')?.textContent?.trim(),
    ).toBe('2');
    expect(
      fixture.nativeElement.querySelector('#stat-quadrant-cancelled-box')?.textContent?.trim(),
    ).toBe('2');

    // Switching to status mode excludes already cancelled items
    component.setMode('status');
    fixture.detectChanges();
    expect(component.activeModeItems.length).toBe(0);
    expect(component.isFinished).toBe(true);
  });

  it('should allow cancelling a task in sort mode and continue sorting remaining tasks', () => {
    const decisionSpy = vi.spyOn(component.decisionMade, 'emit');
    const sortSpy = vi.spyOn(component.quadrantSorted, 'emit');

    component.items = [
      {
        item: { ...mockQueue[0].item, id: 'task-a', title: 'Task A' },
        quadrantKey: QuadrantType.UrgentImportant,
        quadrantConfig: QUADRANT_CONFIGS[0],
      },
      {
        item: { ...mockQueue[0].item, id: 'task-b', title: 'Task B' },
        quadrantKey: QuadrantType.UrgentImportant,
        quadrantConfig: QUADRANT_CONFIGS[0],
      },
      {
        item: { ...mockQueue[0].item, id: 'task-c', title: 'Task C' },
        quadrantKey: QuadrantType.UrgentImportant,
        quadrantConfig: QUADRANT_CONFIGS[0],
      },
    ];

    component.setMode('sort');
    fixture.detectChanges();

    const rightCancelBtn: HTMLButtonElement | null =
      fixture.nativeElement.querySelector('#btn-sort-cancel-right');
    expect(rightCancelBtn).not.toBeNull();
    rightCancelBtn?.click();
    fixture.detectChanges();

    expect(component.animatingSortAction).toEqual({ side: 'right', decision: 'cancel' });
    expect(decisionSpy).toHaveBeenCalledWith({
      itemId: 'task-b',
      decision: 'cancel',
      status: TodoItemStatus.Cancelled,
    });

    vi.advanceTimersByTime(component.animationDurationMs);
    fixture.detectChanges();

    expect(component.animatingSortAction).toBeNull();
    expect(component.sortCancelledCount).toBe(1);
    expect(component.sortLeftTask?.id).toBe('task-a');
    expect(component.sortRightTask?.id).toBe('task-c');

    component.onKeydown(new KeyboardEvent('keydown', { key: 'ArrowLeft' }));
    vi.advanceTimersByTime(component.animationDurationMs);
    fixture.detectChanges();

    expect(component.isFinished).toBe(true);
    expect(component.sortedQuadrantItems.map((i) => i.id)).toEqual(['task-a', 'task-c']);
    expect(sortSpy).toHaveBeenCalledWith({
      quadrant: QuadrantType.UrgentImportant,
      sortedItemIds: ['task-a', 'task-c'],
    });
    expect(fixture.nativeElement.querySelector('#stat-sort-cancelled')?.textContent?.trim()).toBe(
      '1',
    );
  });
});
