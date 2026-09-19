import { Component } from '@angular/core';
import { DatePipe } from '@angular/common';
import { NetworkStatusService } from '../../services/network-status.service';

@Component({
  selector: 'app-network-status-indicator',
  standalone: true,
  imports: [DatePipe],
  templateUrl: './network-status-indicator.html',
  styleUrl: './network-status-indicator.scss',
})
export class NetworkStatusIndicator {
  isDrawerOpen = false;
  isFolded = localStorage.getItem('network_indicator_folded') !== 'false';

  constructor(public networkStatus: NetworkStatusService) {}

  toggleDrawer(): void {
    if (this.isFolded) {
      this.toggleFold();
      return;
    }
    this.isDrawerOpen = !this.isDrawerOpen;
  }

  toggleFold(event?: MouseEvent): void {
    if (event) {
      event.stopPropagation();
    }
    this.isFolded = !this.isFolded;
    try {
      localStorage.setItem('network_indicator_folded', String(this.isFolded));
    } catch {
      // Ignore
    }
  }

  closeDrawer(): void {
    this.isDrawerOpen = false;
  }

  clearLogs(event: MouseEvent): void {
    event.stopPropagation();
    this.networkStatus.clearLogs();
  }

  getMethodClass(method: string): string {
    switch (method.toUpperCase()) {
      case 'GET':
        return 'method-get';
      case 'POST':
        return 'method-post';
      case 'PUT':
        return 'method-put';
      case 'DELETE':
        return 'method-delete';
      default:
        return 'method-other';
    }
  }

  getStatusClass(status: string, code?: number): string {
    if (status === 'pending') return 'status-pending';
    if (status === 'error' || (code && code >= 400)) return 'status-error';
    return 'status-success';
  }
}
