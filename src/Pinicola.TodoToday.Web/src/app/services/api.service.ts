import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { paths } from '../models/api-schema';
import {
  Chart,
  ChartSummary,
  CreateChartRequest,
  CreateTodoItemRequest,
  MoveTodoItemRequest,
  UpdateTodoItemRequest,
  ReorderRequest,
  TodoItem,
} from '../models/chart.model';

type ListChartsResponse =
  paths['/api/charts']['get']['responses'][200]['content']['application/json'];
type GetChartResponse =
  paths['/api/charts/{id}']['get']['responses'][200]['content']['application/json'];
type CreateChartApiResponse =
  paths['/api/charts']['post']['responses'][201]['content']['application/json'];
type UpdateChartApiResponse =
  paths['/api/charts/{id}']['put']['responses'][200]['content']['application/json'];
type CreateTodoItemApiResponse =
  paths['/api/charts/{chartId}/items']['post']['responses'][201]['content']['application/json'];
type UpdateTodoItemApiResponse =
  paths['/api/charts/{chartId}/items/{itemId}']['put']['responses'][200]['content']['application/json'];
type MoveTodoItemApiResponse =
  paths['/api/charts/{chartId}/items/{itemId}/move']['put']['responses'][200]['content']['application/json'];
type ReorderApiResponse =
  paths['/api/charts/{chartId}/reorder']['put']['responses'][200]['content']['application/json'];
type RolloverChartApiResponse =
  paths['/api/charts/{id}/rollover']['post']['responses'][200]['content']['application/json'];

@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly baseUrl = 'http://localhost:5006/api';

  constructor(private http: HttpClient) {}

  // --- Charts ---

  listCharts(): Observable<ChartSummary[]> {
    return this.http.get<ListChartsResponse>(`${this.baseUrl}/charts`).pipe(
      map((res) => {
        const rawItems = Array.isArray(res) ? res : (res as any)?.charts || [];
        return rawItems.map((c: any) => ({
          id: c.id ?? '',
          name: c.name ?? 'Untitled',
          createdAt: c.createdAt ?? '',
          updatedAt: c.updatedAt ?? '',
          isReadOnly: c.isReadOnly ?? false,
          itemCount: c.itemCount ?? 0,
          activeItemCount: c.activeItemCount ?? 0,
        }));
      }),
    );
  }

  getChart(id: string): Observable<Chart> {
    return this.http.get<GetChartResponse>(`${this.baseUrl}/charts/${id}`) as Observable<Chart>;
  }

  createChart(request: CreateChartRequest): Observable<Chart> {
    return this.http.post<CreateChartApiResponse>(
      `${this.baseUrl}/charts`,
      request,
    ) as Observable<Chart>;
  }

  updateChart(id: string, name: string): Observable<Chart> {
    return this.http.put<UpdateChartApiResponse>(`${this.baseUrl}/charts/${id}`, {
      name,
    }) as Observable<Chart>;
  }

  deleteChart(id: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/charts/${id}`);
  }

  rolloverChart(id: string): Observable<Chart> {
    return this.http.post<RolloverChartApiResponse>(
      `${this.baseUrl}/charts/${id}/rollover`,
      {},
    ) as Observable<Chart>;
  }

  // --- Todo Items ---

  createTodoItem(chartId: string, request: CreateTodoItemRequest): Observable<TodoItem> {
    return this.http.post<CreateTodoItemApiResponse>(
      `${this.baseUrl}/charts/${chartId}/items`,
      request,
    ) as Observable<TodoItem>;
  }

  updateTodoItem(
    chartId: string,
    itemId: string,
    request: UpdateTodoItemRequest,
  ): Observable<TodoItem> {
    return this.http.put<UpdateTodoItemApiResponse>(
      `${this.baseUrl}/charts/${chartId}/items/${itemId}`,
      request,
    ) as Observable<TodoItem>;
  }

  deleteTodoItem(chartId: string, itemId: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/charts/${chartId}/items/${itemId}`);
  }

  moveTodoItem(chartId: string, itemId: string, request: MoveTodoItemRequest): Observable<Chart> {
    return this.http.put<MoveTodoItemApiResponse>(
      `${this.baseUrl}/charts/${chartId}/items/${itemId}/move`,
      request,
    ) as Observable<Chart>;
  }

  reorderItems(chartId: string, request: ReorderRequest): Observable<Chart> {
    return this.http.put<ReorderApiResponse>(
      `${this.baseUrl}/charts/${chartId}/reorder`,
      request,
    ) as Observable<Chart>;
  }
}
