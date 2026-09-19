import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import {
  Chart,
  ChartSummary,
  CreateChartRequest,
  CreateTodoItemRequest,
  UpdateTodoItemRequest,
  ReorderRequest,
  TodoItem,
} from '../models/chart.model';

@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly baseUrl = 'http://localhost:5006/api';

  constructor(private http: HttpClient) {}

  // --- Charts ---

  listCharts(): Observable<ChartSummary[]> {
    return this.http.get<any[]>(`${this.baseUrl}/charts`).pipe(
      map((charts) =>
        (charts || []).map((c) => ({
          id: c.id ?? c.Id ?? '',
          name: c.name ?? c.Name ?? 'Untitled',
          createdAt: c.createdAt ?? c.CreatedAt ?? '',
          updatedAt: c.updatedAt ?? c.UpdatedAt ?? '',
          itemCount: c.itemCount ?? c.ItemCount ?? c.totalItemCount ?? 0,
        }))
      )
    );
  }

  getChart(id: string): Observable<Chart> {
    return this.http.get<Chart>(`${this.baseUrl}/charts/${id}`);
  }

  createChart(request: CreateChartRequest): Observable<Chart> {
    return this.http.post<Chart>(`${this.baseUrl}/charts`, request);
  }

  updateChart(id: string, name: string): Observable<Chart> {
    return this.http.put<Chart>(`${this.baseUrl}/charts/${id}`, { name });
  }

  deleteChart(id: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/charts/${id}`);
  }

  // --- Todo Items ---

  createTodoItem(chartId: string, request: CreateTodoItemRequest): Observable<TodoItem> {
    return this.http.post<TodoItem>(
      `${this.baseUrl}/charts/${chartId}/items`,
      request
    );
  }

  updateTodoItem(
    chartId: string,
    itemId: string,
    request: UpdateTodoItemRequest
  ): Observable<TodoItem> {
    return this.http.put<TodoItem>(
      `${this.baseUrl}/charts/${chartId}/items/${itemId}`,
      request
    );
  }

  deleteTodoItem(chartId: string, itemId: string): Observable<void> {
    return this.http.delete<void>(
      `${this.baseUrl}/charts/${chartId}/items/${itemId}`
    );
  }

  reorderItems(chartId: string, request: ReorderRequest): Observable<Chart> {
    return this.http.put<Chart>(
      `${this.baseUrl}/charts/${chartId}/reorder`,
      request
    );
  }
}
