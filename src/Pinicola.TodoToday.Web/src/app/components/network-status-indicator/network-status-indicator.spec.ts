import { ComponentFixture, TestBed } from '@angular/core/testing';
import { NetworkStatusIndicator } from './network-status-indicator';
import { NetworkStatusService } from '../../services/network-status.service';
import { describe, beforeEach, it, expect } from 'vitest';

describe('NetworkStatusIndicator', () => {
  let component: NetworkStatusIndicator;
  let fixture: ComponentFixture<NetworkStatusIndicator>;
  let networkStatus: NetworkStatusService;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [NetworkStatusIndicator],
    }).compileComponents();

    networkStatus = TestBed.inject(NetworkStatusService);
    networkStatus.clearLogs();

    fixture = TestBed.createComponent(NetworkStatusIndicator);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create and display idle state by default', () => {
    expect(component).toBeTruthy();
    const statusBar: HTMLButtonElement = fixture.nativeElement.querySelector('.status-bar');
    expect(statusBar).not.toBeNull();
    expect(statusBar.textContent).toContain('API Ready');
    expect(fixture.nativeElement.querySelector('.request-drawer')).toBeNull();
  });

  it('should toggle the inline request drawer when clicking the footer status bar', () => {
    const statusBar: HTMLButtonElement = fixture.nativeElement.querySelector('.status-bar');

    statusBar.click();
    fixture.detectChanges();

    expect(component.isDrawerOpen).toBe(true);
    expect(fixture.nativeElement.querySelector('.request-drawer')).not.toBeNull();

    const closeBtn: HTMLButtonElement = fixture.nativeElement.querySelector('.btn-close');
    closeBtn.click();
    fixture.detectChanges();

    expect(component.isDrawerOpen).toBe(false);
    expect(fixture.nativeElement.querySelector('.request-drawer')).toBeNull();
  });

  it('should display latest request status and clear logs', () => {
    networkStatus.startRequest('req-1', 'GET', 'https://localhost/api/charts');
    fixture.detectChanges();

    let statusBar: HTMLButtonElement = fixture.nativeElement.querySelector('.status-bar');
    expect(statusBar.textContent).toContain('Requesting... (1)');

    networkStatus.completeRequest('req-1', 200);
    fixture.detectChanges();

    statusBar = fixture.nativeElement.querySelector('.status-bar');
    expect(statusBar.textContent).toContain('GET');
    expect(statusBar.textContent).toContain('200');

    statusBar.click();
    fixture.detectChanges();

    expect(fixture.nativeElement.querySelectorAll('.log-item').length).toBe(1);

    const clearBtn: HTMLButtonElement = fixture.nativeElement.querySelector('.btn-clear');
    clearBtn.click();
    fixture.detectChanges();

    expect(networkStatus.logs().length).toBe(0);
    expect(fixture.nativeElement.querySelector('.empty-log')).not.toBeNull();
  });
});
