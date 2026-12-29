import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { ApiService } from './api.service';
import {
  Chart,
  ChartSummary,
  TodoItem,
  ReorderRequest,
  TodoItemStatus,
  QuadrantType,
} from '../models/chart.model';
import { describe, beforeEach, afterEach, it, expect } from 'vitest';

describe('ApiService', () => {
  let service: ApiService;
  let httpMock: HttpTestingController;
  const baseUrl = 'http://localhost:5006/api';

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [ApiService, provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(ApiService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should list charts', () => {
    const mockCharts: ChartSummary[] = [
      {
        id: '1',
        name: 'Work',
        createdAt: '2026-01-01T00:00:00Z',
        updatedAt: '2026-01-01T00:00:00Z',
        isReadOnly: false,
        itemCount: 5,
        activeItemCount: 2,
      },
    ];

    service.listCharts().subscribe((charts) => {
      expect(charts).toEqual(mockCharts);
    });

    const req = httpMock.expectOne(`${baseUrl}/charts`);
    expect(req.request.method).toBe('GET');
    req.flush({ charts: mockCharts });
  });

  it('should get a single chart by id', () => {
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

    service.getChart('1').subscribe((chart) => {
      expect(chart).toEqual(mockChart);
    });

    const req = httpMock.expectOne(`${baseUrl}/charts/1`);
    expect(req.request.method).toBe('GET');
    req.flush(mockChart);
  });

  it('should create a chart', () => {
    const mockChart: Chart = {
      id: '2',
      name: 'Personal',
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

    service.createChart({ name: 'Personal' }).subscribe((chart) => {
      expect(chart).toEqual(mockChart);
    });

    const req = httpMock.expectOne(`${baseUrl}/charts`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({ name: 'Personal' });
    req.flush(mockChart);
  });

  it('should update a chart name', () => {
    const mockChart: Chart = {
      id: '1',
      name: 'Updated Work',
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

    service.updateChart('1', 'Updated Work').subscribe((chart) => {
      expect(chart).toEqual(mockChart);
    });

    const req = httpMock.expectOne(`${baseUrl}/charts/1`);
    expect(req.request.method).toBe('PUT');
    expect(req.request.body).toEqual({ name: 'Updated Work' });
    req.flush(mockChart);
  });

  it('should delete a chart', () => {
    service.deleteChart('1').subscribe((res) => {
      expect(res).toBeNull();
    });

    const req = httpMock.expectOne(`${baseUrl}/charts/1`);
    expect(req.request.method).toBe('DELETE');
    req.flush(null);
  });

  it('should create a todo item', () => {
    const mockItem: TodoItem = {
      id: 'item-1',
      title: 'New Task',
      description: '',
      dueDate: null,
      status: TodoItemStatus.Active,
      isStarted: false,
      sortOrder: 0,
      createdAt: '2026-01-01T00:00:00Z',
      updatedAt: '2026-01-01T00:00:00Z',
    };

    service
      .createTodoItem('chart-1', { title: 'New Task', quadrant: QuadrantType.UrgentImportant })
      .subscribe((item) => {
        expect(item).toEqual(mockItem);
      });

    const req = httpMock.expectOne(`${baseUrl}/charts/chart-1/items`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({
      title: 'New Task',
      quadrant: QuadrantType.UrgentImportant,
    });
    req.flush(mockItem);
  });

  it('should update a todo item', () => {
    const mockItem: TodoItem = {
      id: 'item-1',
      title: 'Updated Task',
      description: '',
      dueDate: null,
      status: TodoItemStatus.Done,
      isStarted: false,
      sortOrder: 0,
      createdAt: '2026-01-01T00:00:00Z',
      updatedAt: '2026-01-01T00:00:00Z',
    };

    service
      .updateTodoItem('chart-1', 'item-1', {
        title: 'Updated Task',
        status: TodoItemStatus.Done,
      })
      .subscribe((item) => {
        expect(item).toEqual(mockItem);
      });

    const req = httpMock.expectOne(`${baseUrl}/charts/chart-1/items/item-1`);
    expect(req.request.method).toBe('PUT');
    expect(req.request.body).toEqual({
      title: 'Updated Task',
      status: TodoItemStatus.Done,
    });
    req.flush(mockItem);
  });

  it('should delete a todo item', () => {
    service.deleteTodoItem('chart-1', 'item-1').subscribe((res) => {
      expect(res).toBeNull();
    });

    const req = httpMock.expectOne(`${baseUrl}/charts/chart-1/items/item-1`);
    expect(req.request.method).toBe('DELETE');
    req.flush(null);
  });

  it('should reorder todo items', () => {
    const mockChart: Chart = {
      id: 'chart-1',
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

    const reorderReq: ReorderRequest = {
      urgentImportant: ['item-2', 'item-1'],
      importantNotUrgent: [],
      urgentNotImportant: [],
      notUrgentNotImportant: [],
      inbox: [],
    };

    service.reorderItems('chart-1', reorderReq).subscribe((chart) => {
      expect(chart).toEqual(mockChart);
    });

    const req = httpMock.expectOne(`${baseUrl}/charts/chart-1/reorder`);
    expect(req.request.method).toBe('PUT');
    expect(req.request.body).toEqual(reorderReq);
    req.flush(mockChart);
  });

  it('should move a todo item to another quadrant', () => {
    const mockChart: Chart = {
      id: 'chart-1',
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

    const moveReq = {
      targetQuadrant: QuadrantType.ImportantNotUrgent,
      targetIndex: 0,
    };

    service.moveTodoItem('chart-1', 'item-1', moveReq).subscribe((chart) => {
      expect(chart).toEqual(mockChart);
    });

    const req = httpMock.expectOne(`${baseUrl}/charts/chart-1/items/item-1/move`);
    expect(req.request.method).toBe('PUT');
    expect(req.request.body).toEqual(moveReq);
    req.flush(mockChart);
  });
});
