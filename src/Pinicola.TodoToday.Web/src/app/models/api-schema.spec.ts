import { describe, it, expect } from 'vitest';
import { components } from './api-schema';
import {
  QuadrantType,
  TodoItemStatus,
  CreateChartRequest,
  CreateTodoItemRequest,
  UpdateTodoItemRequest,
  MoveTodoItemRequest,
  ReorderRequest,
} from './chart.model';

describe('OpenAPI Schema Contract Verification', () => {
  it('should match QuadrantType values with OpenAPI QuadrantType schema enum', () => {
    type ApiQuadrantType = components['schemas']['QuadrantType'];

    // Verify all frontend QuadrantType enum values are valid OpenAPI QuadrantType values
    const frontendQuadrants: QuadrantType[] = [
      QuadrantType.UrgentImportant,
      QuadrantType.ImportantNotUrgent,
      QuadrantType.UrgentNotImportant,
      QuadrantType.NotUrgentNotImportant,
    ];

    const validApiQuadrants: ApiQuadrantType[] = [
      'urgentImportant',
      'importantNotUrgent',
      'urgentNotImportant',
      'notUrgentNotImportant',
    ];

    expect(frontendQuadrants).toEqual(validApiQuadrants);
  });

  it('should match TodoItemStatus values with OpenAPI TodoItemStatus schema enum', () => {
    type ApiTodoItemStatus = components['schemas']['TodoItemStatus'];

    const frontendStatuses: TodoItemStatus[] = [
      TodoItemStatus.Active,
      TodoItemStatus.Done,
      TodoItemStatus.Cancelled,
      TodoItemStatus.Postponed,
    ];

    const validApiStatuses: ApiTodoItemStatus[] = [
      'Active',
      'Done',
      'Cancelled',
      'Postponed',
    ];

    expect(frontendStatuses).toEqual(validApiStatuses);
  });

  it('should allow constructing valid OpenAPI payload objects using frontend model types', () => {
    const createChartPayload: components['schemas']['CreateChartRequest'] = {
      name: 'Test Chart',
    };

    const createItemPayload: components['schemas']['CreateTodoItemRequest'] = {
      title: 'New Task',
      quadrant: QuadrantType.UrgentImportant,
    };

    const moveItemPayload: components['schemas']['MoveTodoItemRequest'] = {
      targetQuadrant: QuadrantType.ImportantNotUrgent,
      targetIndex: 0,
    };

    const reorderPayload: components['schemas']['ReorderTodoItemsRequest'] = {
      urgentImportant: ['id-1'],
      importantNotUrgent: [],
      urgentNotImportant: [],
      notUrgentNotImportant: [],
    };

    expect(createChartPayload.name).toBe('Test Chart');
    expect(createItemPayload.quadrant).toBe('urgentImportant');
    expect(moveItemPayload.targetQuadrant).toBe('importantNotUrgent');
    expect(reorderPayload.urgentImportant).toEqual(['id-1']);
  });

  it('should verify response schemas match OpenAPI specifications', () => {
    const chartSummary: components['schemas']['ChartSummary'] = {
      id: '123',
      name: 'Summary Chart',
      createdAt: '2026-01-01',
      updatedAt: '2026-01-01',
      isReadOnly: false,
      itemCount: 5,
      activeItemCount: 2,
    };

    expect(chartSummary.itemCount).toBe(5);
  });
});
