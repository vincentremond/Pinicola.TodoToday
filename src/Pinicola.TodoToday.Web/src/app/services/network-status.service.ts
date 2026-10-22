import { Injectable, signal, computed } from '@angular/core';

export interface NetworkRequestLog {
  id: string;
  method: string;
  url: string;
  shortUrl: string;
  status: 'pending' | 'success' | 'error';
  statusCode?: number;
  startTime: number;
  durationMs?: number;
  timestamp: Date;
}

@Injectable({ providedIn: 'root' })
export class NetworkStatusService {
  private readonly logsSignal = signal<NetworkRequestLog[]>([]);

  readonly logs = computed(() => this.logsSignal());
  readonly pendingCount = computed(
    () => this.logsSignal().filter((r) => r.status === 'pending').length,
  );
  readonly latestLog = computed(() => this.logsSignal()[0] || null);

  startRequest(id: string, method: string, url: string): void {
    const shortUrl = url.replace(/^https?:\/\/[^/]+/, '');
    const newLog: NetworkRequestLog = {
      id,
      method,
      url,
      shortUrl,
      status: 'pending',
      startTime: performance.now(),
      timestamp: new Date(),
    };
    this.logsSignal.update((logs) => [newLog, ...logs].slice(0, 25));
  }

  completeRequest(id: string, statusCode: number): void {
    const now = performance.now();
    this.logsSignal.update((logs) =>
      logs.map((log) => {
        if (log.id === id) {
          return {
            ...log,
            status: 'success',
            statusCode,
            durationMs: Math.round(now - log.startTime),
          };
        }
        return log;
      }),
    );
  }

  failRequest(id: string, statusCode?: number): void {
    const now = performance.now();
    this.logsSignal.update((logs) =>
      logs.map((log) => {
        if (log.id === id) {
          return {
            ...log,
            status: 'error',
            statusCode: statusCode || 0,
            durationMs: Math.round(now - log.startTime),
          };
        }
        return log;
      }),
    );
  }

  clearLogs(): void {
    this.logsSignal.set([]);
  }
}
